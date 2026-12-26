# X3 — Vile lift falling projectiles and the linked generator at $3FEFBB

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Stage $09 type-three $31 at event indices 15 and 60 initializes two Vile lifts. Each requests projectile $16 subtype zero once, before testing power. The stationary generator retries its window every visit until player X minus corrected shaft X falls in [-80,80) and generator Y minus player Y lies in [96,672). It then attempts a falling subtype one and reloads the delay even on allocation failure. The child uses one of eight camera-relative columns and starts 128 pixels above the player. It checks visibility before falling four pixels, then tests player response, weapons, proximity to the linked lift and terrain in that order. The native $04E161 miss can add one final 1.5-pixel step at the upper stop. VileLift.Advance stops there without such a step, and its reviewed code contains no corresponding generator request.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile record in D, $40-byte stride | +$00 | 1 | Active header. Both constructors promote zero to one. The generator additionally sets bit 6, still positive. Neither initializer sets bit 7, so alternate scan positives cannot advance either local timer. | `80:DC61`, `80:DC83`, `04:E17A`, `3F:EFE5`, `3F:F0D1` |
| Projectile record in D, $40-byte stride | +$01 | 1 | Even byte offset in the outer six-word directory. The expected path is zero to two and later four. The generator has no regular local expiry. The allocator requires the entire +00 word clear. | `3F:EFBB`, `3F:EFCF`, `3F:F0BD`, `3F:F0C4`, `02:D8E3` |
| Projectile record in D, $40-byte stride | +$02 | 1 | Inner byte displacement. Generator zero and moving two select two words. On removal, zero enables secondary requests while four suppresses them. Four is meaningful only in the removal path. | `3F:EFEB`, `3F:F016`, `3F:F03E`, `3F:F048`, `3F:F0BF`, `3F:F0C6` |
| Projectile record in D, $40-byte stride | +$03 | 1 | Cleared during initialization. The nonzero weapon branch sets one to request an additional small effect. Other ordinary exits clear this byte and quiet removal bypasses it. | `3F:EFD1`, `3F:F06E`, `3F:F0B3`, `3F:F0B9` |
| Projectile record in D, $40-byte stride | +$04 | 3 | X fraction then little-endian integer. Generator copies the corrected parent coordinate once. Child chooses one camera-relative column. Initializers write no explicit fractional byte. | `04:E198`, `3F:F0F7`, `02:D791`, `02:D795`, `02:D7A2` |
| Projectile record in D, $40-byte stride | +$07 | 3 | Y fraction then integer. Generator starts at lift home Y. Moving children start 128 pixels above player Y, with negative velocity subtracted on active visits. | `04:E19D`, `3F:F101`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Projectile record in D, $40-byte stride | +$0A | 1 | Local projectile ID $16 in both constructors. Type-three $31 identifies the parent placements. | `80:DCB9`, `04:E17F`, `3F:F0D6` |
| Projectile record in D, $40-byte stride | +$0B | 1 | Subtype zero is the stationary generator. One is the moving child. Local dispatch doubles the byte without a bounds check. | `04:E191`, `3F:EFD3`, `3F:EFD5`, `3F:F0ED` |
| Projectile record in D, $40-byte stride | +$0E | 1 | Visibility. Child tests the new pre-motion result, not the previous queued pointer. Queue full leaves $81 and permits movement. Generator logic has no corresponding camera test. | `80:DCB7`, `3F:F092`, `02:D658`, `02:D65F`, `02:D6BE` |
| Projectile record in D, $40-byte stride | +$10 | 2 | Child constructor sets both bytes to $29. Generator copies only +11 from the lift here. | `04:E18E`, `3F:F0E5`, `3F:F0E8` |
| Projectile record in D, $40-byte stride | +$12 | 1 | Moving queue selector, byte offset four in the shared queue directory. | `3F:EFF0`, `02:D663`, `02:D669` |
| Projectile record in D, $40-byte stride | +$16 | 1 | Sequence directory index copied from the lift for the generator and set to $7F on the moving child. | `04:E189`, `3F:F0E0`, `3F:F129` |
| Projectile record in D, $40-byte stride | +$18 | 1 | Copied from parent to generator and cleared on child construction. The secondary helper copies it from the departing projectile. | `04:E184`, `3F:F0DB`, `02:D9DF` |
| Projectile record in D, $40-byte stride | +$1A | 2 | Child X velocity zero. The position integrator adds the signed word before handling high-byte carry. | `3F:F007`, `02:D793` |
| Projectile record in D, $40-byte stride | +$1C | 2 | Y speed with eight fractional bits. $FC00 represents -4. The integrator subtracts it so the child falls four pixels per motion visit. | `3F:F005`, `02:D7A9`, `02:D7B2` |
| Projectile record in D, $40-byte stride | +$1E | 2 | Acceleration pair cleared on moving initialization. The normal motion path calls the position-only integrator. | `3F:F010`, `3F:F012`, `3F:F096` |
| Projectile record in D, $40-byte stride | +$20 | 2 | Moving overlap and terrain descriptor offset $D3BB. Absolute indexed readers use DBR $06. | `3F:F00C`, `3F:F0AB` |
| Projectile record in D, $40-byte stride | +$22 | 4 | Backups of integer X and Y taken only by the ordinary walk. The alternate negative route enters below these stores. | `80:DCAD`, `80:DCB1`, `80:DC89` |
| Projectile record in D, $40-byte stride | +$26 | 1 | Child interaction parameter set to one. | `3F:EFF8` |
| Projectile record in D, $40-byte stride | +$27 | 1 | Child interaction byte starts at three. Player check requires nonzero. Weapon scan masks bit 7 and rejects zero. | `3F:EFF4`, `04:CB33`, `04:CB76`, `04:CB7A` |
| Projectile record in D, $40-byte stride | +$28 | 1 | Shared allocator starts +28 at three. Generator overrides to one. Child selects three. | `02:D8FC`, `3F:EFE9`, `3F:EFFE` |
| Projectile record in D, $40-byte stride | +$30 | 1 | Child response timer starts at zero. Nonzero suppresses the weapon scan. Outer mode six decrements before testing when +33 is nonnegative. | `3F:EFFA`, `04:CB7E`, `3F:F024` |
| Projectile record in D, $40-byte stride | +$33 | 1 | Outer mode six tests the sign to bypass the decrement and request shared processing. | `3F:F020`, `3F:F022` |
| Projectile record in D, $40-byte stride | +$34 | 1 | Generator delay. Starts at one and decrements before the eligibility test. Rejection restores one. Every eligible attempt replaces it with a positive table value, including allocation failure. | `3F:EFE1`, `3F:F07B`, `3F:F08B`, `3F:F119` |
| Projectile record in D, $40-byte stride | +$3E | 2 | Original lift address in low WRAM. The generator passes this address to each child. Position comparison reads live lift coordinates without validating ID or activity. | `04:E1A1`, `3F:F104`, `3F:F106`, `3F:F16C` |
| Vile lift at D or linked through projectile +3E | +$01 | 1 | Lift mode. Its active mode two is independent of the projectile states. | `04:E054`, `04:E070` |
| Vile lift at D or linked through projectile +3E | +$02 | 1 | Even lift phase. Zero waits for boarding, two runs the hold timer, four rises, six handles a stationary or stopped deck. | `04:E072`, `04:E0A6`, `04:E0C5`, `04:E0F0`, `04:E12B`, `04:E15C` |
| Vile lift at D or linked through projectile +3E | +$05 | 2 | Lift X integer. Replaced by shaft X before generating the projectile. The child later compares against this value with strict magnitude below 48. | `04:E07D`, `04:E196`, `3F:F16E`, `3F:F17A` |
| Vile lift at D or linked through projectile +3E | +$08 | 2 | Live lift Y. Child compares its new Y to lift Y minus 48 with magnitude below three, before the scheduled parent update. | `04:E088`, `04:E19B`, `3F:F17F`, `3F:F183`, `3F:F18F` |
| Vile lift at D or linked through projectile +3E | +$0B | 1 | Placement parameter zero or one. Selects a shaft position. This parameter is discarded when the generator subtype is written. | `04:E074`, `04:E077`, `04:E191` |
| Vile lift at D or linked through projectile +3E | +$1C | 2 | Lift Y velocity, initially zero then $0180 for 1.5 pixels upward per integration. | `04:E07F`, `04:E125`, `04:E14F` |
| Vile lift at D or linked through projectile +3E | +$20 | 2 | Selected lift support descriptor at $06C51E or $06C528. The second probe switches it following a first miss. | `04:E086`, `04:E1B5` |
| Vile lift at D or linked through projectile +3E | +$22 | 4 | Backups of lift X and Y. The transport helper adds current minus backed-up coordinates to the player. | `80:DD14`, `80:DD18`, `04:C085`, `04:C091` |
| Vile lift at D or linked through projectile +3E | +$2C | 1 | Support probe flags. Each try resets to $80 then checks bit zero. A first miss toggles the descriptor in the dual probe. | `04:E1C2`, `04:E1C8`, `04:E1D4`, `04:E1DA` |
| Vile lift at D or linked through projectile +3E | +$34 | 1 | Boarding timer starts at $60. A miss before expiry resets the phase. The 96th countdown visit enters the motion setup before the ordinary cancellation test. | `04:E0FA`, `04:E101`, `04:E103`, `04:E117` |
| Vile lift at D or linked through projectile +3E | +$35 | 2 | Stored lift home Y. Once integer displacement reaches at least $033A, phase six replaces phase four before the support outcome can select one additional movement step. | `04:E08A`, `04:E139`, `04:E13F`, `04:E15C`, `04:E161` |
| Vile lift at D or linked through projectile +3E | +$37 | 1 | Alternate support descriptor selector. Zero selects the other descriptor on the first toggle. | `04:E092`, `04:E1A7`, `04:E1BD` |
| Low WRAM mirror | $09D6 | 2 | Shared random state. Column uses returned low byte. Generator delay and child sequence use the upper byte after distinct updates. | `3F:F10C`, `3F:F110`, `3F:F11C`, `3F:F120`, `3F:F154`, `3F:F158` |
| Low WRAM mirror | $09DD | 2 | Player X integer. The biased unsigned radius test includes exactly 80 pixels left and excludes exactly 80 right of the generator. | `02:DAA7`, `02:DAAB`, `02:DAB1`, `04:C08B` |
| Low WRAM mirror | $09E0 | 2 | Player Y integer. Gate uses generator Y minus player Y. Child starts at player Y minus 128. | `3F:F0FA`, `3F:F0FE`, `3F:F13B`, `04:C097` |
| Low WRAM mirror | $1E5D | 2 | Camera X. Moving column is one of eight offsets from this coordinate at generation time. | `3F:F162`, `3F:F166`, `02:D63B` |
| Low WRAM mirror | $1E60 | 2 | Camera Y for the pre-motion visibility test. | `02:D64A` |
| Low WRAM mirror | $1F26 | 1 | Live projectile scan mode. Zero walks all active slots, nonzero advances only negative ones. Rechecked at each stride. | `80:D9B1`, `80:DC68`, `80:DC96` |
| Low WRAM mirror | $1F27 | 1 | Later type-three scan mode. The parent can move after the child has already read its linked position. | `80:D9CB`, `80:DCCF`, `80:DCFD` |
| Low WRAM mirror | $1FC0 | 1 | Bit 6 controls the powered lift path after the generator attempt. The constructor never tests the bit before allocation. | `04:E094`, `04:E097`, `04:E09A` |
| Low WRAM mirror | $00EB | 1 | Count of queued pointers for offset four. A value of 32 bypasses insertion. | `02:D6B9`, `02:D6BE`, `02:D6CA` |
| Low WRAM mirror | $07C0 | 64 | Word pointer queue for selector four. Takes the direct page of the child, not a copy of its current position. | `02:D6C4`, `02:D6C5` |
| Low WRAM mirror | $0000 | 4 | Removal scratch. $0000 is two and $0001 is $2D. The small-effect helper sets $0003 to $2B and uses only high bits from $0001, so $2D is not the assigned ID. | `3F:F04E`, `3F:F053`, `02:D9CA`, `02:D9EB`, `02:D9F7` |
| ROM under DBR $06 | $C51E | 20 | Two parent descriptors with ten-byte stride. Deck offsets are +28 and -30 with radii 32 and six. | `04:E083`, `04:E1AD`, `04:E1B2` |
| ROM under DBR $06 | $C532 | 4 | Shaft centers 1152 and 3712. Each lies 48 pixels right of its event X. | `04:E074`, `04:E07A`, `04:E07D` |
| ROM under DBR $06 | $D3BB | 10 | Moving child descriptor with zero center and horizontal and vertical half-extents eight. Followed immediately by the independent delay table. | `3F:F009`, `3F:F00C` |
| ROM under DBR $06 | $D3C5 | 4 | Positive byte delays 30, 45, 60 and 90. A new delay follows every eligible attempt. | `3F:F113`, `3F:F116` |
| ROM under DBR $06 | $D3C9 | 8 | Eight control selectors ordered 4, 5, 7, 5, 4, 6, 4, 5. The repeated entries preclude assuming equal selector frequencies even for uniform indices. | `3F:F123`, `3F:F126` |
| ROM under DBR $06 | $D3D1 | 16 | Eight positive word offsets equal to 80 plus 13 times the low three random bits. Last offset 171. | `3F:F158`, `3F:F15A`, `3F:F166` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D9B7` | `7B DC` | `80` | `80:DC7B` | `80:D9B6` | Enter alternate scan. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Ordinary scan starts at the same pool base. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Active slots also save their coordinates. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Negative headers dispatch without saving the pre-update coordinates. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Resubmit a positive record without advancing the controller. |
| `80:F904` | `A7 F9` | `80` | `80:F9A7` | `80:DCBD` | Projectile ID $16 selects byte offset $2C. The shared directory resides in the bank $80 mirror. |
| `80:F9A8` | `BB EF 3F` | encoded | `3F:EFBB` | `80:F9A7` | Long call to $3FEFBB with byte A and X. |
| `3F:EFDB` | `DF EF` | `3F` | `3F:EFDF` | `3F:EFD7` | Byte offset $00, subtype zero. |
| `3F:EFDD` | `EE EF` | `3F` | `3F:EFEE` | `3F:EFD7` | Byte offset $02, subtype one. |
| `3F:EFC1` | `CD EF` | `3F` | `3F:EFCD` | `3F:EFBD` | Byte offset $00, initialize. |
| `3F:EFC3` | `3E F0` | `3F` | `3F:F03E` | `3F:EFBD` | Byte offset $02, advance generator or child. |
| `3F:EFC5` | `48 F0` | `3F` | `3F:F048` | `3F:EFBD` | Byte offset $04, remove, optionally emit effects. |
| `3F:EFC7` | `1C F0` | `3F` | `3F:F01C` | `3F:EFBD` | Byte offset $06, special branch via +33 and +30. |
| `3F:EFC9` | `33 F0` | `3F` | `3F:F033` | `3F:EFBD` | Byte offset $08, arm removal while still dispatching current inner phase. |
| `3F:EFCB` | `39 F0` | `3F` | `3F:F039` | `3F:EFBD` | Byte offset $0A, external helper $02DDF6. |
| `3F:F044` | `7B F0` | `3F` | `3F:F07B` | `3F:F040` | Byte offset $00, generator countdown. |
| `3F:F046` | `8E F0` | `3F` | `3F:F08E` | `3F:F040` | Byte offset $02, moving child. |
| `3F:F019` | `1C F1` | `3F` | `3F:F11C` | `3F:F018` | Initialize the secondary selector. |
| `3F:F00A` | `BB D3` | `06` | `06:D3BB` | `3F:F009` | Immediate offset copied to +20 in the moving initializer. Gameplay DBR $06 supplies the bank. |
| `3F:F029` | `3F DB 02` | encoded | `02:DB3F` | `3F:F028` | Call shared helper on a negative sign or expiry. |
| `3F:F03A` | `F6 DD 02` | encoded | `02:DDF6` | `3F:F039` | Outer mode ten invokes $02DDF6. |
| `3F:F059` | `C0 D9 02` | encoded | `02:D9C0` | `3F:F058` | First request. |
| `3F:F05F` | `C0 D9 02` | encoded | `02:D9C0` | `3F:F05E` | Second request. |
| `3F:F065` | `C0 D9 02` | encoded | `02:D9C0` | `3F:F064` | Third request. |
| `3F:F06B` | `C0 D9 02` | encoded | `02:D9C0` | `3F:F06A` | Fourth request. |
| `3F:F073` | `E0 D6 04` | encoded | `04:D6E0` | `3F:F072` | Extra action only on a marked exit. |
| `3F:F077` | `33 D9 02` | encoded | `02:D933` | `3F:F076` | Release this slot whether requests succeed or fail. |
| `3F:F080` | `2E F1` | `3F` | `3F:F12E` | `3F:F07F` | On expiry, test the player-relative window. |
| `3F:F085` | `C9 F0` | `3F` | `3F:F0C9` | `3F:F084` | Eligible. Try allocating one child. |
| `3F:F088` | `0C F1` | `3F` | `3F:F10C` | `3F:F087` | Reroll the delay even on pool exhaustion. |
| `3F:F08F` | `36 D6 02` | encoded | `02:D636` | `3F:F08E` | Test and submit the pre-move position. |
| `3F:F097` | `8E D7 02` | encoded | `02:D78E` | `3F:F096` | Integrate stored signed velocities once. |
| `3F:F09B` | `31 CB 04` | encoded | `04:CB31` | `3F:F09A` | Player-contact service. |
| `3F:F0A1` | `74 CB 04` | encoded | `04:CB74` | `3F:F0A0` | Scan player weapon slots. |
| `3F:F0A7` | `6A F1` | `3F` | `3F:F16A` | `3F:F0A6` | Compare child to the original linked record. |
| `3F:F0AC` | `F7 C0 04` | encoded | `04:C0F7` | `3F:F0AB` | Resolve terrain only after the prior three tests miss. |
| `3F:F0CC` | `DE D8 02` | encoded | `02:D8DE` | `3F:F0CB` | Request a free projectile from the same pool. |
| `3F:F0F4` | `52 F1` | `3F` | `3F:F152` | `3F:F0F3` | Returns word X coordinate in A. |
| `3F:F10D` | `35 BE 04` | encoded | `04:BE35` | `3F:F10C` | Advance shared random state. |
| `3F:F11D` | `35 BE 04` | encoded | `04:BE35` | `3F:F11C` | Child initialization makes its own draw. |
| `3F:F12A` | `67 B9 04` | encoded | `04:B967` | `3F:F129` | Initialize the chosen sequence once. |
| `3F:F131` | `99 DA 02` | encoded | `02:DA99` | `3F:F130` | Check horizontal separation. |
| `3F:F155` | `35 BE 04` | encoded | `04:BE35` | `3F:F154` | Advance random state. |
| `04:E175` | `DE D8 02` | encoded | `02:D8DE` | `04:E174` | Request a $40-byte projectile slot. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Request a $20-byte record. |
| `80:FBFD` | `54 E0 04` | encoded | `04:E054` | `80:FBFC` | Long call into bank 04. |
| `04:E05A` | `66 E0` | `04` | `04:E066` | `04:E056` | Byte offset $00, parent initialization. |
| `04:E05C` | `C1 E0` | `04` | `04:E0C1` | `04:E056` | Byte offset $02, active parent. |
| `04:E05E` | `DE E0` | `04` | `04:E0DE` | `04:E056` | Byte offset $04, clear parent. |
| `04:E060` | `B0 E0` | `04` | `04:E0B0` | `04:E056` | Byte offset $06, restore active. |
| `04:E062` | `B6 E0` | `04` | `04:E0B6` | `04:E056` | Byte offset $08, restore active. |
| `04:E064` | `BC E0` | `04` | `04:E0BC` | `04:E056` | Byte offset $0A, external response. |
| `04:E067` | `5C E1 02` | encoded | `02:E15C` | `04:E066` | Run common setup. |
| `04:E095` | `72 E1` | `04` | `04:E172` | `04:E094` | Only generator request in the reviewed initialization. |
| `04:E0A1` | `67 B9 04` | encoded | `04:B967` | `04:E0A0` | Initialize parent script. |
| `04:E0AC` | `67 B9 04` | encoded | `04:B967` | `04:E0AB` | Initialize while leaving phase zero. |
| `04:E07B` | `32 C5` | `06` | `06:C532` | `04:E07A` | Placement subtype indexes two-byte parent X coordinates in DBR $06. |
| `04:E084` | `1E C5` | `06` | `06:C51E` | `04:E083` | Parent descriptor offset installed at +20. Bank inferred from gameplay DBR $06. |
| `04:E0BD` | `F6 DD 02` | encoded | `02:DDF6` | `04:E0BC` | Invoke common response service. |
| `04:E0C2` | `36 D6 02` | encoded | `02:D636` | `04:E0C1` | Update parent visibility and queue. |
| `04:E0CB` | `4A B9 04` | encoded | `04:B94A` | `04:E0CA` | Step parent sequence after the phase handler. |
| `04:E0D6` | `E9 E0` | `04` | `04:E0E9` | `04:E0C7` | Byte offset $00, check for trigger. |
| `04:E0D8` | `01 E1` | `04` | `04:E101` | `04:E0C7` | Byte offset $02, hold countdown. |
| `04:E0DA` | `37 E1` | `04` | `04:E137` | `04:E0C7` | Byte offset $04, rise. |
| `04:E0DC` | `68 E1` | `04` | `04:E168` | `04:E0C7` | Byte offset $06, final support check. |
| `04:E0E5` | `17 D9 02` | encoded | `02:D917` | `04:E0E4` | Release the parent and optionally clear its own +0C link. |
| `04:E0EA` | `C0 E1` | `04` | `04:E1C0` | `04:E0E9` | Test first and alternate support descriptors. |
| `04:E0F5` | `67 B9 04` | encoded | `04:B967` | `04:E0F4` | Initialize sequence. |
| `04:E0FD` | `7F C0 04` | encoded | `04:C07F` | `04:E0FC` | Apply common support service. |
| `04:E106` | `7F C0 04` | encoded | `04:C07F` | `04:E105` | Common support service. |
| `04:E10E` | `AE BF 04` | encoded | `04:BFAE` | `04:E10D` | Run contact test. |
| `04:E11C` | `67 B9 04` | encoded | `04:B967` | `04:E11B` | Restart script after cancellation. |
| `04:E12E` | `C0 E1` | `04` | `04:E1C0` | `04:E12D` | Test support. |
| `04:E133` | `7F C0 04` | encoded | `04:C07F` | `04:E132` | Apply support service. |
| `04:E147` | `C0 E1` | `04` | `04:E1C0` | `04:E146` | Check support. |
| `04:E14C` | `7F C0 04` | encoded | `04:C07F` | `04:E14B` | Apply support service. |
| `04:E150` | `8E D7 02` | encoded | `02:D78E` | `04:E14F` | Integrate one movement step. |
| `04:E157` | `67 B9 04` | encoded | `04:B967` | `04:E156` | Initialize new sequence. |
| `04:E15F` | `C0 E1` | `04` | `04:E1C0` | `04:E15E` | Check support. |
| `04:E164` | `7F C0 04` | encoded | `04:C07F` | `04:E163` | Apply support service. |
| `04:E169` | `C0 E1` | `04` | `04:E1C0` | `04:E168` | Final support check. |
| `04:E16E` | `7F C0 04` | encoded | `04:C07F` | `04:E16D` | Apply support service. |
| `04:E1C5` | `AE BF 04` | encoded | `04:BFAE` | `04:E1C4` | Test selected descriptor. |
| `04:E1D0` | `A7 E1` | `04` | `04:E1A7` | `04:E1CF` | Toggle descriptor. |
| `04:E1D7` | `AE BF 04` | encoded | `04:BFAE` | `04:E1D6` | Test again. |
| `80:D9C4` | `C2 DA` | `80` | `80:DAC2` | `80:D9C3` | Alternate intervening pass. |
| `80:D9C9` | `A0 DA` | `80` | `80:DAA0` | `80:D9C8` | Ordinary intervening pass. |
| `80:D9D1` | `E2 DC` | `80` | `80:DCE2` | `80:D9D0` | Alternate parent walk. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | Ordinary parent walk. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Call via coordinate backup. |
| `80:DCF1` | `1A DD` | `80` | `80:DD1A` | `80:DCF0` | Active negative goes directly to dispatch. |
| `80:DCFA` | `11 D6 02` | encoded | `02:D611` | `80:DCF9` | Submit with the wider gate. |
| `80:FA91` | `FC FB` | `80` | `80:FBFC` | `80:DD24` | Parent ID $31 uses the type-three table $FA2F at byte displacement $62. |
| `04:E1AE` | `1E C5` | `06` | `06:C51E` | `04:E1AD` | Restore original parent descriptor under DBR $06. |
| `04:E1B3` | `28 C5` | `06` | `06:C528` | `04:E1B2` | Install second parent descriptor ten bytes later. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Queue offset four is a byte displacement into the word table at $D66C. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | Zero shares the common no-contact return. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Overlap test. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Tail to player resolution. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Test overlap. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Tail to alternate resolution. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Overlap test. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Hit enters weapon response logic. Caller tests its return, so a geometric hit alone cannot establish removal. |
| `04:D6E4` | `00 80 01` | encoded | `01:8000` | `04:D6E3` | Submit a driver request only. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Try a small-effect slot. |
| `80:D9E3` | `C1 DB` | `80` | `80:DBC1` | `80:D9E2` | Alternate walk. |
| `80:D9E8` | `9F DB` | `80` | `80:DB9F` | `80:D9E7` | Ordinary walk. |
| `80:D9F0` | `23 DC` | `80` | `80:DC23` | `80:D9EF` | Alternate auxiliary walk. |
| `80:D9F5` | `06 DC` | `80` | `80:DC06` | `80:D9F4` | Ordinary auxiliary walk. |
| `04:BFC8` | `5C CC 04` | encoded | `04:CC5C` | `04:BFC7` | Test overlap. |
| `04:C05C` | `6F D0 04` | encoded | `04:D06F` | `04:C05B` | Invoke secondary response. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Horizontal resolver. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Vertical resolver. |
| `3F:F117` | `C5 D3` | `06` | `06:D3C5` | `3F:F116` | Four generator delays indexed under DBR $06. |
| `3F:F127` | `C9 D3` | `06` | `06:D3C9` | `3F:F126` | Eight initialization choices indexed under DBR $06. |
| `3F:F167` | `D1 D3` | `06` | `06:D3D1` | `3F:F166` | Eight horizontal column offsets indexed under DBR $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D9B1

Select which projectile scan begins the pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26         ; Read projectile mode.
80:D9B4   8   8   BEQ $80:D9BB      ; Zero selects ordinary scan.
80:D9B6   8   8   JSR $DC7B         ; Enter alternate scan.
80:D9B9   8   8   BRA $80:D9BE      ; Skip ordinary call.
```

### 80:D9BB

Select which projectile scan begins the pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Ordinary scan starts at the same pool base.
```

### 80:DC59

Ordinary projectile walk.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20          ; Word A for the starting address.
80:DC5B  16   8   LDA #$1318        ; First record at $1318.
80:DC5E  16   8   TCD               ; Transfer record base to D.
80:DC5F  16   8   SEP #$30          ; Byte registers on every entry.
80:DC61   8   8   LDA $00           ; Test activity.
80:DC63   8   8   BEQ $80:DC68      ; Empty records skip dispatch.
80:DC65   8   8   JSR $DCA9         ; Active slots also save their coordinates.
80:DC68   8   8   LDA $1F26         ; Recheck scheduler mode even after an empty slot.
80:DC6B   8   8   BNE $80:DC96      ; If it changed, switch to the alternate post-processing path.
80:DC6D   8   8   REP #$21          ; Word A and clear carry.
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; $40 bytes per record.
80:DC73  16   8   CMP #$1518        ; End before $1518, giving eight records.
80:DC76  16   8   BCC $80:DC5E      ; Loop back to TCD.
80:DC78  16   8   SEP #$30          ; Restore byte widths.
80:DC7A   8   8   RTS
```

### 80:DC7B

Alternate projectile walk.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318        ; First record at $1318.
80:DC80  16   8   TCD               ; Transfer record base to D.
80:DC81  16   8   SEP #$30          ; Byte registers.
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip empty records.
80:DC87   8   8   BPL $80:DC8E      ; Positive records bypass the local update.
80:DC89   8   8   JSR $DCB3         ; Negative headers dispatch without saving the pre-update coordinates.
80:DC8C   8   8   BRA $80:DC96      ; Join post-processing.
```

### 80:DC8E

Alternate projectile walk.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E           ; Read submission status.
80:DC90   8   8   BPL $80:DC96      ; Clear high bit skips resubmission.
80:DC92   8   8   JSL $02D636       ; Resubmit a positive record without advancing the controller.
```

### 80:DC96

Alternate post-processing can return directly to the ordinary stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DC96   8   8   LDA $1F26         ; Re-read scheduler mode.
80:DC99   8   8   BEQ $80:DC68      ; If clear, switch back via the ordinary test.
80:DC9B   8   8   REP #$21          ; Widen A and clear carry.
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040        ; Advance by the same stride.
80:DCA1  16   8   CMP #$1518        ; Same exclusive end.
80:DCA4  16   8   BCC $80:DC80      ; Process another record.
80:DCA6  16   8   SEP #$30          ; Restore byte registers.
80:DCA8   8   8   RTS
```

### 80:DCA9

Ordinary active slot preserves both integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20          ; Word A.
80:DCAB  16   8   LDA $05           ; Current X.
80:DCAD  16   8   STA $22           ; Save previous X.
80:DCAF  16   8   LDA $08           ; Current Y.
80:DCB1  16   8   STA $24           ; Save previous Y before the update.
```

### 80:DCB3

Shared projectile dispatcher under bank 80.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3  16   8   SEP #$20          ; Byte A. The ordinary scan arrives with word A and the alternate scan with byte A.
80:DCB5   8   8   LDA #$80          ; Select bit 7.
80:DCB7   8   8   TRB $0E           ; Clear that bit only.
80:DCB9   8   8   LDA $0A           ; Load ID from +0A.
80:DCBB   8   8   ASL A             ; Double in byte A.
80:DCBC   8   8   TAX               ; Transfer to byte X.
80:DCBD   8   8   JMP ($F8D8,X)     ; Read a program-bank word at $F8D8 + 2*ID.
```

### 80:F9A7

Five-byte dispatcher bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9A7   8   8   JSL $3FEFBB       ; Long call to $3FEFBB with byte A and X.
80:F9AB   8   8   RTS               ; Return to the scan.
```

### 02:D8DE

Projectile allocation distinguishes a zero header word from a zero active byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Word A and X.
02:D8E0  16  16   LDX #$1318        ; Scan at the beginning of the pool.
02:D8E3  16  16   LDA $0000,X       ; Read activity plus outer state.
02:D8E6  16  16   BEQ $02:D8F8      ; Both bytes must be clear.
02:D8E8  16  16   TXA               ; Compute next address.
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Add $40 stride.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Compare X against $1518.
02:D8F1  16  16   BCC $02:D8E3      ; Continue for another record.
02:D8F3  16  16   SEP #$20          ; Failure returns byte A, word X.
02:D8F5   8  16   LDA #$01          ; A=1 clears Z.
02:D8F7   8  16   RTL               ; No slot assigned.
```

### 02:D8F8

Projectile allocation distinguishes a zero header word from a zero active byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8   8  16   SEP #$20          ; Byte A, keep X wide.
02:D8FA   8  16   LDA #$03          ; Select default value three.
02:D8FC   8  16   STA $0028,X       ; Write +28 in the free slot.
02:D8FF   8  16   SEP #$22          ; Set Z for success despite nonzero A.
02:D901   8  16   RTL               ; Return slot pointer in X.
```

### 3F:EFBB

Top-level short-call table, then long return to the bridge.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFBB   8   8   LDX $01           ; Read outer mode byte.
3F:EFBD   8   8   JSR ($EFC1,X)     ; Index six words with the even byte value in X.
3F:EFC0   8   8   RTL               ; Return across the bank boundary.
```

### 3F:EFCD

First visit selects one of two subtype initializers.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFCD   8   8   LDA #$02          ; Prepare outer state two.
3F:EFCF   8   8   STA $01           ; Save next state before initialization.
3F:EFD1   8   8   STZ $03           ; Clear +03.
3F:EFD3   8   8   LDA $0B           ; Read subtype.
3F:EFD5   8   8   ASL A             ; Double byte subtype.
3F:EFD6   8   8   TAX               ; Transfer to byte X.
3F:EFD7   8   8   JSR ($EFDB,X)     ; Call through the subtype table.
3F:EFDA   8   8   RTS               ; Return to the outer dispatcher.
```

### 3F:EFDF

Subtype zero creates the stationary generator.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFDF   8   8   LDA #$01          ; Set first delay to one.
3F:EFE1   8   8   STA $34           ; The next ordinary update attempts a region check.
3F:EFE3   8   8   LDA #$40          ; Prepare bit 6.
3F:EFE5   8   8   TSB $00           ; Merge it without setting bit 7.
3F:EFE7   8   8   LDA #$01          ; Select one.
3F:EFE9   8   8   STA $28           ; Override the allocator default for +28.
3F:EFEB   8   8   STZ $02           ; Select generator phase.
3F:EFED   8   8   RTS               ; Return without advancing.
```

### 3F:EFEE

Subtype one initializes a moving child.

```asm
; Source    M   X   Instruction       Interpretation
3F:EFEE   8   8   LDA #$04          ; Select queue offset four.
3F:EFF0   8   8   STA $12           ; Store queue selector.
3F:EFF2   8   8   LDA #$03          ; Set +27 to three.
3F:EFF4   8   8   STA $27
3F:EFF6   8   8   LDA #$01          ; Select one.
3F:EFF8   8   8   STA $26           ; Write +26.
3F:EFFA   8   8   STZ $30           ; Clear +30.
3F:EFFC   8   8   LDA #$03
3F:EFFE   8   8   STA $28           ; Restore +28 to three.
3F:F000   8   8   REP #$20          ; Word A.
3F:F002  16   8   LDA #$FC00        ; Load signed velocity -$400.
3F:F005  16   8   STA $1C           ; Subtracting it moves Y down by four pixels per step.
3F:F007  16   8   STZ $1A           ; Zero X velocity.
3F:F009  16   8   LDA #$D3BB        ; Load descriptor offset under DBR $06.
3F:F00C  16   8   STA $20           ; Install the word in +20.
3F:F00E  16   8   SEP #$20          ; Byte A.
3F:F010   8   8   STZ $1F           ; Clear acceleration high byte.
3F:F012   8   8   STZ $1E           ; Clear low byte.
3F:F014   8   8   LDA #$02          ; Select moving phase.
3F:F016   8   8   STA $02           ; Store phase two.
3F:F018   8   8   JSR $F11C         ; Initialize the secondary selector.
3F:F01B   8   8   RTS               ; Return before any position update.
```

### 3F:F01C

Additional outer modes and transitions.

```asm
; Source    M   X   Instruction       Interpretation
3F:F01C   8   8   LDA $0B           ; Read subtype.
3F:F01E   8   8   BEQ $3F:F02D      ; Zero resumes normal outer state immediately.
3F:F020   8   8   LDA $33           ; Test high bit of +33.
3F:F022   8   8   BMI $3F:F028      ; Negative bypasses countdown.
3F:F024   8   8   DEC $30           ; Decrement +30 as a byte. Zero wraps to $FF.
3F:F026   8   8   BNE $3F:F03E      ; While nonzero advance current inner phase without resetting outer mode.
3F:F028   8   8   JSL $02DB3F       ; Call shared helper on a negative sign or expiry.
3F:F02C   8   8   RTS               ; Return.
```

### 3F:F02D

Additional outer modes and transitions.

```asm
; Source    M   X   Instruction       Interpretation
3F:F02D   8   8   LDA #$02          ; Select outer mode two.
3F:F02F   8   8   STA $01           ; Store normal mode.
3F:F031   8   8   BRA $3F:F03E      ; Continue into the current inner phase in this visit.
```

### 3F:F033

Additional outer modes and transitions.

```asm
; Source    M   X   Instruction       Interpretation
3F:F033   8   8   LDA #$04          ; Prepare mode four.
3F:F035   8   8   STA $01           ; Schedule removal.
3F:F037   8   8   BRA $3F:F03E      ; Still dispatch the current inner phase, which may update the state again.
```

### 3F:F039

Additional outer modes and transitions.

```asm
; Source    M   X   Instruction       Interpretation
3F:F039   8   8   JSL $02DDF6       ; Outer mode ten invokes $02DDF6.
3F:F03D   8   8   RTS               ; Return to outer caller.
```

### 3F:F03E

Active short-call table.

```asm
; Source    M   X   Instruction       Interpretation
3F:F03E   8   8   LDX $02           ; Read +02 as an even byte offset.
3F:F040   8   8   JSR ($F044,X)     ; Inner offset zero selects generator and two child motion.
3F:F043   8   8   RTS               ; Return to outer caller.
```

### 3F:F048

Outer mode four distinguishes a quiet exit from four independent secondary requests.

```asm
; Source    M   X   Instruction       Interpretation
3F:F048   8   8   LDA $02           ; Inspect inner phase after removal was armed.
3F:F04A   8   8   BNE $3F:F076      ; Nonzero bypasses all four requests and the conditional helper.
3F:F04C   8   8   LDA #$02          ; Select two.
3F:F04E   8   8   STA $0000         ; Shared request scratch byte.
3F:F051   8   8   LDA #$2D          ; Select $2D.
3F:F053   8   8   STA $0001         ; Shared secondary parameter.
3F:F056   8   8   LDA #$02          ; First request index two.
3F:F058   8   8   JSL $02D9C0       ; First request.
3F:F05C   8   8   LDA #$03          ; Next index three.
3F:F05E   8   8   JSL $02D9C0       ; Second request.
3F:F062   8   8   LDA #$06          ; Next index six.
3F:F064   8   8   JSL $02D9C0       ; Third request.
3F:F068   8   8   LDA #$07          ; Final index seven.
3F:F06A   8   8   JSL $02D9C0       ; Fourth request.
3F:F06E   8   8   LDA $03           ; Test response flag.
3F:F070   8   8   BEQ $3F:F076      ; Clear bypasses the extra helper.
3F:F072   8   8   JSL $04D6E0       ; Extra action only on a marked exit.
3F:F076   8   8   JSL $02D933       ; Release this slot whether requests succeed or fail.
3F:F07A   8   8   RTS               ; Return to outer caller.
```

### 3F:F07B

Generator countdown distinguishes failed eligibility from failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
3F:F07B   8   8   DEC $34           ; Predecrement byte timer.
3F:F07D   8   8   BNE $3F:F08D      ; Nonzero returns.
3F:F07F   8   8   JSR $F12E         ; On expiry, test the player-relative window.
3F:F082   8   8   BNE $3F:F08B      ; Failure skips allocation and random delay.
3F:F084   8   8   JSR $F0C9         ; Eligible. Try allocating one child.
3F:F087   8   8   JSR $F10C         ; Reroll the delay even on pool exhaustion.
3F:F08A   8   8   RTS               ; Return.
```

### 3F:F08B

Generator countdown distinguishes failed eligibility from failed allocation.

```asm
; Source    M   X   Instruction       Interpretation
3F:F08B   8   8   INC $34           ; Restore one after a failed window test, so the next eligible visit can retry immediately.
3F:F08D   8   8   RTS               ; Return without a random draw.
```

### 3F:F08E

Child order is visibility, motion, player, weapon, linked position, then terrain.

```asm
; Source    M   X   Instruction       Interpretation
3F:F08E   8   8   JSL $02D636       ; Test and submit the pre-move position.
3F:F092   8   8   LDA $0E           ; Read visibility result.
3F:F094   8   8   BEQ $3F:F0C2      ; A miss arms quiet removal and skips motion.
3F:F096   8   8   JSL $02D78E       ; Integrate stored signed velocities once.
3F:F09A   8   8   JSL $04CB31       ; Player-contact service.
3F:F09E   8   8   BNE $3F:F0B3      ; A nonzero return arms the ordinary exit and skips later tests.
3F:F0A0   8   8   JSL $04CB74       ; Scan player weapon slots.
3F:F0A4   8   8   BNE $3F:F0B7      ; Only this nonzero path selects the extra exit helper.
3F:F0A6   8   8   JSR $F16A         ; Compare child to the original linked record.
3F:F0A9   8   8   BNE $3F:F0B3      ; In the narrow top band arm the ordinary exit.
3F:F0AB   8   8   JSL $04C0F7       ; Resolve terrain only after the prior three tests miss.
3F:F0AF   8   8   AND #$7F          ; Ignore bit 7.
3F:F0B1   8   8   BEQ $3F:F0C1      ; No low result leaves child active.
3F:F0B3   8   8   STZ $03           ; Clear extra-response flag.
3F:F0B5   8   8   BRA $3F:F0BB      ; Join visible removal.
```

### 3F:F0B7

Child order is visibility, motion, player, weapon, linked position, then terrain.

```asm
; Source    M   X   Instruction       Interpretation
3F:F0B7   8   8   LDA #$01          ; Prepare one.
3F:F0B9   8   8   STA $03           ; Set extra-response flag for the weapon branch.
3F:F0BB   8   8   LDA #$04          ; Select outer mode four.
3F:F0BD   8   8   STA $01           ; Store removal mode.
3F:F0BF   8   8   STZ $02           ; Zero inner state permits secondary requests next visit.
3F:F0C1   8   8   RTS               ; Return without immediate release.
```

### 3F:F0C2

Child order is visibility, motion, player, weapon, linked position, then terrain.

```asm
; Source    M   X   Instruction       Interpretation
3F:F0C2   8   8   LDA #$04          ; Offscreen. Prepare four.
3F:F0C4   8   8   STA $01           ; Set outer removal mode.
3F:F0C6   8   8   STA $02           ; Also set inner state four to suppress secondary requests.
3F:F0C8   8   8   RTS               ; Return without touching +03.
```

### 3F:F0C9

Spawn a moving child with the same projectile ID and the original owner link.

```asm
; Source    M   X   Instruction       Interpretation
3F:F0C9   8   8   REP #$10          ; Use word indexes.
3F:F0CB   8  16   JSL $02D8DE       ; Request a free projectile from the same pool.
3F:F0CF   8  16   BNE $3F:F109      ; On failure skip the entire child setup and X random draw.
3F:F0D1   8  16   INC $0000,X       ; Promote zero activity to one.
3F:F0D4   8  16   LDA #$16          ; Reuse ID $16.
3F:F0D6   8  16   STA $000A,X       ; Set the child ID.
3F:F0D9   8  16   LDA #$00
3F:F0DB   8  16   STA $0018,X       ; Clear +18.
3F:F0DE   8  16   LDA #$7F          ; Select $7F.
3F:F0E0   8  16   STA $0016,X       ; Set sequence directory index.
3F:F0E3   8  16   LDA #$29          ; Prepare $29.
3F:F0E5   8  16   STA $0011,X       ; Write flags.
3F:F0E8   8  16   STA $0010,X       ; Set the paired byte to the same value.
3F:F0EB   8  16   LDA #$01          ; Subtype one selects the moving initializer.
3F:F0ED   8  16   STA $000B,X       ; Write subtype.
3F:F0F0   8  16   REP #$20          ; Word A.
3F:F0F2  16  16   PHX               ; Preserve the slot pointer across the random column chooser.
3F:F0F3  16  16   JSR $F152         ; Returns word X coordinate in A.
3F:F0F6  16  16   PLX               ; Restore child slot X.
3F:F0F7  16  16   STA $0005,X       ; Set X integer.
3F:F0FA  16  16   LDA $09E0         ; Read player Y.
3F:F0FD  16  16   SEC
3F:F0FE  16  16   SBC #$0080        ; Start 128 pixels above the player.
3F:F101  16  16   STA $0008,X       ; Write child Y integer.
3F:F104  16  16   LDA $3E           ; Load original lift link.
3F:F106  16  16   STA $003E,X       ; Pass the original link through unchanged.
3F:F109  16  16   SEP #$30          ; Restore byte registers on success or failure.
3F:F10B   8   8   RTS               ; Return to delay selection.
```

### 3F:F10C

Distinct random choices for the next generator delay and the child selector.

```asm
; Source    M   X   Instruction       Interpretation
3F:F10C   8   8   JSL $04BE35       ; Advance shared random state.
3F:F110   8   8   LDA $09D7         ; Read its high byte.
3F:F113   8   8   AND #$03          ; Use low two bits.
3F:F115   8   8   TAX               ; Byte index.
3F:F116   8   8   LDA $D3C5,X       ; At DBR $06 the four delays are 30, 45, 60 and 90 visits.
3F:F119   8   8   STA $34           ; Store the next delay.
3F:F11B   8   8   RTS               ; Return.
```

### 3F:F11C

Distinct random choices for the next generator delay and the child selector.

```asm
; Source    M   X   Instruction       Interpretation
3F:F11C   8   8   JSL $04BE35       ; Child initialization makes its own draw.
3F:F120   8   8   LDA $09D7         ; Read high byte.
3F:F123   8   8   AND #$07          ; Use low three bits.
3F:F125   8   8   TAX               ; Byte index.
3F:F126   8   8   LDA $D3C9,X       ; Eight control selectors, including repetitions.
3F:F129   8   8   JSL $04B967       ; Initialize the chosen sequence once.
3F:F12D   8   8   RTS               ; Return to child setup.
```

### 3F:F12E

Generator eligibility requires both horizontal and vertical conditions.

```asm
; Source    M   X   Instruction       Interpretation
3F:F12E   8   8   LDY #$50          ; Set horizontal threshold to $50.
3F:F130   8   8   JSL $02DA99       ; Check horizontal separation.
3F:F134   8   8   BCS $3F:F14D      ; Carry set rejects without a Y test.
3F:F136   8   8   REP #$20          ; Widen A.
3F:F138  16   8   LDA $08           ; Generator Y.
3F:F13A  16   8   SEC
3F:F13B  16   8   SBC $09E0         ; Subtract player Y.
3F:F13E  16   8   CMP #$0060        ; Compare against 96.
3F:F141  16   8   BMI $3F:F14D      ; A negative comparison result rejects.
3F:F143  16   8   CMP #$02A0        ; Compare against 672.
3F:F146  16   8   BPL $3F:F14D      ; A nonnegative comparison result rejects.
3F:F148  16   8   SEP #$20          ; Byte A.
3F:F14A   8   8   LDA #$00          ; Return zero for eligibility.
3F:F14C   8   8   RTS               ; Return.
```

### 3F:F14D

Generator eligibility requires both horizontal and vertical conditions.

```asm
; Source    M   X   Instruction       Interpretation
3F:F14D   8   8   SEP #$20          ; Reject from either width. Normalize to byte A.
3F:F14F   8   8   LDA #$01          ; Return one.
3F:F151   8   8   RTS               ; Return.
```

### 3F:F152

Random X position is camera-relative. Caller saved the child slot X.

```asm
; Source    M   X   Instruction       Interpretation
3F:F152  16  16   SEP #$20          ; Byte A, word X.
3F:F154   8  16   JSL $04BE35       ; Advance random state.
3F:F158   8  16   AND #$07          ; Use low three bits of the returned byte.
3F:F15A   8  16   ASL A             ; Two-byte offsets.
3F:F15B   8  16   XBA               ; Move offset to hidden B.
3F:F15C   8  16   LDA #$00          ; Clear high byte for transfer to word X.
3F:F15E   8  16   XBA               ; Restore offset with upper byte zero.
3F:F15F   8  16   TAX               ; Word X receives 0, 2, ..., 14.
3F:F160   8  16   REP #$20          ; Word A.
3F:F162  16  16   LDA $1E5D         ; Read horizontal camera origin.
3F:F165  16  16   CLC               ; Clear carry.
3F:F166  16  16   ADC $D3D1,X       ; Add one of eight offsets from $06D3D1.
3F:F169  16  16   RTS               ; Return A wide.
```

### 3F:F16A

Narrow contact band above the original owner. No activity or ID validation precedes the dereference.

```asm
; Source    M   X   Instruction       Interpretation
3F:F16A   8   8   REP #$30          ; Word A and indexes.
3F:F16C  16  16   LDX $3E           ; Read original owner address.
3F:F16E  16  16   LDA $0005,X       ; Read linked X.
3F:F171  16  16   SEC
3F:F172  16  16   SBC $05           ; Subtract child X.
3F:F174  16  16   BPL $3F:F17A      ; Skip negation for a nonnegative result.
3F:F176  16  16   EOR #$FFFF        ; Invert.
3F:F179  16  16   INC A             ; Complete two-complement absolute value.
3F:F17A  16  16   CMP #$0030        ; Compare to 48.
3F:F17D  16  16   BPL $3F:F194      ; A displacement of exactly 48 fails.
3F:F17F  16  16   LDA $0008,X       ; Read linked Y.
3F:F182  16  16   SEC
3F:F183  16  16   SBC #$0030        ; Move reference 48 pixels up.
3F:F186  16  16   SEC
3F:F187  16  16   SBC $08           ; Subtract child Y.
3F:F189  16  16   BPL $3F:F18F      ; Skip negation for a nonnegative result.
3F:F18B  16  16   EOR #$FFFF        ; Invert.
3F:F18E  16  16   INC A             ; Complete absolute value.
3F:F18F  16  16   CMP #$0003        ; Compare to three.
3F:F192  16  16   BMI $3F:F199      ; Magnitudes zero, one and two qualify.
3F:F194  16  16   SEP #$30          ; Restore byte widths.
3F:F196   8   8   LDA #$00          ; Return zero for no contact.
3F:F198   8   8   RTS               ; Return.
```

### 3F:F199

Narrow contact band above the original owner. No activity or ID validation precedes the dereference.

```asm
; Source    M   X   Instruction       Interpretation
3F:F199   8   8   SEP #$30          ; Restore byte widths.
3F:F19B   8   8   LDA #$01          ; Return one for contact.
3F:F19D   8   8   RTS               ; Return.
```

### 04:E172

Direct projectile producer in the linked parent.

```asm
; Source    M   X   Instruction       Interpretation
04:E172   8   8   REP #$10          ; Widen indexes for a returned slot address.
04:E174   8  16   JSL $02D8DE       ; Request a $40-byte projectile slot.
04:E178   8  16   BNE $04:E1A4      ; Allocation failure skips setup and the caller proceeds without a generator.
04:E17A   8  16   INC $0000,X       ; Activate the new record.
04:E17D   8  16   LDA #$16          ; Prepare projectile ID $16.
04:E17F   8  16   STA $000A,X       ; Store in +0A.
04:E182   8  16   LDA $18           ; Read parent +18.
04:E184   8  16   STA $0018,X       ; Copy into projectile.
04:E187   8  16   LDA $16           ; Read parent selector.
04:E189   8  16   STA $0016,X       ; Copy +16.
04:E18C   8  16   LDA $11           ; Read parent flags.
04:E18E   8  16   STA $0011,X       ; Copy flags.
04:E191   8  16   STZ $000B,X       ; Select subtype zero, the generator.
04:E194   8  16   REP #$20          ; Word A.
04:E196  16  16   LDA $05           ; Parent X after horizontal placement adjustment.
04:E198  16  16   STA $0005,X       ; Save generator X.
04:E19B  16  16   LDA $08           ; Parent Y.
04:E19D  16  16   STA $0008,X       ; Save generator Y.
04:E1A0  16  16   TDC               ; Read parent record address.
04:E1A1  16  16   STA $003E,X       ; Store link at generator +3E.
04:E1A4  16  16   SEP #$30          ; Restore byte registers in either case.
04:E1A6   8   8   RTS               ; Return without an internal retry.
```

### 02:DA99

Horizontal player displacement compared with twice the radius.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP               ; Save caller status.
02:DA9A   8   8   REP #$20          ; Word A.
02:DA9C  16   8   TYA               ; Receive Y = $50.
02:DA9D  16   8   AND #$00FF        ; Mask radius to a byte.
02:DAA0  16   8   STA $0000         ; Store radius.
02:DAA3  16   8   ASL A             ; Double.
02:DAA4  16   8   STA $0002         ; Store span of 160.
02:DAA7  16   8   LDA $09DD         ; Player X.
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Subtract generator X.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000         ; Bias by 80.
02:DAB1  16   8   CMP $0002         ; Unsigned comparison against 160.
02:DAB4  16   8   BCS $02:DAD8      ; Carry set for outside, including exactly +80.
02:DAB6  16   8   BRA $02:DAD5      ; Inside includes exactly -80.
```

### 02:D933

Release clears four words, leaving +3E untouched.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Word A.
02:D935  16   8   STZ $00           ; Clear activity and outer mode.
02:D937  16   8   STZ $02           ; Clear phase and response flag.
02:D939  16   8   STZ $0E           ; Clear visibility and sequence status.
02:D93B  16   8   STZ $2C           ; Clear +2C and +2D.
02:D93D  16   8   SEP #$20          ; Byte A.
02:D93F   8   8   RTL               ; Return. The supplied link must be installed by each constructor.
```

### 02:D9C0

Secondary requests consume slots from the separate $1818 pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP               ; Preserve register widths and flags.
02:D9C1   8   8   SEP #$20          ; Byte A.
02:D9C3   8   8   REP #$10          ; Word indexes.
02:D9C5   8  16   STA $0002         ; Save incoming request index.
02:D9C8   8  16   LDA #$2B          ; Choose ID $2B independently of the input $2D scratch byte.
02:D9CA   8  16   STA $0003         ; Store the actual small-effect ID.
02:D9CD   8  16   JSL $02D859       ; Request a $20-byte record.
02:D9D1   8  16   BNE $02:DA18      ; Failure skips writes for this request only.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Activate the small slot.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy selector.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X       ; Copy +18.
02:D9E2   8  16   LDA $0000         ; Read scratch byte two supplied in $0000.
02:D9E5   8  16   STA $0012,X       ; Store as queue offset.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Write ID $2B.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Store request index as subtype.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0          ; Only bits 6 and 7 of scratch $0001 matter, both clear in $2D.
02:D9F9   8  16   EOR $11           ; XOR with parent flags.
02:D9FB   8  16   STA $0011,X       ; Result keeps projectile flags.
02:D9FE   8  16   REP #$20          ; Word A.
02:DA00  16  16   STZ $000C
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy projectile X.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy projectile Y.
02:DA0D  16  16   SEP #$20          ; Byte A.
02:DA0F   8  16   LDA $0002         ; Recover request index.
02:DA12   8  16   STX $0002         ; Replace scratch word with the allocated slot address.
02:DA15   8  16   PLP               ; Restore incoming widths.
```

### 02:DA16

Secondary allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry.
02:DA17   8   8   RTL               ; Return without changing the next request.
```

### 02:DA18

Secondary allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore saved status.
```

### 02:DA19

Failure return.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Set carry. Caller does not branch on it.
02:DA1A   8   8   RTL               ; Return.
```

### 02:DAD5

Horizontal test success restores caller status.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD5  16   8   PLP               ; Restore caller register widths.
```

### 02:DAD6

Horizontal success result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Carry clear for the half-open interval.
02:DAD7   8   8   RTL               ; Return.
```

### 02:DAD8

Horizontal rejection restores caller status.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Restore caller register widths.
```

### 02:DAD9

Horizontal failure result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Carry set for rejection.
02:DADA   8   8   RTL               ; Return.
```

### 80:FBFC

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBFC   8   8   JSL $04E054       ; Long call into bank 04.
80:FC00   8   8   RTS               ; Return to parent scan.
```

### 04:E054

Parent selects its own outer mode independently of the projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:E054   8   8   LDX $01           ; Read parent +01.
04:E056   8   8   JSR ($E05A,X)     ; Short call indexed by even offsets.
04:E059   8   8   RTL               ; Return to parent bridge.
```

### 04:E066

Parent initializes the link once before the global flag chooses its route.

```asm
; Source    M   X   Instruction       Interpretation
04:E066   8   8   JSL $02E15C       ; Run common setup.
04:E06A   8   8   LDA #$06          ; Select six.
04:E06C   8   8   STA $12           ; Set parent queue offset.
04:E06E   8   8   LDA #$02          ; Prepare mode two.
04:E070   8   8   STA $01           ; Activate.
04:E072   8   8   STZ $02           ; Start parent inner phase zero.
04:E074   8   8   LDA $0B           ; Read placement subtype.
04:E076   8   8   ASL A             ; Double byte.
04:E077   8   8   TAY               ; Transfer to byte Y.
04:E078   8   8   REP #$20          ; Word A.
04:E07A  16   8   LDA $C532,Y       ; Read replacement parent X at $06C532,Y.
04:E07D  16   8   STA $05           ; Replace placement X.
04:E07F  16   8   STZ $1C           ; Zero Y velocity.
04:E081  16   8   STZ $1A           ; Zero X velocity.
04:E083  16   8   LDA #$C51E        ; Parent descriptor at $06C51E.
04:E086  16   8   STA $20           ; Save pointer.
04:E088  16   8   LDA $08           ; Read Y.
04:E08A  16   8   STA $35           ; Preserve initial Y for later displacement test.
04:E08C  16   8   SEP #$20          ; Byte A.
04:E08E   8   8   STZ $1F           ; Clear acceleration byte.
04:E090   8   8   STZ $1E           ; Clear adjacent acceleration.
04:E092   8   8   STZ $37           ; Clear alternate descriptor selector.
04:E094   8   8   JSR $E172         ; Only generator request in the reviewed initialization.
04:E097   8   8   LDA $1FC0         ; Read global flags irrespective of allocation outcome.
04:E09A   8   8   BIT #$40          ; Test bit 6.
04:E09C   8   8   BNE $04:E0A9      ; Set selects the phase-zero route.
04:E09E   8   8   LDA #$00          ; Clear bit selects script zero.
04:E0A0   8   8   JSL $04B967       ; Initialize parent script.
04:E0A4   8   8   LDA #$06          ; Select phase six.
04:E0A6   8   8   STA $02           ; Skip the delayed rise.
04:E0A8   8   8   RTS               ; Return.
```

### 04:E0A9

Parent initializes the link once before the global flag chooses its route.

```asm
; Source    M   X   Instruction       Interpretation
04:E0A9   8   8   LDA #$01          ; Set bit selects script one.
04:E0AB   8   8   JSL $04B967       ; Initialize while leaving phase zero.
04:E0AF   8   8   RTS               ; Return.
```

### 04:E0B0

Additional parent outer states.

```asm
; Source    M   X   Instruction       Interpretation
04:E0B0   8   8   LDA #$02          ; Prepare mode two.
04:E0B2   8   8   STA $01           ; Set mode.
04:E0B4   8   8   BRA $04:E0C1      ; Enter active handler immediately.
```

### 04:E0B6

Additional parent outer states.

```asm
; Source    M   X   Instruction       Interpretation
04:E0B6   8   8   LDA #$02          ; Same requested mode.
04:E0B8   8   8   STA $01           ; Restore mode.
04:E0BA   8   8   BRA $04:E0C1      ; Enter active handler immediately.
```

### 04:E0BC

Additional parent outer states.

```asm
; Source    M   X   Instruction       Interpretation
04:E0BC   8   8   JSL $02DDF6       ; Invoke common response service.
04:E0C0   8   8   RTS               ; Return.
```

### 04:E0C1

The linked parent dispatches its own active phase.

```asm
; Source    M   X   Instruction       Interpretation
04:E0C1   8   8   JSL $02D636       ; Update parent visibility and queue.
04:E0C5   8   8   LDX $02           ; Read parent inner phase.
04:E0C7   8   8   JSR ($E0D6,X)     ; Call via four words.
04:E0CA   8   8   JSL $04B94A       ; Step parent sequence after the phase handler.
04:E0CE   8   8   RTS               ; Return.
```

### 04:E0DE

Parent release.

```asm
; Source    M   X   Instruction       Interpretation
04:E0DE   8   8   LDA $02           ; Test parent phase.
04:E0E0   8   8   BNE $04:E0E2      ; Both outcomes reach the following instruction.
04:E0E2   8   8   STZ $3E           ; Clear low byte of parent +3E. No generator or child is followed here.
04:E0E4   8   8   JSL $02D917       ; Release the parent and optionally clear its own +0C link.
04:E0E8   8   8   RTS               ; Return.
```

### 04:E0E9

Parent trigger and interruptible countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:E0E9   8   8   JSR $E1C0         ; Test first and alternate support descriptors.
04:E0EC   8   8   BNE $04:E100      ; A miss keeps phase zero.
04:E0EE   8   8   LDA #$02          ; Prepare phase two.
04:E0F0   8   8   STA $02           ; Arm the hold.
04:E0F2   8   8   LDA #$02          ; Choose script two.
04:E0F4   8   8   JSL $04B967       ; Initialize sequence.
04:E0F8   8   8   LDA #$60          ; Load 96.
04:E0FA   8   8   STA $34           ; Countdown begins next active visit.
04:E0FC   8   8   JSL $04C07F       ; Apply common support service.
04:E100   8   8   RTS               ; Return.
```

### 04:E101

Parent trigger and interruptible countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:E101   8   8   DEC $34           ; Predecrement hold timer.
04:E103   8   8   BEQ $04:E120      ; Zero starts motion without the ordinary continuation gate.
04:E105   8   8   JSL $04C07F       ; Common support service.
04:E109   8   8   LDA #$80          ; Prepare bit 7.
04:E10B   8   8   STA $2C           ; Replace contact flags.
04:E10D   8   8   JSL $04BFAE       ; Run contact test.
04:E111   8   8   LDA $2C           ; Read flags.
04:E113   8   8   LSR A             ; Carry receives bit zero.
04:E114   8   8   BCC $04:E117      ; Clear bit cancels hold.
04:E116   8   8   RTS               ; Return to active dispatcher.
```

### 04:E117

Parent trigger and interruptible countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:E117   8   8   STZ $02           ; Reset inner phase.
04:E119   8   8   LDA #$01          ; Select script one.
04:E11B   8   8   JSL $04B967       ; Restart script after cancellation.
04:E11F   8   8   RTS               ; Return.
```

### 04:E120

Parent rises by 1.5 pixels per integration while in phase four.

```asm
; Source    M   X   Instruction       Interpretation
04:E120   8   8   REP #$20          ; Word A.
04:E122  16   8   LDA #$0180        ; Load positive 1.5 in fixed point.
04:E125  16   8   STA $1C           ; Set upward velocity.
04:E127  16   8   SEP #$20          ; Byte A.
04:E129   8   8   LDA #$04          ; Select rising phase.
04:E12B   8   8   STA $02           ; Store phase four.
04:E12D   8   8   JSR $E1C0         ; Test support.
04:E130   8   8   BNE $04:E14F      ; Miss skips the support service but still moves.
04:E132   8   8   JSL $04C07F       ; Apply support service.
04:E136   8   8   RTS               ; End countdown transition without an unconditional move.
```

### 04:E137

Parent rises by 1.5 pixels per integration while in phase four.

```asm
; Source    M   X   Instruction       Interpretation
04:E137   8   8   REP #$20          ; Word A.
04:E139  16   8   LDA $35           ; Load initial Y.
04:E13B  16   8   SEC
04:E13C  16   8   SBC $08           ; Subtract current Y.
04:E13E  16   8   SEC
04:E13F  16   8   SBC #$033A        ; Compare displacement with $033A, 826 pixels.
04:E142  16   8   SEP #$20          ; SEP leaves sign unchanged.
04:E144   8   8   BPL $04:E154      ; Nonnegative switches to the final phase.
04:E146   8   8   JSR $E1C0         ; Check support.
04:E149   8   8   BNE $04:E14F      ; Miss still integrates.
04:E14B   8   8   JSL $04C07F       ; Apply support service.
04:E14F   8   8   JSL $02D78E       ; Integrate one movement step.
04:E153   8   8   RTS               ; Return.
```

### 04:E154

Parent rises by 1.5 pixels per integration while in phase four.

```asm
; Source    M   X   Instruction       Interpretation
04:E154   8   8   LDA #$00          ; Select script zero.
04:E156   8   8   JSL $04B967       ; Initialize new sequence.
04:E15A   8   8   LDA #$06          ; Select final phase six.
04:E15C   8   8   STA $02           ; Save phase.
04:E15E   8   8   JSR $E1C0         ; Check support.
04:E161   8   8   BNE $04:E14F      ; A miss takes one additional integration step.
04:E163   8   8   JSL $04C07F       ; Apply support service.
04:E167   8   8   RTS               ; Return.
```

### 04:E168

Parent rises by 1.5 pixels per integration while in phase four.

```asm
; Source    M   X   Instruction       Interpretation
04:E168   8   8   JSR $E1C0         ; Final support check.
04:E16B   8   8   BNE $04:E171      ; Miss exits without motion.
04:E16D   8   8   JSL $04C07F       ; Apply support service.
04:E171   8   8   RTS               ; Return.
```

### 04:E1C0

Dual support probe uses bit zero of +2C.

```asm
; Source    M   X   Instruction       Interpretation
04:E1C0   8   8   LDA #$80          ; Prepare $80.
04:E1C2   8   8   STA $2C           ; Replace parent contact byte.
04:E1C4   8   8   JSL $04BFAE       ; Test selected descriptor.
04:E1C8   8   8   LDA $2C           ; Read return bits.
04:E1CA   8   8   LSR A             ; Move low bit into carry.
04:E1CB   8   8   BCC $04:E1CF      ; Clear tries the other descriptor.
04:E1CD   8   8   BRA $04:E1DF      ; Set goes to success.
```

### 04:E1CF

Dual support probe uses bit zero of +2C.

```asm
; Source    M   X   Instruction       Interpretation
04:E1CF   8   8   JSR $E1A7         ; Toggle descriptor.
04:E1D2   8   8   LDA #$80          ; Restore $80.
04:E1D4   8   8   STA $2C           ; Reset contact byte.
04:E1D6   8   8   JSL $04BFAE       ; Test again.
04:E1DA   8   8   LDA $2C           ; Read contact byte.
04:E1DC   8   8   LSR A             ; Move low bit into carry.
04:E1DD   8   8   BCC $04:E1E2      ; Both misses return one.
04:E1DF   8   8   LDA #$00          ; Return zero for contact.
04:E1E1   8   8   RTS               ; Return.
```

### 04:E1E2

Dual support probe uses bit zero of +2C.

```asm
; Source    M   X   Instruction       Interpretation
04:E1E2   8   8   LDA #$01          ; Return one for neither contact.
04:E1E4   8   8   RTS               ; Return.
```

### 80:D9BE

The type-three parent scan follows the projectile scan after another scheduled pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BE   8   8   LDX $1F28         ; Read intervening pool mode.
80:D9C1   8   8   BEQ $80:D9C8      ; Zero selects ordinary variant.
80:D9C3   8   8   JSR $DAC2         ; Alternate intervening pass.
80:D9C6   8   8   BRA $80:D9CB      ; Skip ordinary pass.
```

### 80:D9C8

The type-three parent scan follows the projectile scan after another scheduled pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Ordinary intervening pass.
80:D9CB   8   8   LDA $1F27         ; Read type-three scan mode.
80:D9CE   8   8   BEQ $80:D9D5      ; Zero selects ordinary type-three walk.
80:D9D0   8   8   JSR $DCE2         ; Alternate parent walk.
80:D9D3   8   8   BRA $80:D9D8      ; Skip ordinary call.
```

### 80:D9D5

The type-three parent scan follows the projectile scan after another scheduled pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; Ordinary parent walk.
```

### 80:DCC0

Type-three parent slots have their own range.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start at $0D18.
80:DCC5  16   8   TCD               ; Select parent D.
80:DCC6  16   8   SEP #$30          ; Byte widths.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip empty records.
80:DCCC   8   8   JSR $DD10         ; Call via coordinate backup.
80:DCCF   8   8   LDA $1F27         ; Check for a changed mode after each slot.
80:DCD2   8   8   BNE $80:DCFD      ; Switch to alternate post-processing if set.
80:DCD4   8   8   REP #$21          ; Widen A and clear carry.
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Add $40.
80:DCDA  16   8   CMP #$10D8        ; End before $10D8.
80:DCDD  16   8   BCC $80:DCC5      ; Continue scanning.
80:DCDF  16   8   SEP #$30          ; Restore byte registers.
80:DCE1   8   8   RTS
```

### 80:DCE2

Alternate parent scan updates only negative headers.

```asm
; Source    M   X   Instruction       Interpretation
80:DCE2   8   8   REP #$20
80:DCE4  16   8   LDA #$0D18        ; Same first slot.
80:DCE7  16   8   TCD               ; Select record D.
80:DCE8  16   8   SEP #$30          ; Byte widths.
80:DCEA   8   8   LDA $00
80:DCEC   8   8   BEQ $80:DCFD      ; Empty skips processing.
80:DCEE   8   8   BPL $80:DCF5      ; Positive tests previous visibility.
80:DCF0   8   8   JSR $DD1A         ; Active negative goes directly to dispatch.
80:DCF3   8   8   BRA $80:DCFD      ; Join alternate stride.
```

### 80:DCF5

Alternate parent scan updates only negative headers.

```asm
; Source    M   X   Instruction       Interpretation
80:DCF5   8   8   LDA $0E           ; Test visibility.
80:DCF7   8   8   BPL $80:DCFD      ; Do nothing if high bit clear.
80:DCF9   8   8   JSL $02D611       ; Submit with the wider gate.
```

### 80:DCFD

Alternate parent post-processing.

```asm
; Source    M   X   Instruction       Interpretation
80:DCFD   8   8   LDA $1F27         ; Recheck mode.
80:DD00   8   8   BEQ $80:DCCF      ; Return to ordinary post-processing when clear.
80:DD02   8   8   REP #$21          ; Word A and clear carry.
80:DD04  16   8   TDC
80:DD05  16   8   ADC #$0040        ; Add $40.
80:DD08  16   8   CMP #$10D8        ; Stop at $10D8.
80:DD0B  16   8   BCC $80:DCE7      ; Process another slot.
80:DD0D  16   8   SEP #$30          ; Restore byte widths.
80:DD0F   8   8   RTS
```

### 80:DD10

Ordinary parent coordinate backup.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Word A.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save previous X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save previous Y.
```

### 80:DD1A

Type-three directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; Byte A from either scan.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the high visibility bit.
80:DD20   8   8   LDA $0A           ; Load type-three ID.
80:DD22   8   8   ASL A             ; Double byte ID.
80:DD23   8   8   TAX               ; Index word table.
80:DD24   8   8   JMP ($FA2F,X)     ; ID $31 selects the word at $80FA91.
```

### 02:E15C

Parent common setup returns byte registers.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Word A and X.
02:E15E  16  16   STZ $30           ; Clear +30 and +31.
02:E160  16  16   LDA $0A           ; Read ID and subtype.
02:E162  16  16   AND #$00FF        ; Keep ID.
02:E165  16  16   DEC A             ; Convert to a zero-based index.
02:E166  16  16   STA $0000         ; Preserve index.
02:E169  16  16   ASL A             ; Multiply by four with two shifts.
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add index for five-byte records.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; For ID $31, X receives $00F0.
02:E173  16  16   STZ $1A           ; Clear X speed.
02:E175  16  16   STZ $1C           ; Clear Y speed.
02:E177  16  16   STZ $1E           ; Clear both accelerations.
02:E179  16  16   SEP #$20          ; Byte A, keep word indexes.
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Select active outer mode.
02:E17F   8  16   LDA $E290,X       ; Read descriptor byte 2.
02:E182   8  16   STA $26           ; Store +26.
02:E184   8  16   LDA $E291,X       ; Read byte 3.
02:E187   8  16   STA $27           ; Store +27.
02:E189   8  16   LDA $E292,X       ; Read byte 4.
02:E18C   8  16   STA $28           ; Store +28.
02:E18E   8  16   LDA $E28E,X       ; Read selector at descriptor byte zero.
02:E191   8  16   STA $16           ; Store +16.
02:E193   8  16   LDA $E28F,X       ; Read mapping index at byte one.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; Transfer zero-extended index.
02:E19B   8  16   LDA $7F8200,X     ; Read mapped +18 byte.
02:E19F   8  16   STA $18           ; Store it.
02:E1A1   8  16   LDA $7F8300,X     ; Read mapped flags.
02:E1A5   8  16   STA $11           ; Store +11.
02:E1A7   8  16   STZ $10           ; Clear +10.
02:E1A9   8  16   SEP #$30          ; Normalize both widths.
02:E1AB   8   8   RTL               ; Return to parent initialization.
```

### 04:E1A7

Parent alternates the two fixed descriptors on a first probe miss.

```asm
; Source    M   X   Instruction       Interpretation
04:E1A7   8   8   LDA $37           ; Read prior alternate selector.
04:E1A9   8   8   REP #$20          ; Word A without changing Z.
04:E1AB  16   8   BEQ $04:E1B2      ; Zero selects the second descriptor.
04:E1AD  16   8   LDA #$C51E        ; Nonzero restores original descriptor.
04:E1B0  16   8   BRA $04:E1B5      ; Skip second immediate.
```

### 04:E1B2

Parent alternates the two fixed descriptors on a first probe miss.

```asm
; Source    M   X   Instruction       Interpretation
04:E1B2  16   8   LDA #$C528        ; Select other descriptor.
04:E1B5  16   8   STA $20           ; Install in parent +20.
04:E1B7  16   8   SEP #$20          ; Byte A.
04:E1B9   8   8   LDA $37           ; Read selection bit.
04:E1BB   8   8   EOR #$01          ; Toggle bit zero.
04:E1BD   8   8   STA $37           ; Save for next miss.
04:E1BF   8   8   RTS               ; Return to second probe.
```

### 02:D636

Child submission is decided before motion, using integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Word A.
02:D638  16   8   SEC
02:D639  16   8   LDA $05           ; Current X.
02:D63B  16   8   SBC $1E5D         ; Subtract camera X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020        ; Add 32.
02:D642  16   8   CMP #$0140        ; Compare against 320 unsigned.
02:D645  16   8   BCS $02:D656      ; Reject outside [-32,288).
02:D647  16   8   SEC
02:D648  16   8   LDA $08           ; Current Y.
02:D64A  16   8   SBC $1E60         ; Subtract camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020        ; Add 32.
02:D651  16   8   CMP #$0120        ; Compare against 288 unsigned.
02:D654  16   8   BCC $02:D65B      ; Accept Y inside [-32,256).
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear +0E on either miss.
02:D65A   8   8   RTL               ; Return without a queue attempt.
```

### 02:D65B

Child submission is decided before motion, using integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B   8   8   SEP #$20          ; Normalize A.
02:D65D   8   8   LDA #$81          ; Select both bits.
02:D65F   8   8   STA $0E           ; Store $81 before checking capacity.
02:D661   8   8   SEP #$30          ; Byte widths.
02:D663   8   8   LDX $12           ; Read queue index.
02:D665   8   8   BPL $02:D669      ; Use nonnegative directly.
02:D667   8   8   LDX #$0A          ; Negative defaults to $0A.
02:D669   8   8   JMP ($D66C,X)     ; Child +12 is four.
```

### 02:D6B9

A full queue alone cannot force quiet removal.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB         ; Load queue count.
02:D6BC   8   8   CMP #$20          ; Limit of 32 records.
02:D6BE   8   8   BCS $02:D6CD      ; Overflow skips insertion but leaves +0E set.
02:D6C0   8   8   ASL A             ; Double count.
02:D6C1   8   8   TAX               ; Use as byte displacement.
02:D6C2   8   8   REP #$20          ; Word A.
02:D6C4  16   8   TDC               ; Read direct page.
02:D6C5  16   8   STA $07C0,X       ; Write the record address to the queue.
02:D6C8  16   8   SEP #$20          ; Byte A.
02:D6CA   8   8   INC $00EB         ; Increment count.
02:D6CD   8   8   RTL               ; Return.
```

### 02:D78E

The same position integrator moves the child down and the linked lift up.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save status.
02:D78F   8   8   REP #$21          ; Word A, clear carry.
02:D791  16   8   LDA $04           ; Read X fraction and low integer.
02:D793  16   8   ADC $1A           ; Add X velocity.
02:D795  16   8   STA $04           ; Store low word.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; Determine X velocity sign.
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A             ; Negative selects $FF extension.
02:D7A0   8   8   ADC $06           ; Carry into high X byte.
02:D7A2   8   8   STA $06           ; Store high X.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; No initial borrow.
02:D7A7  16   8   LDA $07           ; Read Y fraction and low integer.
02:D7A9  16   8   SBC $1C           ; Subtract Y velocity. $FC00 increases Y by four and $0180 decreases it by 1.5.
02:D7AB  16   8   STA $07           ; Store low word.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Default sign extension zero.
02:D7B2   8   8   BIT $1D           ; Test Y velocity sign.
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000         ; Negative selects $FF.
02:D7B9   8   8   LDA $09           ; Load Y high byte.
02:D7BB   8   8   SBC $0000         ; Subtract extension plus borrow.
02:D7BE   8   8   STA $09           ; Save Y high byte.
02:D7C0   8   8   PLP               ; Restore caller status.
```

### 02:D7C1

The same position integrator moves the child down and the linked lift up.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return.
```

### 04:C07F

The lift transfers its integer displacement to the player.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP               ; Save status.
04:C080   8   8   REP #$20          ; Word A.
04:C082  16   8   LDA $05           ; Current lift X.
04:C084  16   8   SEC
04:C085  16   8   SBC $22           ; Subtract backed-up X.
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD         ; Add difference to player X.
04:C08B  16   8   STA $09DD         ; Store player X.
04:C08E  16   8   LDA $08           ; Current lift Y.
04:C090  16   8   SEC
04:C091  16   8   SBC $24           ; Subtract backed-up Y.
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0         ; Add difference to player Y.
04:C097  16   8   STA $09E0         ; Store player Y.
04:C09A  16   8   SEP #$20          ; Byte A.
04:C09C   8   8   PLP               ; Restore status.
```

### 04:C09D

The lift transfers its integer displacement to the player.

```asm
; Source    M   X   Instruction       Interpretation
04:C09D   8   8   RTL               ; Return.
```

### 04:CB31

The first child contact service checks the active player or alternate body.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Word indexes.
04:CB33   8  16   LDA $27           ; Test interaction byte.
04:CB35   8  16   BNE $04:CB3A      ; Nonzero continues.
04:CB37   8  16   JMP $CBBF         ; Zero shares the common no-contact return.
```

### 04:CB3A

The first child contact service checks the active player or alternate body.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E           ; Check presentation byte.
04:CB3C   8  16   BEQ $04:CB6F      ; Reject invisible.
04:CB3E   8  16   LDA $1F1D         ; Read global gate.
04:CB41   8  16   BNE $04:CB6F      ; Nonzero bypasses contact.
04:CB43   8  16   LDA $0A62         ; Read player gate.
04:CB46   8  16   BNE $04:CB59      ; Nonzero checks alternate body.
04:CB48   8  16   LDA $0A60         ; Check second player gate.
04:CB4B   8  16   BNE $04:CB59      ; Nonzero checks alternate body.
04:CB4D   8  16   LDX #$09D8        ; Select player.
04:CB50   8  16   JSL $04CC5C       ; Overlap test.
04:CB54   8  16   BCC $04:CB6F      ; Carry clear misses.
04:CB56   8  16   JMP $CD6A         ; Tail to player resolution.
```

### 04:CB59

The first child contact service checks the active player or alternate body.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8         ; Check alternate activity.
04:CB5C   8  16   BEQ $04:CB6F      ; Empty misses.
04:CB5E   8  16   LDA $0CF8         ; Alternate gate.
04:CB61   8  16   BNE $04:CB6F      ; Nonzero misses.
04:CB63   8  16   LDX #$0CC8        ; Select alternate body.
04:CB66   8  16   JSL $04CC5C       ; Test overlap.
04:CB6A   8  16   BCC $04:CB6F      ; Carry clear misses.
04:CB6C   8  16   JMP $CE8F         ; Tail to alternate resolution.
```

### 04:CB6F

The first child contact service checks the active player or alternate body.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indexes.
04:CB71   8   8   LDA #$00          ; No contact returns zero.
04:CB73   8   8   RTL               ; Return.
```

### 04:CB74

Weapon gate runs before the linked position and terrain tests.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Widen indexes and clear overflow.
04:CB76   8  16   LDA $27           ; Read interaction byte.
04:CB78   8  16   AND #$7F          ; Remove high bit.
04:CB7A   8  16   STA $27           ; Store masked byte.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero aborts the scan.
04:CB7E   8  16   LDA $30           ; Read reaction timer.
04:CB80   8  16   BNE $04:CBBF      ; Nonzero bypasses.
04:CB82   8  16   LDA $0E           ; Require visibility.
04:CB84   8  16   BEQ $04:CBBF      ; Zero bypasses.
04:CB86   8  16   LDX #$10D8        ; First weapon at $10D8.
04:CB89   8  16   SEP #$20          ; Byte A for each weapon.
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip empty.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip a weapon with +30 set.
04:CB95   8  16   LDA $000A,X       ; Read weapon ID.
04:CB98   8  16   CMP #$12          ; Special test for $12.
04:CB9A   8  16   BNE $04:CBA2      ; Other IDs continue.
04:CB9C   8  16   LDA $2F           ; Read receiver +2F.
04:CB9E   8  16   BNE $04:CBB3      ; Nonzero skips this $12.
04:CBA0   8  16   BRA $04:CBAA      ; Otherwise test overlap.
```

### 04:CBA2

Weapon gate runs before the linked position and terrain tests.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C          ; ID $0C test.
04:CBA4   8  16   BEQ $04:CBBF      ; Matching ID ends the whole scan.
04:CBA6   8  16   CMP #$15          ; ID $15 test.
04:CBA8   8  16   BEQ $04:CBBF      ; Matching ID also ends the scan.
04:CBAA   8  16   JSL $04CC5C       ; Overlap test.
04:CBAE   8  16   BCC $04:CBB3      ; Miss advances to next weapon.
04:CBB0   8  16   JMP $CEDC         ; Hit enters weapon response logic. Caller tests its return, so a geometric hit alone cannot establish removal.
```

### 04:CBB3

Weapon gate runs before the linked position and terrain tests.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Widen A and clear carry.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Add $40.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; End before $1318.
04:CBBD  16  16   BCC $04:CB89      ; Continue for another weapon.
04:CBBF  16  16   SEP #$30          ; All early exits restore byte widths.
04:CBC1   8   8   LDA #$00          ; Zero result.
04:CBC3   8   8   RTL               ; Return.
```

### 04:D6E0

Additional response for the nonzero weapon branch.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP               ; Save processor status.
04:D6E1   8   8   LDA #$23          ; Choose request number.
04:D6E3   8   8   JSL $018000       ; Submit a driver request only.
04:D6E7   8   8   REP #$20          ; Word A.
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Save child X in scratch.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Save child Y.
04:D6F3  16   8   LDA #$0508        ; Low and high bytes become selector and subtype.
04:D6F6  16   8   STA $0004         ; Save $0508.
04:D6F9  16   8   BRA $04:D6AF      ; Branch into separate small-effect constructor.
```

### 04:D6AF

Optional fifth small-slot request.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AF  16   8   REP #$10          ; Word indexes.
04:D6B1  16  16   SEP #$20          ; Byte A.
04:D6B3   8  16   JSL $02D859       ; Try a small-effect slot.
04:D6B7   8  16   BNE $04:D6DE      ; Failure skips all writes.
04:D6B9   8  16   INC $0000,X       ; Activate the slot.
04:D6BC   8  16   LDA #$02          ; Choose ID two.
04:D6BE   8  16   STA $000A,X       ; Set small-effect ID.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Set +16 from scratch low byte.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Set subtype from scratch high byte.
04:D6CD   8  16   STZ $0018,X       ; Clear +18.
04:D6D0   8  16   REP #$20          ; Word A.
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Copy X.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy Y.
04:D6DE  16  16   PLP               ; Restore saved caller status.
```

### 04:D6DF

Optional response returns to the release handler.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF   8   8   RTL               ; Return with caller widths restored.
```

### 80:D9D8

The type-three walk rejoins the next scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D8   8   8   LDA $1F35         ; Next scheduling gate, shared by both type-three branches.
80:D9DB   8   8   BEQ $80:D9F7      ; Zero skips delayed passes.
80:D9DD   8   8   LDA $1F25         ; Choose the first delayed scan.
80:D9E0   8   8   BEQ $80:D9E7      ; Zero selects ordinary walk.
80:D9E2   8   8   JSR $DBC1         ; Alternate walk.
80:D9E5   8   8   BRA $80:D9EA      ; Rejoin the scheduler.
```

### 80:D9E7

The type-three walk rejoins the next scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D9E7   8   8   JSR $DB9F         ; Ordinary walk.
80:D9EA   8   8   LDA $1F25         ; Select later auxiliary scan.
80:D9ED   8   8   BEQ $80:D9F4      ; Zero selects ordinary scan.
80:D9EF   8   8   JSR $DC23         ; Alternate auxiliary walk.
80:D9F2   8   8   BRA $80:D9F7      ; Rejoin at pass marker.
```

### 80:D9F4

The type-three walk rejoins the next scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D9F4   8   8   JSR $DC06         ; Ordinary auxiliary walk.
80:D9F7   8   8   LDA #$80          ; Prepare pass marker.
80:D9F9   8   8   STA $1F2E         ; Store pass marker after the projectile and parent processing.
```

### 04:BE35

Consecutive random updates share a two-byte state.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35   8   8   PHP               ; Save caller status.
04:BE36   8   8   REP #$20          ; Word A.
04:BE38  16   8   LDA $09D6         ; Read current state.
04:BE3B  16   8   ASL A             ; Double.
04:BE3C  16   8   CLC               ; Clear carry.
04:BE3D  16   8   ADC $09D6         ; Add original, taking the low word of the triple.
04:BE40  16   8   XBA               ; Move the high byte into low A.
04:BE41  16   8   SEP #$20          ; Byte A.
04:BE43   8   8   STA $09D7         ; Save new high byte.
04:BE46   8   8   CLC               ; Clear carry.
04:BE47   8   8   ADC $09D6         ; Add old low byte.
04:BE4A   8   8   STA $09D6         ; Store and return new low byte.
04:BE4D   8   8   PLP               ; Restore caller widths, including word X in the column chooser.
```

### 04:BE4E

Consecutive random updates share a two-byte state.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E   8   8   RTL               ; Return.
```

### 04:BFAE

Support check gates and player overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE   8   8   PHP               ; Save status.
04:BFAF   8   8   SEP #$20          ; Byte A.
04:BFB1   8   8   REP #$10          ; Word indexes.
04:BFB3   8  16   BIT $0CD3         ; Check alternate-body flags.
04:BFB6   8  16   BVS $04:BFCD      ; Bit 6 bypasses support.
04:BFB8   8  16   LDA $0A3C         ; Check player exclusion.
04:BFBB   8  16   BNE $04:BFCD      ; Nonzero bypasses support.
04:BFBD   8  16   LDA $09FF         ; Read player gate.
04:BFC0   8  16   AND #$7F          ; Ignore high bit.
04:BFC2   8  16   BEQ $04:BFCD      ; Zero bypasses support.
04:BFC4   8  16   LDX #$09D8        ; Use main player slot.
04:BFC7   8  16   JSL $04CC5C       ; Test overlap.
04:BFCB   8  16   BCS $04:BFD0      ; Carry set enters directional resolution.
04:BFCD   8  16   PLP               ; Restore caller status on rejection.
```

### 04:BFCE

Support rejection.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCE   8   8   RTL               ; Return without setting the lift support bit.
```

### 04:BFD0

Overlap axes and side resolution.

```asm
; Source    M   X   Instruction       Interpretation
04:BFD0   8  16   REP #$20          ; Word A.
04:BFD2  16  16   STX $0010         ; Save the player address.
04:BFD5  16  16   TXY               ; Use Y for the player.
04:BFD6  16  16   LDA $0005,Y
04:BFD9  16  16   SEC
04:BFDA  16  16   SBC $0022,Y       ; Subtract previous X.
04:BFDD  16  16   STA $0008         ; Preserve player displacement.
04:BFE0  16  16   LDA $0006         ; Read vertical penetration.
04:BFE3  16  16   CMP #$0008        ; Compare with eight.
04:BFE6  16  16   BCC $04:C016      ; Smaller values take the vertical resolution path.
04:BFE8  16  16   LDX #$0002        ; Default side flag.
04:BFEB  16  16   LDA $0004         ; Read horizontal penetration.
04:BFEE  16  16   CMP #$0008
04:BFF1  16  16   BCC $04:BFF6      ; Skip clamping below eight.
04:BFF3  16  16   LDA #$0007        ; Cap at seven.
04:BFF6  16  16   DEC A             ; Decrement before applying sign.
04:BFF7  16  16   LDY $0000
04:BFFA  16  16   BPL $04:C003      ; Select sign from horizontal separation.
04:BFFC  16  16   LDX #$0001        ; Use opposite side flag.
04:BFFF  16  16   EOR #$FFFF
04:C002  16  16   INC A             ; Finish sign change.
04:C003  16  16   LDY $0010
04:C006  16  16   CLC
04:C007  16  16   ADC $0005,Y       ; Add side correction to player X.
04:C00A  16  16   STA $0005,Y       ; Store corrected player X.
04:C00D  16  16   TXA
04:C00E  16  16   ORA $002C,Y
04:C011  16  16   STA $002C,Y       ; Merge side into player contact bits.
04:C014  16  16   BRA $04:C07D      ; Return without setting lift support.
```

### 04:C016

Only the upper contact sets bit zero in the lift record.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008        ; Start with the other vertical direction.
04:C019  16  16   LDY $0002         ; Read vertical separation.
04:C01C  16  16   BPL $04:C046      ; Nonnegative selects underside handling.
04:C01E  16  16   LDA #$0001        ; Select bit zero.
04:C021  16  16   TSB $2C           ; Set bit zero at lift +2C.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8        ; Check player identity.
04:C029  16  16   BNE $04:C031      ; Other targets skip the two global clears.
04:C02B  16  16   STZ $0A7F         ; Clear first player byte.
04:C02E  16  16   STZ $0A8C         ; Clear second player byte.
04:C031  16  16   LDX #$0004        ; Player contact flag four.
04:C034  16  16   LDA $0006         ; Read penetration.
04:C037  16  16   CMP #$0004
04:C03A  16  16   BCC $04:C03F      ; Under four skips clamp.
04:C03C  16  16   LDA #$0003        ; Cap at three.
04:C03F  16  16   DEC A             ; Decrement.
04:C040  16  16   EOR #$FFFF        ; Invert.
04:C043  16  16   INC A             ; Negate with increment.
04:C044  16  16   BRA $04:C06C      ; Join Y correction.
```

### 04:C046

Underside response and final Y correction.

```asm
; Source    M   X   Instruction       Interpretation
04:C046  16  16   SEP #$20          ; Byte A.
04:C048   8  16   LDA $2C           ; Read lift contact bits.
04:C04A   8  16   BMI $04:C05F      ; The explicit $80 reset in both lift probes bypasses the extra action here.
04:C04C   8  16   LDY $0010         ; Recover target address.
04:C04F   8  16   LDA $002B,Y
04:C052   8  16   BIT #$04          ; Test target state bit two.
04:C054   8  16   BEQ $04:C05F      ; Clear bypasses extra action.
04:C056   8  16   LDA #$7F
04:C058   8  16   STA $09FE         ; Save timer.
04:C05B   8  16   JSL $04D06F       ; Invoke secondary response.
04:C05F   8  16   REP #$20          ; Word A.
04:C061  16  16   LDA $0006         ; Read vertical penetration.
04:C064  16  16   CMP #$0004
04:C067  16  16   BCC $04:C06C      ; Skip clamp below four.
04:C069  16  16   LDA #$0003        ; Cap at three.
04:C06C  16  16   LDY $0010         ; Recover target address.
04:C06F  16  16   CLC
04:C070  16  16   ADC $0008,Y       ; Add signed correction to player Y.
04:C073  16  16   STA $0008,Y       ; Store player Y.
04:C076  16  16   TXA
04:C077  16  16   ORA $002C,Y       ; Merge vertical flag.
04:C07A  16  16   STA $002C,Y       ; Store player flags.
04:C07D  16  16   PLP               ; Restore caller status.
```

### 04:C07E

Return to the lift support checks.

```asm
; Source    M   X   Instruction       Interpretation
04:C07E   8   8   RTL               ; Return with byte registers from either parent call.
```

### 04:C0F7

Moving child terrain entry. The caller masks returned A.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP               ; Save processor status.
04:C0F8   8   8   PHD               ; Preserve child D.
04:C0F9   8   8   REP #$30          ; Word widths.
04:C0FB  16  16   LDA $20           ; Load descriptor.
04:C0FD  16  16   BEQ $04:C114      ; Zero descriptor skips resolution.
04:C0FF  16  16   TDC               ; Copy D.
04:C100  16  16   TAX               ; X receives child base.
04:C101  16  16   LDA #$0000        ; Prepare zero.
04:C104  16  16   TCD               ; Use scratch direct page.
04:C105  16  16   STZ $14           ; Clear scratch mode.
04:C107  16  16   LDA $2B,X         ; Load +2B and +2C.
04:C109  16  16   AND #$FF00        ; Keep high byte.
04:C10C  16  16   STA $2B,X         ; Clear only +2B.
04:C10E  16  16   JSR $C1E5         ; Horizontal resolver.
04:C111  16  16   JSR $C126         ; Vertical resolver.
04:C114  16  16   PLD               ; Restore child D.
04:C115  16  16   PLP               ; Restore caller widths.
```

### 04:C116

Terrain return.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Long return.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp/Engine/Entities/Objects/VileLift.cs`
- `XSharp.Tests/X3LiftImportTests.cs`
- `XSharp.Tests/X3VerticalLiftTests.cs`
- `docs/parity/native-code/x3/x3-gravity-beetle.md`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `MegaEDXCore/Research/mmx3-weapon-scan.json`

## Open questions

- This is a static review of the normal lift and projectile paths. Slot contention and ordering, power state, camera motion and live controller timing have not been observed. An unpowered lift still requests its generator, but that alone does not prove an encounter under every route.
- No complete lifetime proof is available for the stationary generator. The ordinary controller contains no owner validity check or explicit expiry for it. External cleanup, responses in outer modes 6, 8, 10 and changes to the linked slot require independent tracing.
- Linked contact tests use sign branches on wrapped 16-bit differences. The stated geometric limits describe ordinary stage coordinates. Random choices use a shared evolving state, so table counts do not prove equal probabilities or independence.
- The reviewed C# lift has no local generator request. The managed code may include separate services elsewhere. VileLiftChecksPowerBoardingAndUpperStop covers the parent transition, without proving this projectile path. The extra-step finding is conditional on the native dual support test missing.
