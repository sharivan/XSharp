# X3 — Meta Capsule launch, owner loss and late floor detachment

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Across the 15 streams indexed by $3C:CE4B, type 3 ID $16 occurs twelve times. Stages $05, $08, $0A and $0B have 2, 6, 2 and 2 rows respectively. Nine have parameter 1 and three have 0. Only stage $08 includes the floor variant. None sets bit 1. The single-use ceiling body instead has a verified producer in Carry Arm, stage $01 ID $0F at $3C:D39C. Its occupied flag clears on body release. The arena also checks for sparks independently. The ordinary dispatcher visits sparks before enemies and small effects afterward. On the final closing visit, $07:C24B writes a nonzero substate. The body still selects receiver $0D and enters the contact path. MetaCapsule.UpdateController returns as soon as it requests withdrawal. Similarly, losing the owner in suspension writes mode 4 and time 48, then returns into the spark's common contact and timer path. A previously submitted spark can still reach the overlap test. MetaCapsuleShot returns before that pass. These are control-flow differences, without proof of player damage. The late limiter at $04:F606 rewrites both speed words while attached. Consider an ordinary floor follower with zero Y speed, positive submission, no side or overhead obstruction and time 48. At 47 it stores +$0100 in the otherwise unused Y component. The next X-only move leaves integer Y equal, so $04:C122 selects the ceiling. With no hit, the old floor bit is absent from the result and $04:F328 starts a downward wall turn. The C# limiter keeps Y zero and ProbeBothAxes tests the floor. This distinguishes two testable paths even on plain ground. The first native impact also nudges an integer coordinate and probes again before copying, while Travel uses one combined sweep.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page, 64 bytes | +$01 | 1 | Even mode offset. Mode 4 remains occupied until the next dispatch. | `07:C064`, `07:C11E`, `07:C249` |
| Body direct page, 64 bytes | +$02 | 1 | Active state offset. On retirement zero means lethal, 2 means offscreen and 4 means withdrawal. | `07:C0E8`, `07:C0ED`, `07:C114`, `07:C118`, `07:C136`, `07:C24B` |
| Body direct page, 64 bytes | +$0A | 1 | Actor ID $16, from a camera record or an encounter allocator. | `00:DF5F`, `07:B3FE` |
| Body direct page, 64 bytes | +$0B | 1 | Bit 0 selects a ceiling mount and bit 1 selects automatic opening with a single closure. | `00:DF65`, `07:B403`, `07:C08E`, `07:C0BA`, `07:C18B`, `07:C220` |
| Body direct page, 64 bytes | +$0C | 2 | Offset of the camera row in bank $7E. Single-use actors bypass this link on release. | `00:DF7C`, `02:D91B` |
| Body direct page, 64 bytes | +$0E | 1 | Submission. The body tests the refreshed value before dispatching its substate. | `00:DD1E`, `07:C0E4` |
| Body direct page, 64 bytes | +$0F | 1 | Bit 7 of prior script status gates opening, action transitions and closure. | `07:C1C0`, `07:C1D6`, `07:C23F` |
| Body direct page, 64 bytes | +$10 | 1 | Saved orientation flags for restoration and effect creation. | `07:C09A`, `07:C0DC`, `07:C2C1` |
| Body direct page, 64 bytes | +$11 | 1 | Current flags. Bit 7 selects a vertical flip and the signed launch displacement. | `07:C096`, `07:C0DE`, `07:C277` |
| Body direct page, 64 bytes | +$20 | 2 | Bank-$06 descriptor offset $C079. | `07:C0A1` |
| Body direct page, 64 bytes | +$28 | 1 | Current receiver. Changes occur after the substate call. | `02:E18C`, `07:C080`, `07:C0F7`, `07:C0FD` |
| Body direct page, 64 bytes | +$35 | 1 | Action index. Zero keeps the shielded receiver. Values 1, 2 and 3 lead to firing, holding and the return to rest. | `07:C0AD`, `07:C0F1`, `07:C1DA`, `07:C21D` |
| Body direct page, 64 bytes | +$37 | 1 | Hold count 48 or rest count 176 or 240. One count is spent at hold entry. | `07:C209`, `07:C213`, `07:C226`, `07:C2F9` |
| Body direct page, 64 bytes | +$39 | 1 | Saved open receiver 4 from the last byte of the five-byte actor row. | `07:C07C`, `07:C0FB` |
| Body direct page, 64 bytes | +$3B | 1 | The effect tests this byte for equality with 2. Retirement also writes a whole word starting here. | `07:C08C`, `07:C1CF`, `07:C235`, `07:C245`, `02:F721` |
| Body direct page, 64 bytes | +$3B | 2 | Retirement writes $0002, clearing the adjacent byte. | `07:C130` |
| Small effect direct page, 32 bytes | +$0B | 1 | Selector 8, supplied independently of the body state. | `07:C2C8`, `02:F710` |
| Small effect direct page, 32 bytes | +$1E | 2 | Owner slot address used as an index to read the release latch. | `07:C2E2`, `02:F71F` |
| Carry Arm direct page | +$36 | 1 | Request counter. A failed capsule allocation still increments it from zero. | `07:B198`, `07:B1B0`, `07:B1BB` |
| Carry Arm direct page | +$38 | 2 | Deployment countdown in visits. Expiration is tested before decrement. | `07:B06A`, `07:B17F`, `07:B183` |
| Low WRAM | $1F54 | 1 | Low two bits represent the payload occupants. Bit 2 owns the single-use capsule. The arena exit requires the full byte to be zero. | `07:B054`, `07:B18E`, `07:B19C`, `07:B3F6`, `07:C193` |
| Low WRAM | $1F2E | 1 | Temporary selector set to $80 around the player terrain call and cleared afterward. | `00:D9F9`, `00:DA05`, `04:C180` |
| Data bank $06 | $E2F7 | 5 | ID $16 row. Set $2B, WRAM lookup index $29, contact damage 2, HP 5 and receiver 4. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Data bank $06 | $C083 | 4 | Signed mount Y displacement pair +32 and -32. | `07:C2DB` |
| Data bank $06 | $C087 | 4 | Signed launch Y displacement pair +8 and -8, in ceiling then floor order. | `07:C292` |
| Spark direct page, 64 bytes | +$00 | 1 | Activity byte. The arena checks it in addition to the projectile ID. | `07:C256`, `04:F456`, `07:B425` |
| Spark direct page, 64 bytes | +$01 | 1 | Even mode offset. A requested release still occupies the record until the mode-4 call. | `04:F242`, `04:F256`, `04:F2D5`, `04:F449`, `04:F601` |
| Spark direct page, 64 bytes | +$02 | 1 | Raw movement offset 0 free, 2 horizontal, 4 wall or 6 held. Several exit requests also leave it at 4. | `07:C271`, `04:F286`, `04:F2B4`, `04:F429`, `04:F44B`, `04:F477`, `04:F5B0`, `04:F606` |
| Spark direct page, 64 bytes | +$04 | 3 | Fraction at +$04 and integer X at +$05..06. The horizontal integrator adds a signed 8.8 velocity. | `02:D7F6`, `02:D7FA`, `02:D806`, `02:D80E` |
| Spark direct page, 64 bytes | +$05 | 2 | Integer X is copied or displaced without changing the fraction. | `07:C28C`, `04:F48B`, `04:F4CF`, `04:F4DF`, `04:C1E7` |
| Spark direct page, 64 bytes | +$07 | 3 | Fraction at +$07 and integer Y at +$08..09. Vertical movement subtracts a signed 8.8 velocity. | `02:D815`, `02:D81A`, `02:D826`, `02:D82E` |
| Spark direct page, 64 bytes | +$08 | 2 | Integer Y supports the normal nudge, terrain direction and top cutoff. | `07:C295`, `04:F493`, `04:F510`, `04:F520`, `04:C126`, `04:F5F2` |
| Spark direct page, 64 bytes | +$0A | 1 | Projectile class $0A. The encounter exit scan reads this even when the activity byte is clear. | `07:C25B`, `04:F45B`, `07:B41E` |
| Spark direct page, 64 bytes | +$0B | 1 | Parameter zero on both allocation paths. This is a byte offset into the initializer table. | `07:C268`, `04:F46D`, `04:F25E` |
| Spark direct page, 64 bytes | +$0E | 1 | The scan clears bit 7. Successful submission writes $81. A skipped blink can preserve bit 0 into a later contact test. | `00:DCB7`, `04:F304`, `04:F388`, `04:CB3A`, `02:D65F` |
| Spark direct page, 64 bytes | +$12 | 1 | Queue class 4. | `04:F268`, `02:D663` |
| Spark direct page, 64 bytes | +$1A | 2 | Signed 8.8 X speed. Reduced even while only Y is integrated. | `04:F437`, `04:F4A5`, `04:F4FB`, `04:F53A`, `04:F618` |
| Spark direct page, 64 bytes | +$1C | 2 | Signed 8.8 Y speed. Upper or lower probe selection can consult it even with stationary Y. | `04:F43C`, `04:F49C`, `04:F53C`, `04:F626`, `04:C11E` |
| Spark direct page, 64 bytes | +$20 | 2 | Bank-$06 descriptor word $D211. | `04:F291`, `04:C0FB`, `04:C130` |
| Spark direct page, 64 bytes | +$22 | 2 | Previous integer X. Side impact refreshes this before its one-pixel displacement. | `00:DCAD`, `04:F488`, `04:F4CD`, `04:F4DD`, `04:C1EA` |
| Spark direct page, 64 bytes | +$24 | 2 | Previous integer Y. A horizontal surface impact replaces this before probing again. | `00:DCB1`, `04:F490`, `04:F50E`, `04:F51E`, `04:C128` |
| Spark direct page, 64 bytes | +$26 | 1 | Contact damage 2. | `04:F26C` |
| Spark direct page, 64 bytes | +$27 | 1 | Nonzero HP 3 lets the spark reach submission and player checks. | `04:F270`, `04:CB33` |
| Spark direct page, 64 bytes | +$28 | 1 | The allocator's default 3 changes to 1 during initialization. | `02:D8FC`, `04:F276` |
| Spark direct page, 64 bytes | +$29 | 1 | Signed local probe X. In the second upper sample it is complement minus one rather than two's-complement negation. | `04:F549`, `04:F55A`, `04:F57F`, `04:F58F`, `04:C20C` |
| Spark direct page, 64 bytes | +$2A | 1 | Signed probe Y. Outside wall samples use +8 then -8. Outside upper samples use -14. | `04:F54D`, `04:F55E`, `04:F56E`, `04:F57B`, `04:C139`, `04:C19D` |
| Spark direct page, 64 bytes | +$2B | 1 | Terrain flags, cleared at the start of each call. Masks 1 and 2 distinguish sides, 4 floor and 8 ceiling. | `04:F2F3`, `04:F310`, `04:F39B`, `04:F4BF` |
| Spark direct page, 64 bytes | +$2F | 1 | Zero permits the ordinary lower search reach. | `04:F25C`, `04:C188` |
| Spark direct page, 64 bytes | +$34 | 1 | Current support mask. The duplicate inherits this, while a new free-flight collision rebuilds it from scratch. | `04:F280`, `04:F316`, `04:F381`, `04:F408`, `04:F481`, `04:F4BD` |
| Spark direct page, 64 bytes | +$37 | 1 | One byte reused as delay then lifetime. The duplicate receives the pre-decrement time. Lost ownership loads 48 before the common debit. | `04:F27E`, `04:F421`, `04:F427`, `04:F445`, `04:F472`, `04:F5B6` |
| Spark direct page, 64 bytes | +$38 | 1 | Zero allows the first split. Both the original after its attempt and the new copy are marked spent. | `07:C26E`, `04:F27A`, `04:F2FA`, `04:F301`, `04:F47C` |
| Spark direct page, 64 bytes | +$3E | 2 | Direct-page owner address for the suspended spark. The copied follower never reads a new owner through this path. | `07:C299`, `04:F411` |
| Body reached through spark +$3E | +$00 | 1 | Reject a vacant owner. | `04:F413` |
| Body reached through spark +$3E | +$01 | 1 | Reject mode 4 even if the activity byte is still nonzero. | `04:F418` |
| Data bank $06 | $D211 | 5 | Leading contact descriptor. Center (+1,+1), half-extents (8,8), fifth byte zero. | `04:F28E`, `04:F291` |
| Data bank $06 | $D216 | 5 | Terrain half. Center (+1,+1), half-extents (6,6), inset 4. | `04:C132`, `04:C136`, `04:C19A`, `04:C1F4`, `04:C203` |
| Data bank $06 | $D225 | 12 | Three signed positive and negative word pairs. Magnitudes 256, 170 and 128 subpixels per movement, selected by offsets 0, 4 and 8. | `04:F610`, `04:F615`, `04:F61E`, `04:F623` |
| Shared terrain scratch, D = 0 | +$14 | 2 | Ordinary zero-speed vertical probing uses the lower branch because this word is clear. | `04:C105`, `04:C117` |
| Body direct page, 64 bytes | +$0A | 2 | Initialization reads ID and parameter together, masking off the parameter before computing the row stride. | `02:E160` |
| Spark direct page, 64 bytes | +$2B | 2 | The terrain prologue preserves the adjacent high byte and clears only the contact bits in the low byte. | `04:C107`, `04:C10C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D83D` | `A7 D8` | `02` | `02:D8A7` | `02:D834` | Type 3 selects the enemy allocator from the four word entries in bank $02. |
| `00:FA5B` | `75 FB` | `00` | `00:FB75` | `00:DD24` | Enemy $16, at $FA2F plus $2C. |
| `00:F8EC` | `6B F9` | `00` | `00:F96B` | `00:DCBD` | Projectile $0A, at $F8D8 plus $14. |
| `00:F553` | `1D F6` | `00` | `00:F61D` | `00:DB1B` | Effect $16, at $F527 plus $2C. |
| `00:FA4D` | `52 FB` | `00` | `00:FB52` | `00:DD24` | Enemy $0F, at $FA2F plus $1E. |
| `07:B035` | `3B B0` | `07` | `07:B03B` | `07:B032` | Carry Arm initialization. |
| `07:B037` | `81 B0` | `07` | `07:B081` | `07:B032` | Carry Arm active phase dispatcher. |
| `07:B092` | `7D B1` | `07` | `07:B17D` | `07:B083` | Phase $0C counts down the deployment. |
| `07:C06A` | `76 C0` | `07` | `07:C076` | `07:C066` | Offset $00. Initialize from the ID row. |
| `07:C06C` | `DC C0` | `07` | `07:C0DC` | `07:C066` | Offset $02. Submit, advance and test contact. |
| `07:C06E` | `2B C1` | `07` | `07:C12B` | `07:C066` | Offset $04. Process the selected exit. |
| `07:C070` | `CB C0` | `07` | `07:C0CB` | `07:C066` | Offset $06. Reset mode to 2. |
| `07:C072` | `D1 C0` | `07` | `07:C0D1` | `07:C066` | Offset $08. Reset mode to 2 from the other auxiliary entry. |
| `07:C074` | `D7 C0` | `07` | `07:C0D7` | `07:C066` | Offset $0A. Delegate special handling. |
| `07:C121` | `A0 C1` | `07` | `07:C1A0` | `07:C0EA` | Offset $00. Check player X. |
| `07:C123` | `C0 C1` | `07` | `07:C1C0` | `07:C0EA` | Offset $02. Finish opening. |
| `07:C125` | `D6 C1` | `07` | `07:C1D6` | `07:C0EA` | Offset $04. Run the action phases. |
| `07:C127` | `20 C2` | `07` | `07:C220` | `07:C0EA` | Offset $06. Choose cooldown or closure. |
| `07:C129` | `3F C2` | `07` | `07:C23F` | `07:C0EA` | Offset $08. Complete the automatic withdrawal. |
| `02:F6FC` | `02 F7` | `02` | `02:F702` | `02:F6F8` | Offset $00. Start the mount. |
| `02:F6FE` | `17 F7` | `02` | `02:F717` | `02:F6F8` | Offset $02. Submit and check the owner. |
| `02:F700` | `2B F7` | `02` | `02:F72B` | `02:F6F8` | Offset $04. Release. |
| `07:C09F` | `79 C0` | `06` | `06:C079` | `07:C09E` | Immediate descriptor word for the body. The later probes use DBR $06. |
| `07:C2DC` | `83 C0` | `06` | `06:C083` | `07:C2DB` | Data bank $06. Y is zero or two according to parameter bit 0. |
| `07:C293` | `87 C0` | `06` | `06:C087` | `07:C292` | Data bank $06. The negative orientation flag selects the first word. |
| `02:E18F` | `8E E2` | `06` | `06:E28E` | `02:E18E` | Data bank $06. The five-byte row for ID $16 starts at base +$69. |
| `00:DF3C` | `32 D8 02` | encoded | `02:D832` | `00:DF3B` | Use X = 6 for the normal enemy pool. |
| `00:D9BC` | `59 DC` | `00` | `00:DC59` | `00:D9BB` | Ordinary sparks run before normal enemy bodies. |
| `00:D9D6` | `C0 DC` | `00` | `00:DCC0` | `00:D9D5` | Enter the ordinary enemy scan after projectiles. A new body-launched spark has missed this earlier scan. |
| `00:DA02` | `8A B5 04` | encoded | `04:B58A` | `00:DA01` | Switch to the player direct page for the ordinary terrain check. |
| `00:DA21` | `07 DB` | `00` | `00:DB07` | `00:DA20` | Ordinary effect dispatch can see a mount allocated by the body in the same update. |
| `04:B598` | `F7 C0 04` | encoded | `04:C0F7` | `04:B597` | The shared selector is set on this scheduler path. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Snapshot the prior position and dispatch by actor ID. |
| `00:FB76` | `64 C0 07` | encoded | `07:C064` | `00:FB75` | Long call to the body controller. |
| `00:DC66` | `A9 DC` | `00` | `00:DCA9` | `00:DC65` | A newly allocated later record can still be visited. |
| `00:F96C` | `42 F2 04` | encoded | `04:F242` | `00:F96B` | The destination is independent of enemy ID $0A. |
| `00:F61E` | `F6 F6 02` | encoded | `02:F6F6` | `00:F61D` | Call the independent mount controller. |
| `00:FB53` | `30 B0 07` | encoded | `07:B030` | `00:FB52` | Enemy $0F is the Carry Arm controller. |
| `07:B18A` | `17 B4` | `07` | `07:B417` | `07:B189` | Test every projectile slot for an active ID $0A. |
| `07:B1AA` | `EE B3` | `07` | `07:B3EE` | `07:B1A9` | A failed allocation leaves bit 2 clear. The counter still advances. |
| `07:B3EF` | `A7 D8 02` | encoded | `02:D8A7` | `07:B3EE` | Ask for one of fifteen ordinary $40-byte enemy records. |
| `07:C077` | `5C E1 02` | encoded | `02:E15C` | `07:C076` | Load the default ID row in bank $06 using the generic initializer. |
| `07:C0B2` | `A7 C2` | `07` | `07:C2A7` | `07:C0B1` | Try allocating a mount. Failure does not cancel initialization. |
| `07:C0E1` | `36 D6 02` | encoded | `02:D636` | `07:C0E0` | Submit and update the in-window byte before state dispatch. |
| `07:C100` | `74 CB 04` | encoded | `04:CB74` | `07:C0FF` | Try the first eligible weapon before advancing animation. |
| `07:C110` | `31 CB 04` | encoded | `04:CB31` | `07:C10F` | Player contact runs after the state and receiver checks. |
| `07:C197` | `28 D9 02` | encoded | `02:D928` | `07:C196` | Free the actor directly, leaving any stale +$0C unexamined. |
| `07:C19C` | `17 D9 02` | encoded | `02:D917` | `07:C19B` | Reusable actors instead rearm the linked camera row if present. |
| `07:C1CB` | `E8 C2` | `07` | `07:C2E8` | `07:C1CA` | Consume a random draw even though firing later replaces the timer. |
| `07:C1ED` | `E8 C2` | `07` | `07:C2E8` | `07:C1EC` | Draw the cooldown before testing the single-use flag on the next state. |
| `07:C205` | `4E C2` | `07` | `07:C24E` | `07:C204` | Attempt one spark allocation. |
| `07:C238` | `A7 C2` | `07` | `07:C2A7` | `07:C237` | A fresh effect request can fail without blocking closure. |
| `07:C251` | `DE D8 02` | encoded | `02:D8DE` | `07:C250` | Reserve a projectile. The allocation helper returns word X. |
| `07:C2AA` | `59 D8 02` | encoded | `02:D859` | `07:C2A9` | Reserve a $20-byte effect record instead of a projectile. |
| `07:C2E9` | `35 BE 04` | encoded | `04:BE35` | `07:C2E8` | Advance the generator even on the single-use path. |
| `02:F71A` | `36 D6 02` | encoded | `02:D636` | `02:F719` | Submit before the latch test. |
| `02:F72C` | `28 D9 02` | encoded | `02:D928` | `02:F72B` | Free the mount immediately after the final submission. |
| `04:F248` | `54 F2` | `04` | `04:F254` | `04:F244` | Offset $00. Initialize the spark. |
| `04:F24A` | `B4 F2` | `04` | `04:F2B4` | `04:F244` | Offset $02. Run motion and the common tail. |
| `04:F24C` | `E2 F2` | `04` | `04:F2E2` | `04:F244` | Offset $04. Release. |
| `04:F24E` | `9C F2` | `04` | `04:F29C` | `04:F244` | Offset $06. Test the auxiliary delay. |
| `04:F250` | `A9 F2` | `04` | `04:F2A9` | `04:F244` | Offset $08. Reinstate mode 2. |
| `04:F252` | `AF F2` | `04` | `04:F2AF` | `04:F244` | Offset $0A. Delegate auxiliary handling. |
| `04:F264` | `66 F2` | `04` | `04:F266` | `04:F260` | Offset $00. Only parameter zero is supplied by both producers. |
| `04:F2DA` | `EB F2` | `04` | `04:F2EB` | `04:F2B6` | Offset $00. Free flight. |
| `04:F2DC` | `04 F3` | `04` | `04:F304` | `04:F2B6` | Offset $02. Horizontal attachment. |
| `04:F2DE` | `88 F3` | `04` | `04:F388` | `04:F2B6` | Offset $04. Wall attachment. |
| `04:F2E0` | `0F F4` | `04` | `04:F40F` | `04:F2B6` | Offset $06. Suspended owner validation. |
| `04:F28F` | `11 D2` | `06` | `06:D211` | `04:F28E` | Immediate word stored at +$20. Descriptor reads use DBR $06. |
| `04:F435` | `8E E1` | `06` | `06:E18E` | `04:F434` | Signed horizontal launch component, indexed by four times the angle. |
| `04:F43A` | `90 E1` | `06` | `06:E190` | `04:F439` | Second word of each launch pair. Native positive Y points up. |
| `04:F611` | `25 D2` | `06` | `06:D225` | `04:F610` | Bank $06. Three four-byte pairs selected by Y = 0, 4 or 8. Nonnegative X, including zero, reads the positive entry. |
| `04:F616` | `27 D2` | `06` | `06:D227` | `04:F615` | Bank $06. Three four-byte pairs selected by Y = 0, 4 or 8. Negative X reads the following negative word. |
| `04:F61F` | `25 D2` | `06` | `06:D225` | `04:F61E` | Bank $06. Three four-byte pairs selected by Y = 0, 4 or 8. Zero Y is rewritten as positive, not kept at rest. |
| `04:F624` | `27 D2` | `06` | `06:D227` | `04:F623` | Bank $06. Three four-byte pairs selected by Y = 0, 4 or 8. Use the paired negative value for downward Y. |
| `04:F2BA` | `4A B9 04` | encoded | `04:B94A` | `04:F2B9` | Advance animation before player contact. |
| `04:F2BE` | `31 CB 04` | encoded | `04:CB31` | `04:F2BD` | Check contact even on the suspended-owner failure path. |
| `04:F2C2` | `AE F5` | `04` | `04:F5AE` | `04:F2C1` | Debit or skip the timer based on the new movement selector. |
| `04:F2C9` | `F0 F5` | `04` | `04:F5F0` | `04:F2C8` | Otherwise check integer Y against the camera. |
| `04:F2E7` | `33 D9 02` | encoded | `02:D933` | `04:F2E6` | The occupied record is freed here, one mode dispatch after the request. |
| `04:F2EC` | `8E D7 02` | encoded | `02:D78E` | `04:F2EB` | Integrate both components in free flight. |
| `04:F2F0` | `F7 C0 04` | encoded | `04:C0F7` | `04:F2EF` | Run side then vertical probes. |
| `04:F2F8` | `BB F4` | `04` | `04:F4BB` | `04:F2F7` | Resolve an impact and re-probe before considering the copy. |
| `04:F2FF` | `4E F4` | `04` | `04:F44E` | `04:F2FE` | Try reserving another record only once. |
| `04:F309` | `F3 D7 02` | encoded | `02:D7F3` | `04:F308` | Integrate X alone. Stored vertical velocity still affects equal-Y terrain selection. |
| `04:F30D` | `F7 C0 04` | encoded | `04:C0F7` | `04:F30C` | Recheck terrain with the saved velocity words. |
| `04:F332` | `77 F5` | `04` | `04:F577` | `04:F331` | Sample at (+8,-14). |
| `04:F337` | `88 F5` | `04` | `04:F588` | `04:F336` | Sample at (-10,-14) only when the first material was below $33. |
| `04:F394` | `12 D8 02` | encoded | `02:D812` | `04:F393` | Integrate Y alone. |
| `04:F398` | `F7 C0 04` | encoded | `04:C0F7` | `04:F397` | Resolve terrain at the current position. |
| `04:F3AF` | `45 F5` | `04` | `04:F545` | `04:F3AE` | First right-wall sample at (+14,+8). |
| `04:F3B6` | `56 F5` | `04` | `04:F556` | `04:F3B5` | First left-wall sample at (-14,+8). |
| `04:F3BB` | `67 F5` | `04` | `04:F567` | `04:F3BA` | Both sides share the second sample at Y -8. |
| `04:F42C` | `08 D3 04` | encoded | `04:D308` | `04:F42B` | Compute the launch angle once. |
| `04:F451` | `DE D8 02` | encoded | `02:D8DE` | `04:F450` | Search from the first projectile slot again. |
| `04:F4B0` | `67 B9 04` | encoded | `04:B967` | `04:F4AF` | Set its script without waiting for the child's dispatcher. |
| `04:F4B4` | `36 D6 02` | encoded | `02:D636` | `04:F4B3` | Submit now, regardless of the relative slot order. |
| `04:F4E8` | `F7 C0 04` | encoded | `04:C0F7` | `04:F4E7` | Re-run terrain with the new snapshot and displaced X. |
| `04:F529` | `F7 C0 04` | encoded | `04:C0F7` | `04:F528` | Re-probe the displaced integer Y before copying. |
| `04:F5EC` | `36 D6 02` | encoded | `02:D636` | `04:F5EB` | Refresh both submission bits using the current position. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Resolve the side first. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Then choose the vertical direction. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Attempt overlap without an intervening +$01 mode rejection. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Test overlap on the alternate slot. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Attempt overlap before any new body mode check in this path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the default data bank after the startup copy.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; The preceding copy uses word registers. Enter the byte setup path here.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. Absolute data offsets in the capsule and spark controllers use this bank on the ordinary path.
```

### 00:DF1E

Claim a camera row using its source record in bank $3C.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)         ; Inspect the low byte of the five-byte WRAM row.
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; Skip an already occupied row.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Read the bank-relative ROM record offset from row +3 with Y now 3.
00:DF29  16  16   STA $18
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Switch the data bank from WRAM to $3C for the seven-byte placement.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F        ; Mask the type nibble. A Meta Capsule row has type 3.
00:DF39  16  16   ASL A
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; Use X = 6 for the normal enemy pool.
```

### 00:DF3F

Success returns byte A, word X. Copy integer coordinates and the unmodified placement parameter.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; Failure leaves the row available and bypasses the slot writes.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Mark the row occupied in bank $7E.
00:DF4C   8  16   PLB
00:DF4D   8  16   LDY #$0001
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Copy the low byte of Y. Record offsets 1 and 2 make the word.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Source offset 3 becomes ID $16 on the twelve capsule rows.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Source offset 4 distinguishes the floor and ceiling mounts.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Strip the three upper bits of the packed X word.
00:DF72   8  16   STA $0006,X
00:DF75   8  16   INC $0000,X       ; Activate the reserved slot.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Retain the WRAM row offset for release.
00:DF7F  16  16   REP #$20          ; Failure enters with byte A, success with word A. Both select a word before restoring DBR.
00:DF81  16  16   PLB               ; Restore the data bank at the end of the allocation attempt.
```

### 02:D832

Dispatch by twice the type nibble in program bank $02.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30
02:D834  16  16   JMP ($D837,X)     ; Type 3 selects word $D83D.
```

### 02:D8A7

Search fifteen enemy slots. Carry Arm calls this same entry directly with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7  16  16   REP #$30          ; Force word registers even on the direct call from $07:B3EE.
02:D8A9  16  16   LDX #$0D18
02:D8AC  16  16   LDA $0000,X       ; The activity and mode bytes must both be zero.
02:D8AF  16  16   BEQ $02:D8C1
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8        ; Stop before the weapon pool.
02:D8BA  16  16   BCC $02:D8AC
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return with Z clear if the pool is full.
02:D8C0   8  16   RTL
```

### 02:D8C1

Enter the success path from the word-width vacancy test.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z set and byte A. X still holds the word slot address.
02:D8C3   8  16   RTL
```

### 00:D9B1

Choose ordinary or restricted projectile, intermediate and enemy passes in order.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B1   8   8   LDA $1F26         ; Check the projectile restriction byte.
00:D9B4   8   8   BEQ $00:D9BB
00:D9B6   8   8   JSR $DC7B         ; Invoke the restricted scan when set.
00:D9B9   8   8   BRA $00:D9BE
```

### 00:D9BB

Ordinary sparks run before normal enemy bodies.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BB   8   8   JSR $DC59         ; Ordinary sparks run before normal enemy bodies.
00:D9BE   8   8   LDX $1F28         ; Test the intervening pool independently.
00:D9C1   8   8   BEQ $00:D9C8
00:D9C3   8   8   JSR $DAC2
00:D9C6   8   8   BRA $00:D9CB
```

### 00:D9C8

This scan separates the spark and body passes.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; This scan separates the spark and body passes.
00:D9CB   8   8   LDA $1F27         ; Select how enemies will run.
00:D9CE   8   8   BEQ $00:D9D5
00:D9D0   8   8   JSR $DCE2         ; The restricted route can skip active controllers.
00:D9D3   8   8   BRA $00:D9D8
```

### 00:D9D5

Enter the ordinary enemy scan after projectiles. A new body-launched spark has missed this earlier scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D9D5   8   8   JSR $DCC0         ; Enter the ordinary enemy scan after projectiles. A new body-launched spark has missed this earlier scan.
```

### 00:D9F7

Bracket the player terrain test with the longer lower reach. Then choose the effect scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F7   8   8   LDA #$80
00:D9F9   8   8   STA $1F2E         ; Set the shared reach selector to $80 after the controller scans.
00:D9FC   8   8   LDX $1F2B
00:D9FF   8   8   BNE $00:DA05      ; The player call can be skipped, but the clear still runs.
00:DA01   8   8   JSL $04B58A       ; Switch to the player direct page for the ordinary terrain check.
00:DA05   8   8   STZ $1F2E         ; Restore the zero default before later work.
00:DA08   8   8   LDX $1F2B
00:DA0B   8   8   BNE $00:DA16
00:DA0D   8   8   JSR $DFC6
00:DA10   8   8   JSR $DD27
00:DA13   8   8   JSR $E0C6
00:DA16   8   8   LDX $1F29         ; Choose the small-effect pass after enemy dispatch.
00:DA19   8   8   BEQ $00:DA20
00:DA1B   8   8   JSR $DB2C         ; Restricted effect route.
00:DA1E   8   8   BRA $00:DA23
```

### 00:DA20

Ordinary effect dispatch can see a mount allocated by the body in the same update.

```asm
; Source    M   X   Instruction       Interpretation
00:DA20   8   8   JSR $DB07         ; Ordinary effect dispatch can see a mount allocated by the body in the same update.
```

### 04:B58A

Identify which object receives the temporary longer probe.

```asm
; Source    M   X   Instruction       Interpretation
04:B58A   8   8   PHD
04:B58B   8   8   REP #$20
04:B58D  16   8   LDA #$09D8        ; Use the player direct page.
04:B590  16   8   TCD
04:B591  16   8   SEP #$20
04:B593   8   8   LDA $64
04:B595   8   8   BNE $04:B5AB      ; A nonzero player +$64 bypasses the terrain call.
04:B597   8   8   JSL $04C0F7       ; The shared selector is set on this scheduler path.
04:B59B   8   8   REP #$21
04:B59D  16   8   LDA $08
04:B59F  16   8   ADC #$0010
04:B5A2  16   8   CMP $1E6A
04:B5A5  16   8   BPL $04:B5A9
04:B5A7  16   8   STA $08
04:B5A9  16   8   SEP #$20
04:B5AB   8   8   PLD               ; Restore the previous direct page.
04:B5AC   8   8   RTL
```

### 00:DCC0

Ordinary pass over fifteen $40-byte enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18
00:DCC5  16   8   TCD               ; Set the first record as D.
00:DCC6  16   8   SEP #$30          ; Set byte A and indices for each active body.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF
00:DCCC   8   8   JSR $DD10         ; Snapshot the prior position and dispatch by actor ID.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A changed restriction can redirect the rest of this scan.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Add one enemy stride.
00:DCDA  16   8   CMP #$10D8        ; The end is exclusive.
00:DCDD  16   8   BCC $00:DCC5
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Save integer position and use the program-bank enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Snapshot integer X for the current enemy.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Snapshot integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear just bit 7 in the last submission byte.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double the actor byte for a word index.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Enemy $16 uses $FA5B. Carry Arm $0F uses $FA4D.
```

### 00:FB75

Enter the capsule from the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:FB75   8   8   JSL $07C064       ; Long call to the body controller.
00:FB79   8   8   RTS               ; Return to the enemy loop.
```

### 00:DC59

Scan the eight sparks and other enemy projectiles by ascending slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318        ; Start the projectile pool.
00:DC5E  16   8   TCD
00:DC5F  16   8   SEP #$30
00:DC61   8   8   LDA $00
00:DC63   8   8   BEQ $00:DC68
00:DC65   8   8   JSR $DCA9         ; A newly allocated later record can still be visited.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; A changed restriction can alter the remaining visits.
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Add $40 to the direct page.
00:DC73  16   8   CMP #$1518        ; Stop at the start of the next pool.
00:DC76  16   8   BCC $00:DC5E
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 00:DCA9

Snapshot projectile coordinates and clear only the high submission bit.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save the integer X before any movement.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Save the integer Y for the later direction test.
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; A previous $81 becomes $01. A skipped submission can therefore remain eligible for contact.
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Select a word by twice the projectile ID.
```

### 00:F96B

Enter the spark from projectile ID $0A.

```asm
; Source    M   X   Instruction       Interpretation
00:F96B   8   8   JSL $04F242       ; The destination is independent of enemy ID $0A.
00:F96F   8   8   RTS
```

### 00:DB07

Use the separate $20-byte effect pool for the mount.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Begin the forty-slot pool at $1818.
00:DB0C  16   8   TCD
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Keep the low submission bit.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Effect $16 selects a different word from enemy $16.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Advance 32 bytes.
00:DB24  16   8   CMP #$1D18        ; End immediately before $1D18.
00:DB27  16   8   BCC $00:DB0C
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F61D

Effect $16 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F61D   8   8   JSL $02F6F6       ; Call the independent mount controller.
00:F621   8   8   RTS
```

### 02:E15C

Load the five-byte enemy row before the capsule overrides its receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear the word at +$30.
02:E160  16  16   LDA $0A           ; Read ID and parameter as a word.
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Subtract one from the masked ID.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the saved index after two shifts, giving 5 times 21 for ID $16.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01
02:E17F   8  16   LDA $E290,X       ; Load contact damage 2 from $06:E2F9.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X       ; Load HP 5 from $06:E2FA.
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X       ; Load active receiver 4 from $06:E2FB.
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X       ; Read row byte zero at $06:E2F7.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; Row byte one is $29. It indexes two WRAM pages.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Fetch the per-set byte that will also be copied to children.
02:E19F   8  16   STA $18
02:E1A1   8  16   LDA $7F8300,X     ; A second page supplies initial flags.
02:E1A5   8  16   STA $11
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Restore byte registers.
02:E1AB   8   8   RTL
```

### 00:FB52

Dispatch the stage $01 producer through the same enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
00:FB52   8   8   JSL $07B030       ; Enemy $0F is the Carry Arm controller.
00:FB56   8   8   RTS
```

### 07:B030

Carry Arm indexes mode words with byte X.

```asm
; Source    M   X   Instruction       Interpretation
07:B030   8   8   LDX $01
07:B032   8   8   JMP ($B035,X)     ; Select initialization or the deployed phase dispatcher.
```

### 07:B03B

Carry Arm can reject itself before installing its encounter state.

```asm
; Source    M   X   Instruction       Interpretation
07:B03B   8   8   LDA $1FC6
07:B03E   8   8   BIT #$40          ; Test the persistent disable bit.
07:B040   8   8   BEQ $07:B046
07:B042   8   8   JML $02D928       ; Disabled encounters release without producing a capsule.
```

### 07:B046

Initialize the encounter actor.

```asm
; Source    M   X   Instruction       Interpretation
07:B046   8   8   JSL $02E15C       ; Initialize the encounter actor.
07:B04A   8   8   LDA #$0C
07:B04C   8   8   STA $12
07:B04E   8   8   INC $30
07:B050   8   8   STZ $02
07:B052   8   8   STZ $03
07:B054   8   8   STZ $1F54         ; Clear both payload flags and the capsule flag together.
07:B057   8   8   REP #$20
07:B059  16   8   LDA $1E60
07:B05C  16   8   CLC
07:B05D  16   8   ADC #$0060
07:B060  16   8   STA $34
07:B062  16   8   LDA #$BD79
07:B065  16   8   STA $20
07:B067  16   8   LDA #$0960
07:B06A  16   8   STA $38           ; Initialize the deployment clock to $0960.
07:B06C  16   8   LDA #$FF80
07:B06F  16   8   STA $1C
07:B071  16   8   SEP #$20
07:B073   8   8   JSR $B3AD         ; Request a companion.
07:B076   8   8   LDA #$80
07:B078   8   8   STA $37           ; Seed the request counter with $80.
07:B07A   8   8   LDA #$00
07:B07C   8   8   JSL $04B967
07:B080   8   8   RTL
```

### 07:B081

Index the arena phases by even byte displacement.

```asm
; Source    M   X   Instruction       Interpretation
07:B081   8   8   LDX $02
07:B083   8   8   JMP ($B086,X)     ; The $0C entry selects the deployment timer and occupancy checks.
```

### 07:B17D

Service the deployment clock before testing the request counter.

```asm
; Source    M   X   Instruction       Interpretation
07:B17D   8   8   REP #$20
07:B17F  16   8   LDA $38           ; Test the full clock before decrementing.
07:B181  16   8   BEQ $07:B187
07:B183  16   8   DEC $38           ; This visit still belongs to the spawn window even if the result is zero.
07:B185  16   8   BRA $07:B196
```

### 07:B187

After expiry wait for both sparks and the full occupancy byte to clear.

```asm
; Source    M   X   Instruction       Interpretation
07:B187  16   8   SEP #$20          ; After expiry wait for both sparks and the full occupancy byte to clear.
07:B189   8   8   JSR $B417         ; Test every projectile slot for an active ID $0A.
07:B18C   8   8   BCS $07:B193
07:B18E   8   8   LDA $1F54         ; The exit test reads the entire byte, unlike the request mask.
07:B191   8   8   BEQ $07:B1BF
07:B193   8   8   JMP $B14E         ; Continue the common arm update while occupied.
```

### 07:B196

A non-expired deployment uses the byte request counter.

```asm
; Source    M   X   Instruction       Interpretation
07:B196  16   8   SEP #$20          ; A non-expired deployment uses the byte request counter.
07:B198   8   8   LDA $36
07:B19A   8   8   BNE $07:B1BB
07:B19C   8   8   LDA $1F54
07:B19F   8   8   AND #$07          ; Only the low three bits select spawn actions.
07:B1A1   8   8   CMP #$07
07:B1A3   8   8   BEQ $07:B1AE      ; All three occupants force the short retry.
07:B1A5   8   8   CMP #$03
07:B1A7   8   8   BNE $07:B1B4      ; Bits 0 and 1 alone request the single-use capsule.
07:B1A9   8   8   JSR $B3EE         ; A failed allocation leaves bit 2 clear. The counter still advances.
07:B1AC   8   8   BRA $07:B1BB
```

### 07:B1AE

Load $C4 before increment, reaching zero after 60 total increments.

```asm
; Source    M   X   Instruction       Interpretation
07:B1AE   8   8   LDA #$C4          ; Load $C4 before increment, reaching zero after 60 total increments.
07:B1B0   8   8   STA $36
07:B1B2   8   8   BRA $07:B1BB
```

### 07:B1B4

If a capsule exists without both payloads, use the same short retry.

```asm
; Source    M   X   Instruction       Interpretation
07:B1B4   8   8   BIT #$04          ; If a capsule exists without both payloads, use the same short retry.
07:B1B6   8   8   BNE $07:B1AE
07:B1B8   8   8   JSR $B399         ; The other request is enemy $0A, separate from the projectile ID.
07:B1BB   8   8   INC $36           ; Increment even when no new actor was allocated.
07:B1BD   8   8   BRA $07:B14E
```

### 07:B3EE

Allocate a ceiling single-use actor independently of the placement stream.

```asm
; Source    M   X   Instruction       Interpretation
07:B3EE   8   8   JSL $02D8A7       ; Ask for one of fifteen ordinary $40-byte enemy records.
```

### 07:B3F2

The enemy allocator returns byte A and word X, with the reservation result in Z.

```asm
; Source    M   X   Instruction       Interpretation
07:B3F2   8  16   BNE $07:B414      ; Failure skips the occupancy write.
07:B3F4   8  16   LDA #$04
07:B3F6   8  16   TSB $1F54         ; Set bit 2 only on success.
07:B3F9   8  16   INC $0000,X
07:B3FC   8  16   LDA #$16
07:B3FE   8  16   STA $000A,X       ; Set enemy ID $16.
07:B401   8  16   LDA #$03
07:B403   8  16   STA $000B,X       ; Parameter 3 sets both ceiling and single-use bits.
07:B406   8  16   REP #$20
07:B408  16  16   LDA #$1484
07:B40B  16  16   STA $0005,X       ; Fixed integer X is $1484.
07:B40E  16  16   LDA #$0562
07:B411  16  16   STA $0008,X       ; Fixed integer Y is $0562. No event-row link is assigned here.
07:B414  16  16   SEP #$30          ; Failure has byte A and success has word A. Restore both byte widths on either exit.
07:B416   8   8   RTS
```

### 07:B417

Delay the arena exit while any occupied projectile slot has ID $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:B417   8   8   REP #$30
07:B419  16  16   LDY #$1318        ; Begin at $1318.
07:B41C  16  16   SEP #$20
07:B41E   8  16   LDA $000A,Y
07:B421   8  16   CMP #$0A          ; Check ID first. Empty records can retain old IDs.
07:B423   8  16   BNE $07:B42A
07:B425   8  16   LDA $0000,Y
07:B428   8  16   BNE $07:B43D      ; Any nonzero activity counts, including a spark pending release.
07:B42A   8  16   REP #$20
07:B42C  16  16   TYA
07:B42D  16  16   CLC
07:B42E  16  16   ADC #$0040
07:B431  16  16   CMP #$1518        ; Stop before $1518.
07:B434  16  16   BCS $07:B439
07:B436  16  16   TAY
07:B437  16  16   BRA $07:B41C
```

### 07:B439

A full miss returns carry clear.

```asm
; Source    M   X   Instruction       Interpretation
07:B439  16  16   SEP #$30          ; A full miss returns carry clear.
07:B43B   8   8   CLC
07:B43C   8   8   RTS
```

### 07:B43D

Return carry set for an occupied spark.

```asm
; Source    M   X   Instruction       Interpretation
07:B43D   8  16   SEP #$31          ; Return carry set for an occupied spark.
07:B43F   8   8   RTS
```

### 07:C064

Dispatch the body by even mode byte in program bank $07.

```asm
; Source    M   X   Instruction       Interpretation
07:C064   8   8   LDX $01           ; Load the raw mode offset.
07:C066   8   8   JSR ($C06A,X)     ; Use one of the six mode words before $C076.
07:C069   8   8   RTL
```

### 07:C076

Initialize the body, then follow the controller and two contact passes.

```asm
; Source    M   X   Instruction       Interpretation
07:C076   8   8   JSL $02E15C       ; Load the default ID row in bank $06 using the generic initializer.
07:C07A   8   8   LDA $28
07:C07C   8   8   STA $39           ; Preserve the active receiver before setting the closed value.
07:C07E   8   8   LDA #$0D
07:C080   8   8   STA $28           ; Install receiver $0D.
07:C082   8   8   LDA #$06
07:C084   8   8   STA $12           ; Use submission class 6.
07:C086   8   8   LDA #$02
07:C088   8   8   STA $01           ; Enable ordinary mode 2.
07:C08A   8   8   STZ $02
07:C08C   8   8   STZ $3B           ; Clear the mount release byte.
07:C08E   8   8   LDA $0B
07:C090   8   8   AND #$01          ; Test parameter bit 0.
07:C092   8   8   BEQ $07:C098
07:C094   8   8   LDA #$80
07:C096   8   8   TSB $11           ; Add the vertical flip for ceiling placements.
07:C098   8   8   LDA $11
07:C09A   8   8   STA $10           ; Preserve orientation for later visits and the independent mount.
07:C09C   8   8   REP #$20
07:C09E  16   8   LDA #$C079
07:C0A1  16   8   STA $20           ; Install the bank-$06 descriptor offset.
07:C0A3  16   8   STZ $1A
07:C0A5  16   8   STZ $1C           ; The body has no initial vertical velocity.
07:C0A7  16   8   SEP #$20
07:C0A9   8   8   STZ $1F
07:C0AB   8   8   STZ $1E
07:C0AD   8   8   STZ $35           ; Reset the action phase index.
07:C0AF   8   8   STZ $2F
07:C0B1   8   8   JSR $C2A7         ; Try allocating a mount. Failure does not cancel initialization.
07:C0B4   8   8   LDA #$09
07:C0B6   8   8   JSL $04B967       ; Set the waiting script.
07:C0BA   8   8   LDA $0B
07:C0BC   8   8   AND #$02          ; Test parameter bit 1.
07:C0BE   8   8   BEQ $07:C0CA
07:C0C0   8   8   LDA #$02
07:C0C2   8   8   STA $02           ; Automatic mounts start in opening state 2, bypassing the X test.
07:C0C4   8   8   LDA #$01
07:C0C6   8   8   JSL $04B967       ; Select the opening script.
07:C0CA   8   8   RTS
```

### 07:C0CB

Auxiliary mode 6 resets the mode before joining the ordinary body.

```asm
; Source    M   X   Instruction       Interpretation
07:C0CB   8   8   LDA #$02          ; Auxiliary mode 6 resets the mode before joining the ordinary body.
07:C0CD   8   8   STA $01
07:C0CF   8   8   BRA $07:C0DC      ; Continue directly at the common submission path.
```

### 07:C0D1

Auxiliary mode 8 performs the same mode reset.

```asm
; Source    M   X   Instruction       Interpretation
07:C0D1   8   8   LDA #$02          ; Auxiliary mode 8 performs the same mode reset.
07:C0D3   8   8   STA $01
07:C0D5   8   8   BRA $07:C0DC      ; Rejoin ordinary submission.
```

### 07:C0D7

Auxiliary mode $0A delegates to a shared routine.

```asm
; Source    M   X   Instruction       Interpretation
07:C0D7   8   8   JSL $02DDF6       ; Auxiliary mode $0A delegates to a shared routine.
07:C0DB   8   8   RTS
```

### 07:C0DC

Reapply the saved flags.

```asm
; Source    M   X   Instruction       Interpretation
07:C0DC   8   8   LDA $10           ; Reapply the saved flags.
07:C0DE   8   8   TSB $11
07:C0E0   8   8   JSL $02D636       ; Submit and update the in-window byte before state dispatch.
07:C0E4   8   8   LDA $0E
07:C0E6   8   8   BEQ $07:C118      ; Failed submission bypasses actions and weapons.
07:C0E8   8   8   LDX $02
07:C0EA   8   8   JSR ($C121,X)     ; State words are indexed by the raw byte, with no additional shift.
07:C0ED   8   8   LDA $02           ; Re-read the substate after the handler, including a closing transition to 4.
07:C0EF   8   8   BEQ $07:C113      ; Only a zero substate bypasses both contact passes here.
07:C0F1   8   8   LDA $35           ; A nonzero action phase selects the stored receiver.
07:C0F3   8   8   BNE $07:C0FB
07:C0F5   8   8   LDA #$0D
07:C0F7   8   8   STA $28           ; Phase zero uses $0D, including the last closing update.
07:C0F9   8   8   BRA $07:C0FF
```

### 07:C0FB

Restore the ID-row receiver for the exposed period.

```asm
; Source    M   X   Instruction       Interpretation
07:C0FB   8   8   LDA $39           ; Restore the ID-row receiver for the exposed period.
07:C0FD   8   8   STA $28
07:C0FF   8   8   JSL $04CB74       ; Try the first eligible weapon before advancing animation.
07:C103   8   8   BEQ $07:C10B
07:C105   8   8   BMI $07:C114      ; A negative result bypasses the remaining checks and selects the lethal exit.
07:C107   8   8   LDA #$0E
07:C109   8   8   TRB $11           ; Clear mask $0E on a positive result.
07:C10B   8   8   JSL $04B94A       ; Advance the current script.
07:C10F   8   8   JSL $04CB31       ; Player contact runs after the state and receiver checks.
07:C113   8   8   RTS
```

### 07:C114

Exit code zero selects fragments and a drop on the next visit.

```asm
; Source    M   X   Instruction       Interpretation
07:C114   8   8   STZ $02           ; Exit code zero selects fragments and a drop on the next visit.
07:C116   8   8   BRA $07:C11C      ; Skip the silent-exit selector.
```

### 07:C118

Exit code 2 records offscreen release.

```asm
; Source    M   X   Instruction       Interpretation
07:C118   8   8   LDA #$02          ; Exit code 2 records offscreen release.
07:C11A   8   8   STA $02
07:C11C   8   8   LDA #$04
07:C11E   8   8   STA $01           ; Request mode 4. Storage is still occupied until a later visit.
07:C120   8   8   RTS
```

### 07:C12B

Retire the body and distinguish the camera row from the Carry Arm flag.

```asm
; Source    M   X   Instruction       Interpretation
07:C12B   8   8   REP #$20
07:C12D  16   8   LDA #$0002
07:C130  16   8   STA $3B           ; Word write releases the independent mount with low byte 2.
07:C132  16   8   STZ $3E           ; Clear both bytes at +$3E.
07:C134  16   8   SEP #$20
07:C136   8   8   LDA $02
07:C138   8   8   BNE $07:C18B      ; Any nonzero exit code skips the lethal effects.
07:C13A   8   8   LDA #$02
07:C13C   8   8   STA $0000
07:C13F   8   8   LDA #$2B
07:C141   8   8   STA $0001
07:C144   8   8   LDA #$00
07:C146   8   8   JSL $02D96D       ; First of seven fragment requests.
07:C14A   8   8   LDA #$01
07:C14C   8   8   JSL $02D96D
07:C150   8   8   LDA #$02
07:C152   8   8   JSL $02D96D
07:C156   8   8   LDA #$02
07:C158   8   8   JSL $02D96D
07:C15C   8   8   LDA #$02
07:C15E   8   8   JSL $02D96D       ; Selector input 2 is requested three times.
07:C162   8   8   LDA #$03
07:C164   8   8   JSL $02D96D
07:C168   8   8   LDA #$03
07:C16A   8   8   JSL $02D96D       ; The last request uses input 3.
07:C16E   8   8   JSL $04D6E0       ; Request the small explosion.
07:C172   8   8   LDX $1F2F         ; Use the last weapon index as a byte.
07:C175   8   8   LDA $BC26,X       ; Read the override at $06:BC26 plus the index.
07:C178   8   8   BEQ $07:C185
07:C17A   8   8   DEC A
07:C17B   8   8   BEQ $07:C181      ; A nonzero override of 1 chooses row 7.
07:C17D   8   8   LDA #$08          ; Larger nonzero values choose row 8.
07:C17F   8   8   BRA $07:C187
```

### 07:C181

Select row 7.

```asm
; Source    M   X   Instruction       Interpretation
07:C181   8   8   LDA #$07          ; Select row 7.
07:C183   8   8   BRA $07:C187
```

### 07:C185

Zero selects the ordinary row 3.

```asm
; Source    M   X   Instruction       Interpretation
07:C185   8   8   LDA #$03          ; Zero selects the ordinary row 3.
07:C187   8   8   JSL $04D5E5       ; Apply the chosen drop row.
07:C18B   8   8   LDA $0B
07:C18D   8   8   AND #$02          ; Single-use bit 1 determines release semantics even after lethal damage.
07:C18F   8   8   BEQ $07:C19B
07:C191   8   8   LDA #$04
07:C193   8   8   TRB $1F54         ; Remove only the capsule bit from the arena occupancy byte.
07:C196   8   8   JSL $02D928       ; Free the actor directly, leaving any stale +$0C unexamined.
07:C19A   8   8   RTS
```

### 07:C19B

Reusable actors instead rearm the linked camera row if present.

```asm
; Source    M   X   Instruction       Interpretation
07:C19B   8   8   JSL $02D917       ; Reusable actors instead rearm the linked camera row if present.
07:C19F   8   8   RTS
```

### 02:D917

Rearm a reusable placement before falling through to common release.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Read the bank-$7E row offset.
02:D91D   8  16   BEQ $02:D928      ; Zero suppresses the external write.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB
02:D924   8  16   STZ $0000,X       ; Clear the occupied byte at that exact offset.
02:D927   8  16   PLB
```

### 02:D928

Release a body or mount. Direct calls use byte X and rearm fallthrough retains word X.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and mode together.
02:D92C  16   8   STZ $02           ; Clear the two substate bytes.
02:D92E  16   8   STZ $0E           ; Clear submission and script status. The marker link itself is not erased.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 07:C1A0

Compare whole X coordinates only while waiting.

```asm
; Source    M   X   Instruction       Interpretation
07:C1A0   8   8   REP #$20
07:C1A2  16   8   LDA $05
07:C1A4  16   8   SEC
07:C1A5  16   8   SBC $09DD         ; Subtract player integer X from body X.
07:C1A8  16   8   BPL $07:C1AE      ; Negate a negative difference.
07:C1AA  16   8   EOR #$FFFF
07:C1AD  16   8   INC A
07:C1AE  16   8   CMP #$0070        ; Test magnitude against 112 with the word subtraction result.
07:C1B1  16   8   SEP #$20
07:C1B3   8   8   BPL $07:C1BF      ; BPL rejects equality and larger ordinary stage distances. SEP preserved N.
07:C1B5   8   8   LDA #$02
07:C1B7   8   8   STA $02           ; Latch the opening state.
07:C1B9   8   8   LDA #$01
07:C1BB   8   8   JSL $04B967       ; Install selector 1 before the shared animation pass.
07:C1BF   8   8   RTS
```

### 07:C1C0

React to completion of the opening script.

```asm
; Source    M   X   Instruction       Interpretation
07:C1C0   8   8   LDA $0F
07:C1C2   8   8   BPL $07:C1D5      ; Wait until the previously stored status is negative.
07:C1C4   8   8   LDA #$02
07:C1C6   8   8   JSL $04B967       ; Select the ready script.
07:C1CA   8   8   JSR $C2E8         ; Consume a random draw even though firing later replaces the timer.
07:C1CD   8   8   LDA #$02
07:C1CF   8   8   STA $3B           ; Release the mount.
07:C1D1   8   8   LDA #$04
07:C1D3   8   8   STA $02           ; Enter action state 4.
07:C1D5   8   8   RTS
```

### 07:C1D6

Use the prior script status to sequence extension, shot, hold and retraction.

```asm
; Source    M   X   Instruction       Interpretation
07:C1D6   8   8   LDA $0F
07:C1D8   8   8   BPL $07:C21F      ; Hold the current action until the end marker.
07:C1DA   8   8   LDA $35
07:C1DC   8   8   BEQ $07:C1F6      ; Phase 0 selects extension.
07:C1DE   8   8   CMP #$01
07:C1E0   8   8   BEQ $07:C1FE      ; Phase 1 requests a shot.
07:C1E2   8   8   CMP #$02
07:C1E4   8   8   BEQ $07:C20D      ; Phase 2 enters or continues the hold.
07:C1E6   8   8   LDA #$02
07:C1E8   8   8   JSL $04B967       ; Completing retraction selects the ready script.
07:C1EC   8   8   JSR $C2E8         ; Draw the cooldown before testing the single-use flag on the next state.
07:C1EF   8   8   STZ $35           ; Return to the closed receiver on this very visit.
07:C1F1   8   8   LDA #$06
07:C1F3   8   8   STA $02           ; Enter rest state 6.
07:C1F5   8   8   RTS
```

### 07:C1F6

Extension starts with selector 3.

```asm
; Source    M   X   Instruction       Interpretation
07:C1F6   8   8   LDA #$03          ; Extension starts with selector 3.
07:C1F8   8   8   JSL $04B967
07:C1FC   8   8   BRA $07:C21D      ; Advance the phase and expose the body for the common checks.
```

### 07:C1FE

Select firing script 6.

```asm
; Source    M   X   Instruction       Interpretation
07:C1FE   8   8   LDA #$06          ; Select firing script 6.
07:C200   8   8   JSL $04B967
07:C204   8   8   JSR $C24E         ; Attempt one spark allocation.
07:C207   8   8   LDA #$30
07:C209   8   8   STA $37           ; Store 48 regardless of allocation success.
07:C20B   8   8   BRA $07:C21D      ; Proceed even when no slot was available.
```

### 07:C20D

Select script 4 before decrementing the hold.

```asm
; Source    M   X   Instruction       Interpretation
07:C20D   8   8   LDA #$04          ; Select script 4 before decrementing the hold.
07:C20F   8   8   JSL $04B967
07:C213   8   8   DEC $37           ; Spend the first hold count immediately.
07:C215   8   8   BNE $07:C21F      ; Continue to hold while nonzero.
07:C217   8   8   LDA #$05
07:C219   8   8   JSL $04B967       ; Select retraction on the zero visit.
07:C21D   8   8   INC $35           ; Increment the action phase after each of these transitions.
07:C21F   8   8   RTS
```

### 07:C220

Reusable rest and automatic closure have different continuations.

```asm
; Source    M   X   Instruction       Interpretation
07:C220   8   8   LDA $0B
07:C222   8   8   AND #$02
07:C224   8   8   BNE $07:C22F      ; Single-use mounts skip the rest countdown.
07:C226   8   8   DEC $37           ; Reusable mounts decrement even when the player has moved away.
07:C228   8   8   BNE $07:C22E
07:C22A   8   8   LDA #$04
07:C22C   8   8   STA $02           ; Re-enter action state 4 without the original distance check.
07:C22E   8   8   RTS
```

### 07:C22F

Start closure with selector 13.

```asm
; Source    M   X   Instruction       Interpretation
07:C22F   8   8   LDA #$0D          ; Start closure with selector 13.
07:C231   8   8   JSL $04B967
07:C235   8   8   STZ $3B           ; Reopen the mount latch.
07:C237   8   8   JSR $C2A7         ; A fresh effect request can fail without blocking closure.
07:C23A   8   8   LDA #$08
07:C23C   8   8   STA $02           ; Enter state 8.
07:C23E   8   8   RTS
```

### 07:C23F

Check the previous script status.

```asm
; Source    M   X   Instruction       Interpretation
07:C23F   8   8   LDA $0F           ; Check the previous script status.
07:C241   8   8   BPL $07:C24D
07:C243   8   8   LDA #$02
07:C245   8   8   STA $3B           ; Release the mount again on completion.
07:C247   8   8   LDA #$04
07:C249   8   8   STA $01           ; Schedule mode 4.
07:C24B   8   8   STA $02           ; Store exit reason 4. The subsequent read at $C0ED sees nonzero and continues.
07:C24D   8   8   RTS
```

### 07:C24E

Spawn projectile $0A, preserving coordinate fractions owned by its slot.

```asm
; Source    M   X   Instruction       Interpretation
07:C24E   8   8   REP #$10
07:C250   8  16   JSL $02D8DE       ; Reserve a projectile. The allocation helper returns word X.
07:C254   8  16   BNE $07:C2A4      ; Failure reaches the return without the success cue.
07:C256   8  16   INC $0000,X
07:C259   8  16   LDA #$0A
07:C25B   8  16   STA $000A,X       ; Write projectile ID $0A.
07:C25E   8  16   LDA $18
07:C260   8  16   STA $0018,X       ; Copy the per-set byte.
07:C263   8  16   LDA $16
07:C265   8  16   STA $0016,X       ; Copy the script set.
07:C268   8  16   STZ $000B,X       ; Parameter zero selects the single known initializer.
07:C26B   8  16   STZ $0036,X
07:C26E   8  16   STZ $0038,X       ; Clear the copied-flight flag.
07:C271   8  16   STZ $0002,X       ; Initialize the movement selector.
07:C274   8  16   LDY #$0000
07:C277   8  16   LDA $11
07:C279   8  16   STA $0011,X       ; Copy current body orientation.
07:C27C   8  16   BIT #$80          ; A negative vertical orientation bit selects Y index zero.
07:C27E   8  16   REP #$20
07:C280  16  16   BNE $07:C285
07:C282  16  16   LDY #$0002        ; Floor launch uses word offset two instead.
07:C285  16  16   TYA
07:C286  16  16   AND #$00FF
07:C289  16  16   TAY
07:C28A  16  16   LDA $05
07:C28C  16  16   STA $0005,X       ; Copy integer X only.
07:C28F  16  16   LDA $08
07:C291  16  16   CLC
07:C292  16  16   ADC $C087,Y       ; Add +8 for a ceiling body or -8 for a floor body from bank $06.
07:C295  16  16   STA $0008,X
07:C298  16  16   TDC               ; The current D register is the raw owner address.
07:C299  16  16   STA $003E,X       ; Store the word link at projectile +$3E.
07:C29C  16  16   SEP #$30
07:C29E   8   8   LDA #$2F
07:C2A0   8   8   JSL $01802B       ; Request the cue after all writes.
07:C2A4   8   8   SEP #$10          ; Normalize indices. Allocation failure arrives with word X.
07:C2A6   8   8   RTS
```

### 07:C2A7

Attach a distinct small-effect record to the same owner.

```asm
; Source    M   X   Instruction       Interpretation
07:C2A7   8   8   REP #$10
07:C2A9   8  16   JSL $02D859       ; Reserve a $20-byte effect record instead of a projectile.
07:C2AD   8  16   BNE $07:C2E5      ; Skip the mount if none is available.
07:C2AF   8  16   INC $0000,X
07:C2B2   8  16   LDA #$16
07:C2B4   8  16   STA $000A,X       ; Set the effect ID to $16.
07:C2B7   8  16   LDA $18
07:C2B9   8  16   STA $0018,X
07:C2BC   8  16   LDA $16
07:C2BE   8  16   STA $0016,X
07:C2C1   8  16   LDA $10
07:C2C3   8  16   STA $0011,X       ; Use the stable orientation rather than the current frame flags.
07:C2C6   8  16   LDA #$08
07:C2C8   8  16   STA $000B,X       ; Pass selector 8 to the effect.
07:C2CB   8  16   LDA $0B
07:C2CD   8  16   AND #$01          ; Parameter bit 0 chooses the signed word after doubling.
07:C2CF   8  16   ASL A
07:C2D0   8  16   TAY
07:C2D1   8  16   REP #$20
07:C2D3  16  16   LDA $05
07:C2D5  16  16   STA $0005,X       ; Write only the integer part of X.
07:C2D8  16  16   LDA $08
07:C2DA  16  16   CLC
07:C2DB  16  16   ADC $C083,Y       ; Add +32 for a floor mount or -32 for a ceiling mount.
07:C2DE  16  16   STA $0008,X
07:C2E1  16  16   TDC               ; Capture D while it still identifies the body.
07:C2E2  16  16   STA $001E,X       ; The short record keeps its owner at +$1E.
07:C2E5  16  16   SEP #$30          ; Failure reaches here with byte A and success with word A. Both have word X until this instruction.
07:C2E7   8   8   RTS
```

### 07:C2E8

Choose one of two cooldowns from the updated generator byte.

```asm
; Source    M   X   Instruction       Interpretation
07:C2E8   8   8   JSL $04BE35       ; Advance the generator even on the single-use path.
07:C2EC   8   8   LDA $09D6
07:C2EF   8   8   AND #$01          ; Select using only bit 0.
07:C2F1   8   8   BEQ $07:C2F7
07:C2F3   8   8   LDA #$B0          ; Odd chooses 176.
07:C2F5   8   8   BRA $07:C2F9
```

### 07:C2F7

Even chooses 240.

```asm
; Source    M   X   Instruction       Interpretation
07:C2F7   8   8   LDA #$F0          ; Even chooses 240.
07:C2F9   8   8   STA $37           ; Overwrite the shared hold and cooldown byte.
07:C2FB   8   8   RTS
```

### 02:D859

The shared small-effect allocator tests a two-byte vacancy.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; First effect record.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Success shares the word-X return at $D8C1.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return nonzero for exhaustion.
02:D872   8  16   RTL
```

### 02:F6F6

Dispatch effect $16 by mode.

```asm
; Source    M   X   Instruction       Interpretation
02:F6F6   8   8   LDX $01
02:F6F8   8   8   JSR ($F6FC,X)     ; Three mode words precede the initialization code.
02:F6FB   8   8   RTL
```

### 02:F702

The mount submits before reading the body latch.

```asm
; Source    M   X   Instruction       Interpretation
02:F702   8   8   SEP #$30
02:F704   8   8   STZ $12           ; Select submission class zero.
02:F706   8   8   LDA #$02
02:F708   8   8   STA $01           ; Move into ordinary mode.
02:F70A   8   8   LDA $11
02:F70C   8   8   AND #$CF          ; Clear bits 4 and 5.
02:F70E   8   8   STA $11
02:F710   8   8   LDA $0B
02:F712   8   8   JSL $04B967       ; Select the script supplied by the body.
02:F716   8   8   RTS
```

### 02:F717

The normal mount pass does not test an owner ID.

```asm
; Source    M   X   Instruction       Interpretation
02:F717   8   8   SEP #$20          ; The normal mount pass does not test an owner ID.
02:F719   8   8   JSL $02D636       ; Submit before the latch test.
02:F71D   8   8   REP #$10
02:F71F   8  16   LDX $1E           ; Load the saved owner address as a word.
02:F721   8  16   LDA $003B,X       ; Read one byte from owner +$3B without an activity or generation check.
02:F724   8  16   SEP #$10
02:F726   8   8   CMP #$02
02:F728   8   8   BEQ $02:F72B      ; Only the value 2 causes this branch to release.
02:F72A   8   8   RTS
```

### 02:F72B

Free the mount immediately after the final submission.

```asm
; Source    M   X   Instruction       Interpretation
02:F72B   8   8   JSL $02D928       ; Free the mount immediately after the final submission.
02:F72F   8   8   RTS
```

### 02:D636

Common window test updates the submission byte before the priority queue dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Compare integer X relative to camera left.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; The accepted X interval is [-32,288).
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Compare integer Y relative to camera top.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; The accepted Y interval is [-32,256).
02:D654  16   8   BCC $02:D65B
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Outside the window clear both submission bits.
02:D65A   8   8   RTL
```

### 02:D65B

In the window restore byte A.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; In the window restore byte A.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set both the persistent and fresh bits.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Dispatch through the queue class word.
```

### 02:D8DE

Find one free projectile among eight word-tested records.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Begin at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Success arrives at $D8F8 with word A and indices.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Add the projectile stride.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Compare to the exclusive upper bound.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Enter the success path from the word-width vacancy test.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Restore byte A before writing the provisional receiver.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; This default is overwritten by spark initialization.
02:D8FF   8  16   SEP #$22          ; Set Z to indicate success and retain word X.
02:D901   8  16   RTL
```

### 04:F242

Dispatch the spark by its even mode offset.

```asm
; Source    M   X   Instruction       Interpretation
04:F242   8   8   LDX $01
04:F244   8   8   JSR ($F248,X)     ; Use the six words preceding $F254.
04:F247   8   8   RTL
```

### 04:F254

Initialize without movement, contact, timer debit or normal submission.

```asm
; Source    M   X   Instruction       Interpretation
04:F254   8   8   LDA #$02
04:F256   8   8   STA $01           ; Change the mode to 2.
04:F258   8   8   STZ $1F
04:F25A   8   8   STZ $1E
04:F25C   8   8   STZ $2F           ; Clear the override that suppresses lower reach.
04:F25E   8   8   LDX $0B           ; Both producers explicitly pass zero. Only one word precedes the initializer.
04:F260   8   8   JSR ($F264,X)     ; Dispatch the parameter directly.
04:F263   8   8   RTS
```

### 04:F266

Configure the original or an inherited spark without spending a travel count.

```asm
; Source    M   X   Instruction       Interpretation
04:F266   8   8   LDA #$04
04:F268   8   8   STA $12           ; Set submission class 4.
04:F26A   8   8   LDA #$02
04:F26C   8   8   STA $26           ; Set contact damage to 2.
04:F26E   8   8   LDA #$03
04:F270   8   8   STA $27           ; Set HP to 3.
04:F272   8   8   STZ $30
04:F274   8   8   LDA #$01
04:F276   8   8   STA $28           ; Replace the provisional receiver with 1.
04:F278   8   8   LDA $38
04:F27A   8   8   BNE $04:F28C      ; Copied state preserves the inherited timer, tangent and movement selector.
04:F27C   8   8   LDA #$1E
04:F27E   8   8   STA $37           ; The original waits for 30 active visits.
04:F280   8   8   STZ $34           ; Clear the initial surface mask.
04:F282   8   8   STZ $38
04:F284   8   8   LDA #$06
04:F286   8   8   STA $02           ; Start in suspended state 6.
04:F288   8   8   STZ $1F
04:F28A   8   8   STZ $1E
04:F28C   8   8   REP #$20
04:F28E  16   8   LDA #$D211
04:F291  16   8   STA $20           ; Use the ten-byte descriptor at $06:D211.
04:F293  16   8   SEP #$20
04:F295   8   8   LDA #$07
04:F297   8   8   JSL $04B967       ; Script 7 is common to both producers.
04:F29B   8   8   RTS
```

### 04:F29C

Auxiliary mode 6 combines the sign of +$33 and a countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:F29C   8   8   LDA $33           ; Auxiliary mode 6 combines the sign of +$33 and a countdown.
04:F29E   8   8   BMI $04:F2A4
04:F2A0   8   8   DEC $30
04:F2A2   8   8   BNE $04:F2B4      ; A nonzero countdown can still reach the active pass.
04:F2A4   8   8   JSL $02DB3F       ; Delegate an expired or negative case.
04:F2A8   8   8   RTS
```

### 04:F2A9

Auxiliary mode 8 reinstates normal mode.

```asm
; Source    M   X   Instruction       Interpretation
04:F2A9   8   8   LDA #$02          ; Auxiliary mode 8 reinstates normal mode.
04:F2AB   8   8   STA $01
04:F2AD   8   8   BRA $04:F2B4      ; Continue directly to movement.
```

### 04:F2AF

Auxiliary mode $0A delegates.

```asm
; Source    M   X   Instruction       Interpretation
04:F2AF   8   8   JSL $02DDF6       ; Auxiliary mode $0A delegates.
04:F2B3   8   8   RTS
```

### 04:F2B4

Load the raw movement offset.

```asm
; Source    M   X   Instruction       Interpretation
04:F2B4   8   8   LDX $02           ; Load the raw movement offset.
04:F2B6   8   8   JSR ($F2DA,X)     ; Shared return point also receives handlers that just set mode 4.
04:F2B9   8   8   JSL $04B94A       ; Advance animation before player contact.
04:F2BD   8   8   JSL $04CB31       ; Check contact even on the suspended-owner failure path.
04:F2C1   8   8   JSR $F5AE         ; Debit or skip the timer based on the new movement selector.
04:F2C4   8   8   LDA $37
04:F2C6   8   8   BEQ $04:F2D3      ; If lifetime reached zero, request release without running the camera-top check.
04:F2C8   8   8   JSR $F5F0         ; Otherwise check integer Y against the camera.
04:F2CB   8   8   RTS
```

### 04:F2CC

This separate mode-4 setter has no incoming edge in the traced ordinary path.

```asm
; Source    M   X   Instruction       Interpretation
04:F2CC   8   8   LDA #$04          ; This separate mode-4 setter has no incoming edge in the traced ordinary path.
04:F2CE   8   8   STA $01
04:F2D0   8   8   STA $02           ; Its substate differs from the lifetime-zero case.
04:F2D2   8   8   RTS
```

### 04:F2D3

Expiry sets mode 4.

```asm
; Source    M   X   Instruction       Interpretation
04:F2D3   8   8   LDA #$04          ; Expiry sets mode 4.
04:F2D5   8   8   STA $01
04:F2D7   8   8   STZ $02           ; Clear the movement byte on this exit.
04:F2D9   8   8   RTS
```

### 04:F2E2

Release in mode 4, or move and test the initial free flight.

```asm
; Source    M   X   Instruction       Interpretation
04:F2E2   8   8   LDA $02
04:F2E4   8   8   BNE $04:F2E6      ; Both paths lead to the same release call.
04:F2E6   8   8   JSL $02D933       ; The occupied record is freed here, one mode dispatch after the request.
04:F2EA   8   8   RTS
```

### 04:F2EB

Integrate both components in free flight.

```asm
; Source    M   X   Instruction       Interpretation
04:F2EB   8   8   JSL $02D78E       ; Integrate both components in free flight.
04:F2EF   8   8   JSL $04C0F7       ; Run side then vertical probes.
04:F2F3   8   8   LDA $2B
04:F2F5   8   8   BEQ $04:F303      ; Continue flying on a clear result.
04:F2F7   8   8   JSR $F4BB         ; Resolve an impact and re-probe before considering the copy.
04:F2FA   8   8   LDA $38
04:F2FC   8   8   BNE $04:F303      ; A previous attempt or copied spark suppresses splitting.
04:F2FE   8   8   JSR $F44E         ; Try reserving another record only once.
04:F301   8   8   INC $38           ; Consume the opportunity even when the pool was full.
04:F303   8   8   RTS
```

### 02:D933

Release a projectile without clearing its entire record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear the activity and mode word.
02:D937  16   8   STZ $02           ; Clear the movement pair.
02:D939  16   8   STZ $0E           ; Clear submission and script status.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. Fractions and owner storage are untouched.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 04:F304

Move horizontally on a floor or ceiling, then interpret the new contacts.

```asm
; Source    M   X   Instruction       Interpretation
04:F304   8   8   LDA $0E
04:F306   8   8   BEQ $04:F31B      ; Losing the previous submission requests retirement.
04:F308   8   8   JSL $02D7F3       ; Integrate X alone. Stored vertical velocity still affects equal-Y terrain selection.
04:F30C   8   8   JSL $04C0F7       ; Recheck terrain with the saved velocity words.
04:F310   8   8   LDA $2B
04:F312   8   8   BIT #$03          ; Prioritize a wall before testing whether the old support remains.
04:F314   8   8   BNE $04:F357
04:F316   8   8   BIT $34           ; Intersect the new contact bits with the old surface mask.
04:F318   8   8   BEQ $04:F322
04:F31A   8   8   RTS
```

### 04:F31B

Set mode and selector to 4, returning to the active tail.

```asm
; Source    M   X   Instruction       Interpretation
04:F31B   8   8   LDA #$04          ; Set mode and selector to 4, returning to the active tail.
04:F31D   8   8   STA $01
04:F31F   8   8   STA $02
04:F321   8   8   RTS
```

### 04:F322

Lost support requires different handling for the floor and ceiling.

```asm
; Source    M   X   Instruction       Interpretation
04:F322   8   8   LDA $34           ; Lost support requires different handling for the floor and ceiling.
04:F324   8   8   BIT #$04
04:F326   8   8   BEQ $04:F331      ; A former ceiling uses two extra material reads.
04:F328   8   8   REP #$20          ; Floor loss enters a downward turn.
04:F32A  16   8   LDA #$FE00        ; Native Y speed is positive up, so $FE00 is downward by two pixels.
04:F32D  16   8   STA $1C
04:F32F  16   8   BRA $04:F342
```

### 04:F331

The branch at $F326 bypasses REP and enters with byte A. Check the two extra upper samples.

```asm
; Source    M   X   Instruction       Interpretation
04:F331   8   8   JSR $F577         ; Sample at (+8,-14).
04:F334   8   8   BCS $04:F356
04:F336   8   8   JSR $F588         ; Sample at (-10,-14) only when the first material was below $33.
04:F339   8   8   BCS $04:F356
04:F33B   8   8   REP #$20
04:F33D  16   8   LDA #$0200        ; With neither sample solid, move up by two.
04:F340  16   8   STA $1C
04:F342  16   8   LDA $1A           ; Use the prior tangent X sign to choose an outside wall.
04:F344  16   8   BMI $04:F34E
04:F346  16   8   SEP #$20
04:F348   8   8   LDA #$02          ; A nonnegative X selects wall mask 2, the left-wall state.
04:F34A   8   8   TSB $34
04:F34C   8   8   BRA $04:F37D
```

### 04:F34E

Choose the right-wall state when the horizontal tangent pointed left.

```asm
; Source    M   X   Instruction       Interpretation
04:F34E  16   8   SEP #$20          ; A negative X selects mask 1, the right-wall state.
04:F350   8   8   LDA #$01
04:F352   8   8   TSB $34
04:F354   8   8   BRA $04:F37D
```

### 04:F356

A solid material keeps the current attachment.

```asm
; Source    M   X   Instruction       Interpretation
04:F356   8   8   RTS               ; A solid material keeps the current attachment.
```

### 04:F357

A wall hit while horizontal selects the inside turn.

```asm
; Source    M   X   Instruction       Interpretation
04:F357   8   8   REP #$20          ; A wall hit while horizontal selects the inside turn.
04:F359  16   8   LDA $34
04:F35B  16   8   BIT #$0004        ; Test the original floor bit.
04:F35E  16   8   BNE $04:F365
04:F360  16   8   LDA #$FE00        ; From a ceiling select downward velocity.
04:F363  16   8   BRA $04:F368
```

### 04:F365

From the floor select upward velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:F365  16   8   LDA #$0200        ; From the floor select upward velocity.
04:F368  16   8   STA $1C           ; Store the wall tangent. Do not clear the unused X word here.
04:F36A  16   8   LDA $2B
04:F36C  16   8   BIT #$0001        ; Use the actual wall contact to choose the new side.
04:F36F  16   8   SEP #$20
04:F371   8   8   BNE $04:F379
04:F373   8   8   LDA #$02          ; Set mask 2 when contact bit 0 is absent.
04:F375   8   8   TSB $34
04:F377   8   8   BRA $04:F37D
```

### 04:F379

Otherwise set mask 1.

```asm
; Source    M   X   Instruction       Interpretation
04:F379   8   8   LDA #$01          ; Otherwise set mask 1.
04:F37B   8   8   TSB $34
04:F37D   8   8   SEP #$20
04:F37F   8   8   LDA #$0C
04:F381   8   8   TRB $34           ; Clear both horizontal surface bits.
04:F383   8   8   LDA #$04
04:F385   8   8   STA $02           ; Select wall movement.
04:F387   8   8   RTS
```

### 04:F388

Move vertically on a wall and decide whether to resume free flight.

```asm
; Source    M   X   Instruction       Interpretation
04:F388   8   8   LDA $0E
04:F38A   8   8   BNE $04:F393      ; A submitted record can move.
04:F38C   8   8   LDA #$04
04:F38E   8   8   STA $01           ; Otherwise request mode 4 and return to the common tail.
04:F390   8   8   STA $02
04:F392   8   8   RTS
```

### 04:F393

Integrate Y alone.

```asm
; Source    M   X   Instruction       Interpretation
04:F393   8   8   JSL $02D812       ; Integrate Y alone.
04:F397   8   8   JSL $04C0F7       ; Resolve terrain at the current position.
04:F39B   8   8   LDA $2B
04:F39D   8   8   BIT #$0C
04:F39F   8   8   BNE $04:F3E3      ; Floor or ceiling contact takes priority here.
04:F3A1   8   8   BIT $34
04:F3A3   8   8   BEQ $04:F3A6      ; If the old wall no longer intersects, check raw material samples.
04:F3A5   8   8   RTS
```

### 04:F3A6

Move vertically on a wall and decide whether to resume free flight.

```asm
; Source    M   X   Instruction       Interpretation
04:F3A6   8   8   SEP #$20
04:F3A8   8   8   LDA $34
04:F3AA   8   8   BIT #$02
04:F3AC   8   8   BNE $04:F3B5      ; Select the negative X side for mask 2.
04:F3AE   8   8   JSR $F545         ; First right-wall sample at (+14,+8).
04:F3B1   8   8   BCS $04:F3BF
04:F3B3   8   8   BRA $04:F3BA      ; Continue with the same X and opposite Y.
```

### 04:F3B5

First left-wall sample at (-14,+8).

```asm
; Source    M   X   Instruction       Interpretation
04:F3B5   8   8   JSR $F556         ; First left-wall sample at (-14,+8).
04:F3B8   8   8   BCS $04:F3BF
04:F3BA   8   8   JSR $F567         ; Both sides share the second sample at Y -8.
04:F3BD   8   8   BCC $04:F3C0
04:F3BF   8   8   RTS               ; Either solid sample preserves the wall state.
```

### 04:F3C0

An outside wall exit negates the stored vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:F3C0   8   8   REP #$20          ; An outside wall exit negates the stored vertical velocity.
04:F3C2  16   8   LDA $1C
04:F3C4  16   8   EOR #$FFFF
04:F3C7  16   8   INC A
04:F3C8  16   8   STA $1C           ; Preserve any reduced magnitude when reversing vertical speed.
04:F3CA  16   8   SEP #$20
04:F3CC   8   8   LDA $34
04:F3CE   8   8   BIT #$02
04:F3D0   8   8   REP #$20
04:F3D2  16   8   BNE $04:F3D9      ; Use the wall side to choose the new free-flight X sign.
04:F3D4  16   8   LDA #$0200
04:F3D7  16   8   BRA $04:F3DC
```

### 04:F3D9

Mask 2 launches toward negative X.

```asm
; Source    M   X   Instruction       Interpretation
04:F3D9  16   8   LDA #$FE00        ; Mask 2 launches toward negative X.
04:F3DC  16   8   STA $1A           ; Set the new horizontal component to two pixels per visit.
04:F3DE  16   8   SEP #$20
04:F3E0   8   8   STZ $02           ; Resume free flight. The split latch stays set.
04:F3E2   8   8   RTS
```

### 04:F3E3

Horizontal contact changes a wall follower to a horizontal follower.

```asm
; Source    M   X   Instruction       Interpretation
04:F3E3   8   8   REP #$20          ; Horizontal contact changes a wall follower to a horizontal follower.
04:F3E5  16   8   LDA $34
04:F3E7  16   8   BIT #$0002
04:F3EA  16   8   BNE $04:F3F1      ; Choose the away-from-wall X sign.
04:F3EC  16   8   LDA #$FE00
04:F3EF  16   8   BRA $04:F3F4
```

### 04:F3F1

Left wall gives positive X.

```asm
; Source    M   X   Instruction       Interpretation
04:F3F1  16   8   LDA #$0200        ; Left wall gives positive X.
04:F3F4  16   8   STA $1A           ; Write a new X tangent without clearing Y.
04:F3F6  16   8   LDA $1C
04:F3F8  16   8   SEP #$20
04:F3FA   8   8   BPL $04:F402      ; The Y sign decides whether the new mask is ceiling or floor.
04:F3FC   8   8   LDA #$04
04:F3FE   8   8   TSB $34           ; Negative Y marks the floor.
04:F400   8   8   BRA $04:F406
```

### 04:F402

Nonnegative Y marks the ceiling.

```asm
; Source    M   X   Instruction       Interpretation
04:F402   8   8   LDA #$08          ; Nonnegative Y marks the ceiling.
04:F404   8   8   TSB $34
04:F406   8   8   LDA #$03
04:F408   8   8   TRB $34           ; Clear side bits only.
04:F40A   8   8   LDA #$02
04:F40C   8   8   STA $02           ; Select the horizontal follower.
04:F40E   8   8   RTS
```

### 04:F40F

Check a raw owner address only while the spark is suspended.

```asm
; Source    M   X   Instruction       Interpretation
04:F40F   8   8   REP #$10
04:F411   8  16   LDX $3E           ; Read the body link with word X.
04:F413   8  16   LDA $0000,X
04:F416   8  16   BEQ $04:F441      ; Reject zero activity.
04:F418   8  16   LDA $0001,X
04:F41B   8  16   CMP #$04          ; Also reject a body waiting in mode 4. No owner ID comparison follows.
04:F41D   8  16   BEQ $04:F441
04:F41F   8  16   SEP #$10
04:F421   8   8   DEC $37           ; Spend one suspension visit only for a valid owner.
04:F423   8   8   BNE $04:F440
04:F425   8   8   LDA #$78
04:F427   8   8   STA $37           ; Start with 120 on the launch visit.
04:F429   8   8   STZ $02           ; Select free flight, so the common tail spends the first travel count immediately.
04:F42B   8   8   JSL $04D308       ; Compute the launch angle once.
04:F42F   8   8   ASL A
04:F430   8   8   ASL A
04:F431   8   8   TAX               ; The angle multiplied by four indexes pairs of signed words.
04:F432   8   8   REP #$20
04:F434  16   8   LDA $E18E,X       ; Bank $06 supplies horizontal speed.
04:F437  16   8   STA $1A
04:F439  16   8   LDA $E190,X       ; The adjacent word is vertical speed, positive upward.
04:F43C  16   8   STA $1C
04:F43E  16   8   SEP #$20
04:F440   8   8   RTS
```

### 04:F441

Invalid ownership restores byte indices.

```asm
; Source    M   X   Instruction       Interpretation
04:F441   8  16   SEP #$10          ; Invalid ownership restores byte indices.
04:F443   8   8   LDA #$30
04:F445   8   8   STA $37           ; Set 48 before the common tail.
04:F447   8   8   LDA #$04
04:F449   8   8   STA $01           ; Request mode 4 now.
04:F44B   8   8   STA $02           ; Selector 4 allows the common tail to decrement to 47. It returns to $F2B9 rather than leaving the controller.
04:F44D   8   8   RTS
```

### 04:F44E

Duplicate the post-impact state once and submit the copy before returning.

```asm
; Source    M   X   Instruction       Interpretation
04:F44E   8   8   REP #$10
04:F450   8  16   JSL $02D8DE       ; Search from the first projectile slot again.
04:F454   8  16   BNE $04:F4B8      ; A full pool skips all writes and returns to the attempt increment.
04:F456   8  16   INC $0000,X
04:F459   8  16   LDA #$0A
04:F45B   8  16   STA $000A,X       ; Use the same ID $0A.
04:F45E   8  16   LDA $18
04:F460   8  16   STA $0018,X
04:F463   8  16   LDA $16
04:F465   8  16   STA $0016,X
04:F468   8  16   LDA $11
04:F46A   8  16   STA $0011,X
04:F46D   8  16   STZ $000B,X       ; Parameter zero reaches the shared initializer.
04:F470   8  16   LDA $37
04:F472   8  16   STA $0037,X       ; The original has not spent this visit yet.
04:F475   8  16   LDA $02
04:F477   8  16   STA $0002,X       ; Inherit the selected surface movement.
04:F47A   8  16   LDA #$01
04:F47C   8  16   STA $0038,X       ; Mark the copy as already split.
04:F47F   8  16   LDA $34
04:F481   8  16   STA $0034,X       ; Inherit the attachment mask.
04:F484   8  16   REP #$20
04:F486  16  16   LDA $05
04:F488  16  16   STA $0022,X       ; Snapshot integer X for the new record.
04:F48B  16  16   STA $0005,X
04:F48E  16  16   LDA $08
04:F490  16  16   STA $0024,X
04:F493  16  16   STA $0008,X       ; Copy integer Y only. There is no store to the fractional bytes or +$3E.
04:F496  16  16   LDA $1C
04:F498  16  16   EOR #$FFFF
04:F49B  16  16   INC A
04:F49C  16  16   STA $001C,X       ; Negate the native vertical component.
04:F49F  16  16   LDA $1A
04:F4A1  16  16   EOR #$FFFF
04:F4A4  16  16   INC A
04:F4A5  16  16   STA $001A,X       ; Negate horizontal speed too.
04:F4A8  16  16   PHD
04:F4A9  16  16   TXA
04:F4AA  16  16   TCD               ; Redirect D temporarily to the child.
04:F4AB  16  16   SEP #$30
04:F4AD   8   8   LDA #$07
04:F4AF   8   8   JSL $04B967       ; Set its script without waiting for the child's dispatcher.
04:F4B3   8   8   JSL $02D636       ; Submit now, regardless of the relative slot order.
04:F4B7   8   8   PLD               ; Restore the source direct page.
04:F4B8   8   8   SEP #$10          ; Allocation failure arrives with word X and success with byte X.
04:F4BA   8   8   RTS
```

### 04:F4BB

Resolve the first impact with a one-pixel normal displacement and a second probe.

```asm
; Source    M   X   Instruction       Interpretation
04:F4BB   8   8   SEP #$20
04:F4BD   8   8   STZ $34           ; Start a fresh surface mask.
04:F4BF   8   8   LDA $2B
04:F4C1   8   8   BIT #$03
04:F4C3   8   8   BEQ $04:F504      ; With no side bits use the horizontal surface branch.
04:F4C5   8   8   BIT #$02
04:F4C7   8   8   BEQ $04:F4D9      ; Side bit 1 selects the negative X case.
04:F4C9   8   8   REP #$20
04:F4CB  16   8   LDA $05
04:F4CD  16   8   STA $22           ; Save the corrected integer X before nudging it.
04:F4CF  16   8   DEC $05           ; Decrement X by one with its fraction intact.
04:F4D1  16   8   SEP #$20
04:F4D3   8   8   LDA #$02
04:F4D5   8   8   TSB $34           ; Preserve mask 2.
04:F4D7   8   8   BRA $04:F4E7
```

### 04:F4D9

The other wall uses positive X.

```asm
; Source    M   X   Instruction       Interpretation
04:F4D9   8   8   REP #$20          ; The other wall uses positive X.
04:F4DB  16   8   LDA $05
04:F4DD  16   8   STA $22
04:F4DF  16   8   INC $05           ; Increment integer X.
04:F4E1  16   8   SEP #$20
04:F4E3   8   8   LDA #$01
04:F4E5   8   8   TSB $34           ; Preserve mask 1.
04:F4E7   8   8   JSL $04C0F7       ; Re-run terrain with the new snapshot and displaced X.
04:F4EB   8   8   REP #$20
04:F4ED  16   8   LDA $1C
04:F4EF  16   8   BMI $04:F4F6      ; Use the incoming vertical sign for the tangent direction.
04:F4F1  16   8   LDA #$0200
04:F4F4  16   8   BRA $04:F4F9
```

### 04:F4F6

Negative vertical speed stays downward.

```asm
; Source    M   X   Instruction       Interpretation
04:F4F6  16   8   LDA #$FE00        ; Negative vertical speed stays downward.
04:F4F9  16   8   STA $1C
04:F4FB  16   8   STZ $1A           ; Zero horizontal speed only on this initial attachment.
04:F4FD  16   8   SEP #$20
04:F4FF   8   8   LDA #$04
04:F501   8   8   STA $02           ; Start vertical following.
04:F503   8   8   RTS
```

### 04:F504

Check the floor bit first when there was no wall.

```asm
; Source    M   X   Instruction       Interpretation
04:F504   8   8   LDA $2B           ; Check the floor bit first when there was no wall.
04:F506   8   8   BIT #$04
04:F508   8   8   BEQ $04:F51A
04:F50A   8   8   REP #$20
04:F50C  16   8   LDA $08
04:F50E  16   8   STA $24
04:F510  16   8   INC $08           ; Nudge the integer Y downward by one after preserving it at +$24.
04:F512  16   8   SEP #$20
04:F514   8   8   LDA #$04
04:F516   8   8   TSB $34           ; Retain floor mask 4.
04:F518   8   8   BRA $04:F528
```

### 04:F51A

Non-floor impact uses the ceiling path.

```asm
; Source    M   X   Instruction       Interpretation
04:F51A   8   8   REP #$20          ; Non-floor impact uses the ceiling path.
04:F51C  16   8   LDA $08
04:F51E  16   8   STA $24
04:F520  16   8   DEC $08           ; Nudge upward by one.
04:F522  16   8   SEP #$20
04:F524   8   8   LDA #$08
04:F526   8   8   TSB $34           ; Retain ceiling mask 8.
04:F528   8   8   JSL $04C0F7       ; Re-probe the displaced integer Y before copying.
04:F52C   8   8   REP #$20
04:F52E  16   8   LDA $1A
04:F530  16   8   BMI $04:F537      ; Keep the incoming X sign. Zero takes the positive branch.
04:F532  16   8   LDA #$0200
04:F535  16   8   BRA $04:F53A
```

### 04:F537

Set negative horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:F537  16   8   LDA #$FE00        ; Set negative horizontal velocity.
04:F53A  16   8   STA $1A
04:F53C  16   8   STZ $1C           ; Zero vertical speed at the initial horizontal attachment.
04:F53E  16   8   SEP #$20
04:F540   8   8   LDA #$02
04:F542   8   8   STA $02           ; Start horizontal following.
04:F544   8   8   RTS
```

### 04:F545

Second-chance support checks compare the returned material against $33.

```asm
; Source    M   X   Instruction       Interpretation
04:F545   8   8   SEP #$20
04:F547   8   8   LDA #$0E
04:F549   8   8   STA $29
04:F54B   8   8   LDA #$08
04:F54D   8   8   STA $2A           ; Set the pair (+14,+8).
04:F54F   8   8   JSL $04BE4F
04:F553   8   8   CMP #$33          ; Compare using carry. Greater or equal retains support.
04:F555   8   8   RTS
```

### 04:F556

Use the paired negative X entry.

```asm
; Source    M   X   Instruction       Interpretation
04:F556   8   8   SEP #$20          ; Use the paired negative X entry.
04:F558   8   8   LDA #$F2
04:F55A   8   8   STA $29
04:F55C   8   8   LDA #$08
04:F55E   8   8   STA $2A           ; Set offsets (-14,+8).
04:F560   8   8   JSL $04BE4F
04:F564   8   8   CMP #$33
04:F566   8   8   RTS
```

### 04:F567

Reuse the prior X offset.

```asm
; Source    M   X   Instruction       Interpretation
04:F567   8   8   SEP #$20          ; Reuse the prior X offset.
04:F569   8   8   LDA $2A
04:F56B   8   8   EOR #$FF
04:F56D   8   8   INC A             ; Complement then increment for -8.
04:F56E   8   8   STA $2A
04:F570   8   8   JSL $04BE4F
04:F574   8   8   CMP #$33          ; Return the comparison carry.
04:F576   8   8   RTS
```

### 04:F577

Start the upper pair.

```asm
; Source    M   X   Instruction       Interpretation
04:F577   8   8   SEP #$20          ; Start the upper pair.
04:F579   8   8   LDA #$F2
04:F57B   8   8   STA $2A
04:F57D   8   8   LDA #$08
04:F57F   8   8   STA $29           ; Set offsets (+8,-14).
04:F581   8   8   JSL $04BE4F
04:F585   8   8   CMP #$33          ; Test the first upper sample.
04:F587   8   8   RTS
```

### 04:F588

Reuse the upper Y offset.

```asm
; Source    M   X   Instruction       Interpretation
04:F588   8   8   SEP #$20          ; Reuse the upper Y offset.
04:F58A   8   8   LDA $29
04:F58C   8   8   EOR #$FF
04:F58E   8   8   DEC A             ; Complement then decrement, yielding -10 from +8.
04:F58F   8   8   STA $29
04:F591   8   8   JSL $04BE4F
04:F595   8   8   CMP #$33          ; Return the second upper comparison.
04:F597   8   8   RTS
```

### 04:F5AE

Debit travel, choose the submission cadence and rewrite both stored speeds.

```asm
; Source    M   X   Instruction       Interpretation
04:F5AE   8   8   SEP #$20
04:F5B0   8   8   LDA $02
04:F5B2   8   8   CMP #$06
04:F5B4   8   8   BEQ $04:F5EB      ; Suspended state 6 bypasses lifetime decay and submits directly.
04:F5B6   8   8   DEC $37           ; Decrement before every other cadence decision.
04:F5B8   8   8   LDA $37
04:F5BA   8   8   CMP #$30
04:F5BC   8   8   BPL $04:F5EB      ; Counts 48 to 119 submit without a speed rewrite.
04:F5BE   8   8   CMP #$20
04:F5C0   8   8   BPL $04:F5D3      ; Counts 32 to 47 choose the first speed pair.
04:F5C2   8   8   CMP #$10
04:F5C4   8   8   BPL $04:F5E0      ; Counts 16 to 31 choose the second pair.
04:F5C6   8   8   PHA
04:F5C7   8   8   LDY #$08          ; Counts 0 to 15 choose byte displacement 8.
04:F5C9   8   8   JSR $F606
04:F5CC   8   8   PLA
04:F5CD   8   8   AND #$07          ; Submit multiples of eight, including zero.
04:F5CF   8   8   BNE $04:F5EF
04:F5D1   8   8   BRA $04:F5EB
```

### 04:F5D3

First speed pair for the 32 to 47 band.

```asm
; Source    M   X   Instruction       Interpretation
04:F5D3   8   8   PHA               ; First speed pair for the 32 to 47 band.
04:F5D4   8   8   LDY #$00
04:F5D6   8   8   JSR $F606
04:F5D9   8   8   PLA
04:F5DA   8   8   AND #$01          ; Submit even counts. A skipped odd count still updates velocities.
04:F5DC   8   8   BNE $04:F5EF
04:F5DE   8   8   BRA $04:F5EB
```

### 04:F5E0

Second speed pair for the 16 to 31 band.

```asm
; Source    M   X   Instruction       Interpretation
04:F5E0   8   8   PHA               ; Second speed pair for the 16 to 31 band.
04:F5E1   8   8   LDY #$04
04:F5E3   8   8   JSR $F606
04:F5E6   8   8   PLA
04:F5E7   8   8   AND #$03          ; Submit multiples of four.
04:F5E9   8   8   BNE $04:F5EF
04:F5EB   8   8   JSL $02D636       ; Refresh both submission bits using the current position.
04:F5EF   8   8   RTS               ; Skipped submissions leave the previous low bit in place.
```

### 04:F5F0

After nonzero lifetime check vertical position relative to the top.

```asm
; Source    M   X   Instruction       Interpretation
04:F5F0   8   8   REP #$20          ; After nonzero lifetime check vertical position relative to the top.
04:F5F2  16   8   LDA $08
04:F5F4  16   8   SEC
04:F5F5  16   8   SBC $1E60
04:F5F8  16   8   CMP #$0008        ; The normal-stage threshold is eight pixels below camera top.
04:F5FB  16   8   SEP #$20
04:F5FD   8   8   BPL $04:F605      ; BPL accepts equality and ordinary larger signed differences.
04:F5FF   8   8   LDA #$04
04:F601   8   8   STA $01           ; Request release when too high.
04:F603   8   8   STA $02
04:F605   8   8   RTS
```

### 04:F606

Read the new movement selector.

```asm
; Source    M   X   Instruction       Interpretation
04:F606   8   8   LDA $02           ; Read the new movement selector.
04:F608   8   8   BEQ $04:F62A      ; Free flight keeps both velocities unchanged.
04:F60A   8   8   REP #$20
04:F60C  16   8   LDA $1A
04:F60E  16   8   BMI $04:F615
04:F610  16   8   LDA $D225,Y       ; Nonnegative X, including zero, reads the positive entry.
04:F613  16   8   BRA $04:F618
```

### 04:F615

Negative X reads the following negative word.

```asm
; Source    M   X   Instruction       Interpretation
04:F615  16   8   LDA $D227,Y       ; Negative X reads the following negative word.
04:F618  16   8   STA $1A           ; Update X even when only Y is integrated.
04:F61A  16   8   LDA $1C
04:F61C  16   8   BMI $04:F623      ; The Y sign is tested independently.
04:F61E  16   8   LDA $D225,Y       ; Zero Y is rewritten as positive, not kept at rest.
04:F621  16   8   BRA $04:F626
```

### 04:F623

Use the paired negative value for downward Y.

```asm
; Source    M   X   Instruction       Interpretation
04:F623  16   8   LDA $D227,Y       ; Use the paired negative value for downward Y.
04:F626  16   8   STA $1C           ; Store Y even when only X is integrated. This changes the next equal-Y branch.
04:F628  16   8   SEP #$20
04:F62A   8   8   RTS
```

### 02:D7F3

The horizontal attachment integrator never changes Y or its speed.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; Clear carry for the fixed-point X addition.
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add signed X speed to the fraction and low integer byte.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Negative speed requires a sign extension.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00
02:D806   8   8   STA $06           ; Propagate carry into the high integer byte.
02:D808   8   8   PLP
```

### 02:D809

Restore the saved byte-width caller.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Restore the saved byte-width caller.
```

### 02:D80A

Negative case adds $FF with carry.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06           ; Negative case adds $FF with carry.
02:D80C   8   8   ADC #$FF
02:D80E   8   8   STA $06
02:D810   8   8   PLP               ; Restore the saved flags.
```

### 02:D811

Return to the horizontal follower.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Return to the horizontal follower.
```

### 02:D812

The wall attachment integrator subtracts native Y velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract the speed from the low word. Positive moves up.
02:D81A  16   8   STA $07
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; Propagate the sign into the high byte.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00
02:D826   8   8   STA $09           ; Store the updated high byte for positive motion.
02:D828   8   8   PLP
```

### 02:D829

Return to the caller with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Return to the caller with byte registers.
```

### 02:D82A

Negative speed moves down.

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09           ; Negative speed moves down.
02:D82C   8   8   SBC #$FF
02:D82E   8   8   STA $09
02:D830   8   8   PLP               ; Restore the caller flags.
```

### 02:D831

Return from negative Y integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Return from negative Y integration.
```

### 04:C0F7

Ordinary terrain entry discards stale hit bits and uses two sequential probes.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20           ; Test the actor descriptor word.
04:C0FD  16  16   BEQ $04:C114
04:C0FF  16  16   TDC
04:C100  16  16   TAX               ; Preserve the slot as X.
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Switch to the shared scratch direct page.
04:C105  16  16   STZ $14           ; A zero $14 gives the ordinary zero-speed fallback.
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00        ; Clear only the previous contact byte in the two-byte pair.
04:C10C  16  16   STA $2B,X
04:C10E  16  16   JSR $C1E5         ; Resolve the side first.
04:C111  16  16   JSR $C126         ; Then choose the vertical direction.
04:C114  16  16   PLD
04:C115  16  16   PLP               ; Restore saved widths before the return.
```

### 04:C116

Return from the ordinary spark terrain call.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; These spark callers save and restore byte registers.
```

### 04:C117

Use the stored vertical speed when the integer Y coordinate did not move.

```asm
; Source    M   X   Instruction       Interpretation
04:C117  16  16   LDA $14           ; The ordinary entry cleared this scratch word.
04:C119  16  16   BEQ $04:C17B      ; With zero velocity and ordinary mode, choose the lower probe.
04:C11B  16  16   SEP #$30
04:C11D   8   8   RTS
```

### 04:C11E

A direct branch from the 16-bit integer comparison tests stored Y velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:C11E  16  16   LDA $1C,X         ; Read the full signed native Y word even on a horizontal-only move.
04:C120  16  16   BEQ $04:C117      ; Only an actual zero velocity goes to the ordinary fallback.
04:C122  16  16   BPL $04:C12E      ; A positive word chooses the upper probe, including the first reduced speed +$0100.
04:C124  16  16   BRA $04:C17B      ; Negative moves toward the floor.
```

### 04:C126

Enter from the ordinary terrain call with A and both indices at word width.

```asm
; Source    M   X   Instruction       Interpretation
04:C126  16  16   LDA $08,X         ; Compare current and snapshotted integer Y.
04:C128  16  16   CMP $24,X
04:C12A  16  16   BEQ $04:C11E      ; Equality tests the speed. A positive coordinate difference chooses the floor directly.
04:C12C  16  16   BPL $04:C17B
```

### 04:C12E

Compute the upper sample offset from the terrain half of the descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:C12E  16  16   SEP #$20
04:C130   8  16   LDY $20,X         ; Read the bank-relative descriptor offset.
04:C132   8  16   LDA $0006,Y
04:C135   8  16   SEC
04:C136   8  16   SBC $0008,Y       ; Subtract half-height from the signed center. For the spark this gives 1 minus 6.
04:C139   8  16   STA $2A,X         ; Save -5 as the top sample offset.
```

### 04:C17B

Compute the lower probe and its independent search reach.

```asm
; Source    M   X   Instruction       Interpretation
04:C17B  16  16   SEP #$20
04:C17D   8  16   LDY #$0004        ; Start with a four-pixel reach.
04:C180   8  16   LDA $1F2E         ; A temporary player flag can extend this to six.
04:C183   8  16   BEQ $04:C188
04:C185   8  16   LDY #$0006
04:C188   8  16   LDA $2F,X         ; The spark clears its local override in initialization.
04:C18A   8  16   BEQ $04:C18F
04:C18C   8  16   LDY #$0000        ; A nonzero override would suppress the extra reach.
04:C18F   8  16   TYA
04:C190   8  16   ORA #$80
04:C192   8  16   STA $08           ; Set the center-sample flag alongside the selected reach.
04:C194   8  16   LDY $20,X
04:C196   8  16   LDA $0006,Y
04:C199   8  16   CLC
04:C19A   8  16   ADC $0008,Y       ; Add half-height to center Y, giving +7.
04:C19D   8  16   STA $2A,X         ; Store the descriptor edge before applying reach.
```

### 04:C1E5

Select a moving side only when the whole X position changed.

```asm
; Source    M   X   Instruction       Interpretation
04:C1E5  16  16   REP #$30
04:C1E7  16  16   LDA $05,X
04:C1E9  16  16   SEC
04:C1EA  16  16   SBC $22,X         ; Subtract the dispatcher snapshot.
04:C1EC  16  16   STA $00
04:C1EE  16  16   SEP #$20
04:C1F0   8  16   BEQ $04:C23E      ; Equality skips the side. REP at $C23E restores word widths before returning.
04:C1F2   8  16   LDY $20,X
04:C1F4   8  16   LDA $0005,Y       ; Descriptor offset 5 supplies the X center.
04:C1F7   8  16   BIT $11,X
04:C1F9   8  16   BVC $04:C1FE      ; Bit 6 of the flags mirrors it.
04:C1FB   8  16   EOR #$FF
04:C1FD   8  16   INC A
04:C1FE   8  16   BIT $00
04:C200   8  16   BPL $04:C208      ; Select the side from the low displacement byte sign.
04:C202   8  16   SEC
04:C203   8  16   SBC $0007,Y       ; Subtract the terrain half-width.
04:C206   8  16   BRA $04:C20C
```

### 04:C208

Add half-width for positive movement.

```asm
; Source    M   X   Instruction       Interpretation
04:C208   8  16   CLC               ; Add half-width for positive movement.
04:C209   8  16   ADC $0007,Y
04:C20C   8  16   STA $29,X         ; Save the signed X probe offset.
```

### 04:CB31

Check whether a pending exit can still reach player or vehicle overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; A nonzero HP byte, as initialized for both of these actors, reaches the submission check.
04:CB37   8  16   JMP $CBBF         ; Zero HP bypasses collision.
```

### 04:CB3A

Inspect the current submission byte before fresh spark submission.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E           ; Inspect the current submission byte before fresh spark submission.
04:CB3C   8  16   BEQ $04:CB6F
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A separate global condition can still suppress the test.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59
04:CB48   8  16   LDA $0A60         ; The two player fields route to a separate target when active.
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8        ; Select the player slot.
04:CB50   8  16   JSL $04CC5C       ; Attempt overlap without an intervening +$01 mode rejection.
04:CB54   8  16   BCC $04:CB6F
04:CB56   8  16   JMP $CD6A         ; Continue to the player response.
```

### 04:CB59

The second route requires an active vehicle slot.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8         ; The second route requires an active vehicle slot.
04:CB5C   8  16   BEQ $04:CB6F
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C       ; Test overlap on the alternate slot.
04:CB6A   8  16   BCC $04:CB6F
04:CB6C   8  16   JMP $CE8F         ; Continue to the alternate response.
```

### 04:CB6F

Return zero on the skipped paths.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Return zero on the skipped paths.
04:CB71   8   8   LDA #$00
04:CB73   8   8   RTL
```

### 04:CB74

Body weapon eligibility depends on HP, contact lock and submission.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F          ; Remove the high flag before the zero check.
04:CB7A   8  16   STA $27
04:CB7C   8  16   BEQ $04:CBBF      ; Bypass on zero remaining HP.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A nonzero contact lock also suppresses the scan.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; Finally require submission.
04:CB86   8  16   LDX #$10D8        ; Start at the first player weapon.
04:CB89   8  16   SEP #$20          ; The first record enters with byte A and subsequent records with word A. Set byte A on every iteration.
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip a locked weapon.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3
04:CBA0   8  16   BRA $04:CBAA      ; One eligible class jumps straight to overlap.
```

### 04:CBA2

Special IDs can stop the scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C          ; Special IDs can stop the scan.
04:CBA4   8  16   BEQ $04:CBBF
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF
04:CBAA   8  16   JSL $04CC5C       ; Attempt overlap before any new body mode check in this path.
04:CBAE   8  16   BCC $04:CBB3
04:CBB0   8  16   JMP $CEDC         ; Continue to the weapon response on success.
```

### 04:CBB3

Move on by $40.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Move on by $40.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; Stop before the enemy projectile pool.
04:CBBD  16  16   BCC $04:CB89
04:CBBF  16  16   SEP #$30          ; The exhausted scan arrives with word A. Earlier rejections arrive with byte A. Normalize both widths.
04:CBC1   8   8   LDA #$00
04:CBC3   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-MetaCapsule.md`
- `docs/enemies/native/review/X3-CarryArm.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `XSharp.Enemies.X3/Enemies/Functional/MetaCapsule.cs`
- `XSharp.Enemies.X3/Enemies/Functional/MetaCapsuleShot.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArm.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmArena.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp/Engine/Collision/X3ProjectileTerrain.cs`
- `XSharp.Tests/X3MetaCapsuleReviewTests.cs`

## Open questions

- Static comparison only. A useful test would follow an isolated spark on a long unbroken floor across remaining counts 48, 47 and 46 and record both speed words, the two integer Y samples and contact flags. Specific in-stage reachability and later collision corrections were not traced.
- Test withdrawal and owner loss with an already submitted overlapping actor. Eligibility for the contact routine does not establish damage, invulnerability or the exact host removal order. The body uses a raw slot address without a generation check. Reuse before the child reads it remains unmeasured.
- The stage streams establish placement. Camera admission, Carry Arm progression, successful pool reservations, rendering and real update timing were not observed. This review follows ordinary updates and the explicit auxiliary entries. Special global cleanup, unusual materials and weapon response $84 remain separate questions.
