# Annotated ROM routines

See [checkpoint tables and relative pointers](../native-checkpoints/README.md) and [type 2 event dispatch and placements](../native-events/README.md). The [stage event tables](../native-placements/README.md) include each original record. The [object dispatch tables](../native-dispatch/README.md) link selectors to code. Use each game's call index to find the callers of a routine and the unreviewed destinations.

Start at the [cartridge header and reset vectors](../native-cartridge/README.md) for each revision's bank-zero stubs, copied handlers and first scheduler boundary. The [layout and scene comparison](../native-layouts/README.md) follows both layers from their ROM directories to WRAM and the level packages. The [material audit](../native-materials/README.md) follows the foreground IDs to terrain samples and indexed floor calls. The [staging workers](../native-resource-streams/README.md) link the five-byte resource directories to compressed stream bounds and scheduler polls. The [sprite assembly directory](../native-sprite-assemblies/README.md) follows both pointer levels into the X1 OAM writer and the X2/X3 Cx4 command records. See [object load sets](../native-object-programs/README.md) for transfer commands and palette programs selected by stage and set.

Use `python -B tools/parity/native_lookup.py X1 --file 0B0018 --evidence` to find the verified source spans covering a headerless hexadecimal file offset. The query uses the high LoROM mirror and preserves each listing’s own bank. `--evidence` rechecks matching hashes from tracked documentation and includes the byte index within each span. Use `python -B tools/parity/native_lookup.py X2 --bus 7E:2680` to follow a copied service to its cartridge source. Ordinary WRAM has no file offset.

Each review links the control flow to fields and pointers used by that code. The tables identify the instruction that reads or consumes each pointer and the bank assumed for a short address. The instruction listings retain the CPU address and the width of both register groups.

The local ROM verifies the instructions and pointer values. Field names and branch meanings are reviewed interpretations. See the open questions in each entry before using it as a behavioral reference.

For a `dataReads` row, specify the six-digit source `at`, element `count`, byte `stride` and `meaning`. A single `use` names a reviewed indexed read, a fixed absolute read or a checked MVN. For a fixed absolute operand, provide the observed two-digit `dbr` at that instruction, set `count` to one and use the decoded byte width as `stride`. Omit `firstIndex`. The loader checks this declaration against the exact bank in `at`. It does not infer DBR across calls or bank changes. Cite the independent evidence for that bank. For a record read in several pieces, list `uses` in field order. Their indexed operands must cover one complete stride without gaps or overlaps, using the same index register and index width. An optional `firstIndex` is a byte displacement for indexed reads. The operand remains `at` and the verified span begins at `at + firstIndex`. When all fields share one absolute operand indexed by Y, add `advanceThrough` with the address of the last INY. The checker walks the decoded body from the first LDA, checks accumulator widths and requires one increment per consumed byte, including the last field. This form requires a straight path with no call, jump or index wrap. For a bank-local pointer directory, list the distinct `uses` in order of first read. Provide `throughPointers` with six-digit `entry`, `table`, `load` and `store` addresses and an integer initial `dp`. The bounded CPU probe starts in M8/X8 with A equal to each selector and DBR from `at`. It requires an indexed 16-bit pointer load, immediate storage to a zero-page pointer and consecutive `(dp),Y` reads of one whole stride per selector. Each executed instruction and width must be in the note. The output lists repeated readers for their actual fields. The directory itself needs separate pointer evidence. Document the data bank and index bounds separately. The operand checks alone cannot prove all iterations run.

Run `python -B tools/parity/annotated_routines.py` from XSharp with the three `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` paths set. To refresh the documentation after editing `tools/parity/native_notes`, add `--write`. The [source ranges](ranges.json) include hashes of the reviewed blocks and pointer storage. The [coverage audit](../../reverse-engineering-coverage.md) counts each file offset once per revision.

## X1

[Call index](x1-calls.md). 86,085 distinct instruction addresses covering 194,685 bytes, 11,338 pointer locations and 11,451 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [A scan starts between two consecutive pellet checks](x1/x1-shared-82b1f2.md) | 70 | 5 | 4 |
| [Action $1C gates animation during boss-door travel](x1/x1-shared-818b44.md) | 5 | 3 | 1 |
| [Action $22 times the descending beam, terrain probe and landing](x1/x1-shared-8189f0.md) | 36 | 10 | 4 |
| [Action $2C replays the rider selector on a cleared step](x1/x1-shared-818e75.md) | 8 | 5 | 1 |
| [Action $30 latches the held player between grip requests](x1/x1-shared-818f41.md) | 7 | 5 | 2 |
| [Action $32 consumes post-actor cues on the following player pass](x1/x1-shared-81917c.md) | 37 | 4 | 6 |
| [Action $36 waits for a rebound before consuming the boss stagger timer](x1/x1-shared-81923f.md) | 73 | 11 | 6 |
| [Actor $23 creates a timed type 2 emitter](x1/x1-event-12.md) | 267 | 23 | 35 |
| [Actor $48 short return after a long call in either accumulator width](x1/x1-shared-80fb33.md) | 72 | 7 | 10 |
| [Actor $6A and the shared three-child limit of creator $68](x1/x1-actor-6a.md) | 270 | 28 | 42 |
| [Actor material probes and Crusher floor replacement](x1/x1-service-8490a0.md) | 314 | 19 | 22 |
| [Actor view flags, six pointer queues and output capacity](x1/x1-service-8280b4.md) | 396 | 26 | 27 |
| [Air control, jump exits and the fall-speed limit](x1/x1-airborne-movement.md) | 312 | 21 | 13 |
| [Airborne goo claims the player while the room seal is still active](x1/x1-shared-83a94f.md) | 102 | 10 | 25 |
| [Airport background crossings and two-page rise](x1/x1-event-03.md) | 292 | 25 | 27 |
| [Airport camera hold after Storm Eagle is cleared](x1/x1-event-13.md) | 204 | 24 | 13 |
| [Airport checkpoint two, strict crossing and 29 failed alignments](x1/x1-shared-87fdaf.md) | 46 | 7 | 6 |
| [Airport collapse controller and Gun Volt link](x1/x1-actor-41.md) | 363 | 21 | 32 |
| [Ally weapon $1C, charge geometry, impact and owner acknowledgment](x1/x1-shared-81a60e.md) | 112 | 17 | 34 |
| [Alternate vehicle and actor passes during selector changes](x1/x1-service-80d2c1.md) | 340 | 19 | 24 |
| [Amenhopper movement, first-update order and two child pools](x1/x1-actor-amenhopper.md) | 689 | 30 | 42 |
| [Ammo pickups, timed refill and spillover](x1/x1-pool-f336-01.md) | 345 | 17 | 20 |
| [Anglerge entrance, camera lock and attack selection](x1/x1-actor-21.md) | 1374 | 40 | 72 |
| [Anglerge expiry still spends all three draws when the object pool is full](x1/x1-shared-82b806.md) | 77 | 5 | 7 |
| [Anglerge linked small actor and delayed retirement](x1/x1-pool-f3cf-1e.md) | 260 | 17 | 23 |
| [Anglerge linked small actor and release motion](x1/x1-pool-f3cf-1c.md) | 257 | 12 | 23 |
| [Anglerge linked volley and hostile $0F trajectory controller](x1/x1-pool-f793-0f.md) | 941 | 38 | 135 |
| [Anglerge map restoration, three independent requests and two items](x1/x1-shared-82b393.md) | 119 | 5 | 11 |
| [Arm Parts award, forced input and delayed action $40 release](x1/x1-shared-84a038.md) | 103 | 18 | 20 |
| [Armor capsule particle bursts, growth and deferred cleanup](x1/x1-pool-f3cf-37.md) | 254 | 19 | 23 |
| [Armor recoil after the action, with temporary motion and shared dust](x1/x1-shared-83cbb2.md) | 166 | 18 | 15 |
| [Armor Soldier boarding, pursuit and pilot fire](x1/x1-actor-armor-soldier.md) | 901 | 24 | 39 |
| [Armored Armadillo animation requests and marker timing](x1/x1-service-83b9c8.md) | 352 | 16 | 18 |
| [Armored Armadillo dispatch, guard and reflected-hit routing](x1/x1-armored-armadillo.md) | 441 | 26 | 29 |
| [Armored Armadillo nonlethal body contact and player HP latch](x1/x1-shared-83b3c7.md) | 160 | 12 | 26 |
| [Armored Armadillo shock slide and five mirrored armor fragments](x1/x1-shared-83baca.md) | 201 | 12 | 29 |
| [Armored Armadillo, admission, map request and odd-tick HP fill](x1/x1-shared-83b2a4.md) | 99 | 22 | 27 |
| [Armored Armadillo, counter requests, radial fan and recovery](x1/x1-shared-83b7b0.md) | 78 | 18 | 10 |
| [Armored Armadillo, roll impact, decision order and rebound axes](x1/x1-shared-83b4cd.md) | 158 | 11 | 39 |
| [Armored Armadillo, volley admission, muzzle effect and failed shot cost](x1/x1-shared-83b6d2.md) | 64 | 20 | 12 |
| [Armored Armadillo, wait decisions, forced alternation and guard expiry](x1/x1-shared-83b628.md) | 64 | 9 | 9 |
| [Attract demonstration, input run lengths and restoration at end](x1/x1-shared-80e3df.md) | 224 | 17 | 17 |
| [Attract gameplay exit priority, post-restore random draw and short return](x1/x1-shared-809126.md) | 60 | 12 | 15 |
| [Axe Max entry and first pile across all three Chameleon columns](x1/x1-shared-81d09f.md) | 140 | 8 | 10 |
| [Axe Max readiness, linked release and the promoted second log](x1/x1-shared-81d19c.md) | 128 | 7 | 11 |
| [Axe Max retirement threshold and a second claim on the opening column](x1/x1-shared-81d2c8.md) | 102 | 7 | 7 |
| [Axe Max, linked logs and player contact](x1/x1-actor-0b.md) | 525 | 39 | 75 |
| [Background tile requests run in scheduler slot $20](x1/x1-service-80b42c.md) | 202 | 23 | 12 |
| [Ball de Voux placement, release limit and movement timing](x1/x1-actor-27.md) | 524 | 35 | 74 |
| [Batton Bone opening latch and shared effect countdown](x1/x1-actor-batton-bone.md) | 667 | 40 | 42 |
| [Batton M-501 return gates and extra-life selection](x1/x1-actor-batton-m501.md) | 570 | 32 | 27 |
| [Bee Blader burst rounds and turning missiles](x1/x1-pool-f793-0d.md) | 644 | 31 | 48 |
| [Bee Blader hover reversal across four attack paths](x1/x1-shared-82bbd1.md) | 731 | 24 | 53 |
| [Bee Blader rotor allocation, following and upward launch](x1/x1-pool-f3cf-1f.md) | 455 | 18 | 29 |
| [Bee Blader wreck fragments and alternating display](x1/x1-pool-f3cf-25.md) | 318 | 28 | 30 |
| [Bee Blader wreck scatter, downward crush and landing order](x1/x1-shared-82bca9.md) | 138 | 15 | 17 |
| [Bee Blader's two-pass foreground edits](x1/x1-event-1b.md) | 393 | 21 | 36 |
| [Boarding the stage 05 deck, clipping on the moving right edge](x1/x1-shared-80e115.md) | 75 | 12 | 5 |
| [Body contact, Ride Armor routing and capture damage](x1/x1-service-849b03.md) | 385 | 36 | 21 |
| [Bomb Been carrier decisions, salvo and bomb fuse](x1/x1-actor-19.md) | 414 | 35 | 27 |
| [Boomer Kuwanger dash effect $34, owner linkage and alternating offsets](x1/x1-pool-f3cf-34.md) | 407 | 30 | 34 |
| [Boomer Kuwanger defeat return, pose clock and rematch exit](x1/x1-shared-87907e.md) | 21 | 4 | 7 |
| [Boomer Kuwanger elevator contact and ascent](x1/x1-actor-3d.md) | 316 | 38 | 29 |
| [Boomer Kuwanger horn launch, steering and catch](x1/x1-pool-f793-1b.md) | 534 | 36 | 67 |
| [Boomer Kuwanger interrupted action and conditional pose restart](x1/x1-shared-879050.md) | 18 | 4 | 7 |
| [Boomer Kuwanger warp destinations, arrival and next action](x1/x1-boomer-kuwanger.md) | 276 | 23 | 28 |
| [Boomerang Cutter flight phases and vector commits](x1/x1-boomerang-cutter.md) | 259 | 15 | 23 |
| [Boomerang Cutter item priority, delayed transport and shared release byte](x1/x1-shared-828538.md) | 183 | 14 | 13 |
| [Boots wall break and shared fragment allocation](x1/x1-service-8198f2.md) | 166 | 22 | 15 |
| [Boss gauge reservation, dirty health and five display phases](x1/x1-shared-80da31.md) | 167 | 7 | 9 |
| [Boss gauge updates and the interrupt-driven command queue](x1/x1-service-8088cd.md) | 94 | 13 | 5 |
| [Boss victory flags and stage exit dispatch](x1/x1-boss-victory.md) | 356 | 29 | 27 |
| [Bosspider defeat submission, scattered effects and fixed-color transfer](x1/x1-shared-82dfc0.md) | 246 | 23 | 30 |
| [Bosspider launch order and Petitpider state dispatch](x1/x1-bosspider.md) | 562 | 34 | 31 |
| [Bosspider preparation, script clock and unsnapped return](x1/x1-shared-82de86.md) | 207 | 19 | 42 |
| [Bosspider route probes, bridge rows and turn decisions](x1/x1-service-82e0ef.md) | 347 | 25 | 22 |
| [Buster countdown, release requests and weapon slot admission](x1/x1-buster-charge.md) | 281 | 26 | 15 |
| [Camera boundary checks and paired column transfers](x1/x1-service-80b5e6.md) | 260 | 27 | 15 |
| [Camera lock placement aliases and edge requests](x1/x1-event-00.md) | 269 | 26 | 190 |
| [Camera lock rectangles and directional resource crossings](x1/x1-camera-lock.md) | 224 | 28 | 53 |
| [Camera-relative BG3 window with indirect HDMA](x1/x1-event-08.md) | 286 | 16 | 8 |
| [Cancel a scheduled worker by slot or seven-bit mask](x1/x1-shared-808147.md) | 90 | 5 | 10 |
| [Candidate input recorder, absolute output bank and 63-visit split](x1/x1-shared-80e2f4.md) | 105 | 12 | 2 |
| [Capsule emergence child, rising debris and the final material test](x1/x1-shared-87cf38.md) | 232 | 13 | 39 |
| [Capsule exit request and the one-visit crystal marker](x1/x1-shared-84a01d.md) | 89 | 9 | 15 |
| [Capsule hologram and portrait ownership](x1/x1-actor-5c.md) | 329 | 23 | 28 |
| [Capsule hologram, small-pool admission and dialogue opening](x1/x1-capsule.md) | 234 | 24 | 20 |
| [Capsule overlay $4E and the two award updates](x1/x1-actor-4e.md) | 439 | 31 | 39 |
| [Capsule window scanline tables and HDMA channel setup](x1/x1-service-83f67e.md) | 190 | 12 | 7 |
| [Cave weapon scanner and falling rocks](x1/x1-actor-18.md) | 473 | 26 | 44 |
| [Ceiling hit and miss, hazard damage on all three terrain axes](x1/x1-shared-849495.md) | 160 | 13 | 84 |
| [Charge particle allocation, dispatch and release](x1/x1-service-819e34.md) | 147 | 16 | 12 |
| [Charged Boomerang Cutter, setup and optional trail allocation](x1/x1-shared-83a232.md) | 63 | 27 | 15 |
| [Charged Chameleon Sting admission, protection and delayed release](x1/x1-pool-f6a5-11.md) | 422 | 32 | 28 |
| [Charged cutter history, sibling scan and retention](x1/x1-shared-83a2c6.md) | 71 | 20 | 10 |
| [Charged cutter trail, owner history and marker timing](x1/x1-shared-8782cc.md) | 40 | 16 | 9 |
| [Charged Electric Spark, opposite-direction split and saved weapon actions](x1/x1-pool-f6a5-15.md) | 553 | 38 | 43 |
| [Charged Fire Wave, propagating source, flame children and receiver column](x1/x1-pool-f6a5-13.md) | 671 | 35 | 42 |
| [Charged Homing Torpedo launch, target selection and steering](x1/x1-pool-f6a5-10.md) | 981 | 41 | 51 |
| [Charged Rolling Shield position after contact, blink and release](x1/x1-shared-839dc5.md) | 155 | 17 | 26 |
| [Charged Shotgun Ice sled, movement limits and rider contact](x1/x1-shotgun-ice.md) | 426 | 28 | 24 |
| [Charged Storm Tornado, player weapon $14 and its independently scheduled companion](x1/x1-pool-f6a5-14.md) | 957 | 35 | 50 |
| [Checkpoint directory, camera preload and player handoff](x1/x1-checkpoint-loader.md) | 340 | 43 | 31 |
| [Checkpoint handoff, READY lifetime and the separate victory transition](x1/x1-shared-809a07.md) | 156 | 14 | 33 |
| [Checkpoint loader, paired task gates and stage resource publication](x1/x1-shared-809e36.md) | 126 | 11 | 29 |
| [Checkpoint one to the second Anglerge camera lock](x1/x1-shared-82af0b.md) | 116 | 8 | 4 |
| [Checkpoint-gated emitter and small effect lifetime](x1/x1-event-09.md) | 238 | 19 | 20 |
| [Chill Penguin admission, first descent and floor timing](x1/x1-shared-81b536.md) | 38 | 10 | 8 |
| [Chill Penguin attack selection, recovery and hit overrides](x1/x1-chill-penguin.md) | 381 | 26 | 36 |
| [Chill Penguin blizzard controller, delayed request and player push](x1/x1-pool-f336-12.md) | 416 | 27 | 41 |
| [Chill Penguin breath, sculptures, freeze requests and fragments](x1/x1-pool-f793-1a.md) | 930 | 45 | 64 |
| [Chill Penguin defeat return, pose clock and rematch exit](x1/x1-shared-81bb4d.md) | 18 | 3 | 6 |
| [Chill Penguin five action rows, body contact map and four rectangles](x1/x1-shared-81b646.md) | 50 | 8 | 11 |
| [Chill Penguin freeze timer and four-way ice fragments](x1/x1-pool-f3cf-08.md) | 445 | 18 | 35 |
| [Chill Penguin ice volley, projectile $06 and fragment allocation](x1/x1-pool-f793-06.md) | 704 | 31 | 73 |
| [Chill Penguin jump aim, apex and post-motion speed limit](x1/x1-shared-81b942.md) | 78 | 11 | 21 |
| [Chill Penguin lever aim at center, request and release](x1/x1-shared-81b79d.md) | 109 | 13 | 20 |
| [Chill Penguin paired sculpture requests and projectile slot contention](x1/x1-shared-81bf52.md) | 420 | 37 | 64 |
| [Chill Penguin slide setup, collision switch and rebounds](x1/x1-shared-81b891.md) | 75 | 12 | 15 |
| [Coil contact and forced player ascent](x1/x1-actor-40.md) | 130 | 16 | 19 |
| [Compressor pressure, plate carry and impact support](x1/x1-actor-compressor.md) | 471 | 23 | 26 |
| [Conveyor floor correction and horizontal collision recheck](x1/x1-terrain-motion.md) | 216 | 28 | 18 |
| [Crag Man camera claims and the strict approach on both sides](x1/x1-shared-83d8fd.md) | 46 | 6 | 10 |
| [Crag Man first floor, quarter rebound and landing children](x1/x1-shared-83d936.md) | 120 | 6 | 9 |
| [Crag Man landing debris, rock handoff and fragment speeds](x1/x1-actor-crag-man.md) | 655 | 29 | 31 |
| [Crag Man release clock, selector control and aimed flight](x1/x1-shared-83da43.md) | 83 | 6 | 8 |
| [Creeper held-state checks and retirement](x1/x1-actor-creeper.md) | 409 | 20 | 23 |
| [Crusher chain links and staged release](x1/x1-pool-f3cf-11.md) | 332 | 22 | 28 |
| [Crusher drill displacement of the linked carrier](x1/x1-shared-8288b0.md) | 677 | 17 | 50 |
| [Crusher patrol direction, drill probes and head linkage](x1/x1-actor-0f.md) | 785 | 28 | 47 |
| [Crusher terrain impact and the small debris pool](x1/x1-pool-f3cf-12.md) | 240 | 22 | 15 |
| [D-Rex encounter, enemy $61 created by $62 and its linked projectile $2A](x1/x1-actor-61.md) | 1048 | 25 | 93 |
| [D-Rex projectile $2A, delayed second slot and leftward flight](x1/x1-pool-f793-2a.md) | 843 | 37 | 68 |
| [D-Rex, the stage 0B controller and its linked enemy](x1/x1-actor-62.md) | 2056 | 56 | 145 |
| [Dash Buster admission, reflection and delayed slot release](x1/x1-pool-f6a5-06.md) | 571 | 29 | 35 |
| [Dash dust admission, both player call sites and the $31 effect](x1/x1-service-819c0b.md) | 242 | 26 | 30 |
| [Dash exits, collision record timing and jump clearance](x1/x1-service-819e04.md) | 127 | 18 | 14 |
| [Dash recovery firing pose and special weapon energy admission](x1/x1-service-81942b.md) | 117 | 22 | 8 |
| [Death completion, bounded retry clear and cave marker reuse](x1/x1-shared-80db65.md) | 95 | 3 | 3 |
| [Death palette brightening, component saturation and publication order](x1/x1-shared-819c85.md) | 84 | 7 | 4 |
| [Death Rogumer Cannon firing order, contact and debris](x1/x1-actor-death-rogumer-cannon.md) | 678 | 28 | 28 |
| [Death setup, negative small-effect status and the subtype $11 lifetime](x1/x1-shared-819e0e.md) | 120 | 19 | 14 |
| [Dedicated 31-record pass and retirement on the first negative marker](x1/x1-shared-80a2cd.md) | 49 | 14 | 7 |
| [Delayed follower, five pose scripts and the post-submission X copy](x1/x1-shared-80a371.md) | 103 | 15 | 25 |
| [Dialogue portrait allocation and cue-driven variants](x1/x1-actor-3c.md) | 363 | 19 | 41 |
| [Dialogue scrolling, row clear requests and three scene-specific rates](x1/x1-shared-80e8b5.md) | 104 | 15 | 10 |
| [Dig Labour pickaxe timing, owner feedback and exhausted shot slots](x1/x1-actor-30.md) | 678 | 45 | 43 |
| [Dodge Blaster firing signal, wall motion and projectile order](x1/x1-actor-dodge-blaster.md) | 389 | 23 | 34 |
| [Dripping lava emitter and falling drop](x1/x1-actor-4c.md) | 241 | 35 | 38 |
| [Dripping Lava emitter and falling projectile](x1/x1-pool-f793-1f.md) | 549 | 37 | 38 |
| [Dynamic resource line crossings and rearming](x1/x1-event-15.md) | 215 | 16 | 38 |
| [Eagle boarding contact limits and the second vertical correction](x1/x1-shared-82d86c.md) | 76 | 5 | 10 |
| [Eight armor chips, descending subtypes and the retained bounce word](x1/x1-shared-83ccbd.md) | 91 | 15 | 13 |
| [Eight-direction burst during player action $3E](x1/x1-pool-f3cf-40.md) | 263 | 18 | 33 |
| [Event ownership, four slot pools and proximity retirement](x1/x1-proximity.md) | 417 | 24 | 20 |
| [Exactly coincident centers select the top of the airport support](x1/x1-shared-849ce5.md) | 65 | 4 | 1 |
| [Extra life from drop selection to collection](x1/x1-drop-motion.md) | 433 | 24 | 18 |
| [Extra-life publication before the post-allocation bus read](x1/x1-shared-84a413.md) | 26 | 8 | 6 |
| [Facing-dependent obstruction before walking and dashing](x1/x1-service-8499af.md) | 121 | 18 | 13 |
| [Factory actor $2A particle batches in the type 1 pool](x1/x1-pool-f3cf-28.md) | 423 | 31 | 35 |
| [Factory actor $2A, optional phase-six tick and horizontal projectile $13](x1/x1-shared-879e3f.md) | 144 | 18 | 34 |
| [Factory actor $2A, surface phases and integer player displacement](x1/x1-shared-879d6a.md) | 307 | 21 | 53 |
| [Factory spawner for regular actor $2A](x1/x1-event-1c.md) | 286 | 20 | 17 |
| [Family 1 effect $0B, player-state filters and asymmetric tracking](x1/x1-pool-f3cf-0b.md) | 258 | 22 | 18 |
| [Family 1 selector $41 in stage $09, player trigger and delayed actor creation](x1/x1-pool-f3cf-41.md) | 403 | 37 | 36 |
| [Fire Wave $0A, shot admission and the five-step travel window](x1/x1-pool-f6a5-0a.md) | 624 | 29 | 38 |
| [Fire Wave hold timer, synthetic Shot presses and an aliased decrement](x1/x1-shared-819fd7.md) | 106 | 10 | 9 |
| [Firing pose expiry and the two player script clocks](x1/x1-service-819536.md) | 159 | 16 | 20 |
| [First boss dispatch and physical landing from the airport retry](x1/x1-shared-87d884.md) | 89 | 8 | 13 |
| [First post-Sigma record, equipment transfer and the enclosing scene clock](x1/x1-shared-80a1ca.md) | 227 | 20 | 28 |
| [First-form Sigma firing sequence and parent-linked projectile](x1/x1-pool-f793-2d.md) | 681 | 32 | 52 |
| [First-form Sigma slash projectile $2C with four contact rectangles and alternating submission](x1/x1-pool-f793-2c.md) | 524 | 39 | 48 |
| [First-visit stage introduction, counter-driven holds and converging cameras](x1/x1-shared-809604.md) | 466 | 14 | 74 |
| [Fixed scene record and its position behind the small-record queue](x1/x1-shared-80a441.md) | 60 | 13 | 7 |
| [Flame Mammoth attack rerolls and the separate oil launch draw](x1/x1-service-879663.md) | 364 | 19 | 29 |
| [Flame Mammoth fire, slot admission and oil ignition](x1/x1-pool-f793-20.md) | 690 | 36 | 42 |
| [Flame Mammoth phase transitions, attack selection and burst resumption](x1/x1-flame-mammoth.md) | 782 | 37 | 50 |
| [Flame Mammoth trunk admission, attachment and release](x1/x1-actor-0e.md) | 398 | 29 | 49 |
| [Flame Pillar floor changes and warning slots](x1/x1-actor-flame-pillar.md) | 443 | 27 | 19 |
| [Flamer from the stage 05 crossing to the fourth link](x1/x1-actor-flamer.md) | 744 | 33 | 48 |
| [Flammingle head, flame feedback and crossed death offsets](x1/x1-actor-04.md) | 365 | 23 | 32 |
| [Floor sampling, slope resolution and center resampling](x1/x1-terrain-slopes.md) | 388 | 32 | 31 |
| [Force player action $3A and approach camera X plus 48](x1/x1-shared-84a041.md) | 124 | 17 | 24 |
| [Foreground and background preload build sixteen rows of paired transfer records](x1/x1-service-80b58d.md) | 244 | 23 | 9 |
| [Foreground camera follow, player clipping and four delayed scroll limits](x1/x1-camera-scroll.md) | 369 | 34 | 13 |
| [Foreground inspection mode, five numeric records and the following cursor update](x1/x1-shared-848705.md) | 314 | 15 | 18 |
| [Fortress actor $69, its falling $2E shots and the two-way split](x1/x1-pool-f793-2e.md) | 953 | 36 | 158 |
| [Fortress encounter request and right camera limit](x1/x1-event-0c.md) | 338 | 22 | 28 |
| [Fortress gate opening and checkpoint reentry](x1/x1-event-02.md) | 341 | 24 | 26 |
| [Forty-two live pellet contacts and three damage rows](x1/x1-shared-82afb1.md) | 64 | 4 | 7 |
| [Four Mode 7 port writes after the inline queue jump](x1/x1-shared-8083c8.md) | 8 | 2 | 1 |
| [From the first checkpoint to eight lower-cave rock attempts](x1/x1-shared-83efd6.md) | 86 | 5 | 10 |
| [From the ship placement to six live bomb slots](x1/x1-shared-82d9c3.md) | 107 | 5 | 6 |
| [Full-speed background tracking for the fortress blend](x1/x1-shared-80dfca.md) | 5 | 3 | 1 |
| [Ground Sine Faller pursuit, contact priority and settling](x1/x1-actor-ground-sine-faller.md) | 464 | 20 | 28 |
| [Gulpfer capture, escape and bubble ownership](x1/x1-actor-gulpfer.md) | 774 | 28 | 45 |
| [Gun Volt missiles, sparks and smoke requests](x1/x1-pool-f793-0e.md) | 605 | 37 | 85 |
| [Hadouken command, projectile and collision responses](x1/x1-pool-f6a5-04.md) | 885 | 40 | 58 |
| [Health fill, room expansion and first weapon pass](x1/x1-shared-87d95c.md) | 61 | 7 | 4 |
| [Heart capacity, death completion and spare lives](x1/x1-life-cycle.md) | 548 | 26 | 38 |
| [Heart-tank admission, motion and same-visit acquisition](x1/x1-shared-81e998.md) | 107 | 16 | 23 |
| [Helmet ceiling probes, foreground mutation and redraw queue](x1/x1-service-819e97.md) | 335 | 27 | 17 |
| [Helmet-dependent pose selectors and three armor records](x1/x1-service-819588.md) | 286 | 17 | 24 |
| [Highway slab warning, support masks and release order](x1/x1-pool-f336-09.md) | 598 | 26 | 49 |
| [Highway traffic admission, speed and exhaust order](x1/x1-pool-f3cf-21.md) | 218 | 19 | 21 |
| [Hoganmer shield loss and five-link spike ball](x1/x1-actor-01.md) | 995 | 43 | 85 |
| [Hoganmer spike ball and five chain links, with projectile aliases $00 and $01](x1/x1-pool-f793-00.md) | 1068 | 36 | 65 |
| [Hoganmer's breakable shield in the type 0 pool](x1/x1-pool-f336-03.md) | 334 | 18 | 49 |
| [Homing Torpedo $07 admission, lock and signed steering](x1/x1-pool-f6a5-07.md) | 916 | 28 | 47 |
| [Horizontal dash input, movement and recovery](x1/x1-dash-command.md) | 283 | 24 | 18 |
| [Hostile selector $12 links to its parent and gates updates by timer parity](x1/x1-pool-f793-12.md) | 394 | 28 | 42 |
| [Hotarion admission, light buffers and trail lifetime](x1/x1-actor-hotarion.md) | 717 | 39 | 29 |
| [Hover Platform travel limits, rider contact and Turn Cannon linkage](x1/x1-actor-16.md) | 190 | 28 | 26 |
| [Igloo spawner, resistance columns and deferred destruction](x1/x1-actor-57.md) | 465 | 21 | 42 |
| [Independent camera shake channels and pulse timing](x1/x1-service-84a333.md) | 131 | 18 | 13 |
| [Inline VRAM queue, selector flags and packet lengths](x1/x1-shared-8089e1.md) | 101 | 8 | 72 |
| [Intro ally, impact acknowledgment, two distinct holds and exhaustion](x1/x1-shared-88a708.md) | 115 | 19 | 27 |
| [Intro carrier activation, vehicle drops and passenger return](x1/x1-actor-1a.md) | 542 | 26 | 75 |
| [Intro carrier passenger clamp and armor timing](x1/x1-pool-f3cf-2d.md) | 829 | 31 | 72 |
| [Intro carrier request, checkpoint and enemy reservation](x1/x1-event-0e.md) | 153 | 15 | 15 |
| [Intro farewell, window signals and the last movement before handoff](x1/x1-shared-88a626.md) | 101 | 14 | 22 |
| [Intro highway lighting and the death fade](x1/x1-event-11.md) | 243 | 22 | 12 |
| [Intro passenger stun round aim, contact and attachment](x1/x1-shared-81b3f9.md) | 69 | 13 | 15 |
| [Intro passenger, post-integration limit and release after the landing](x1/x1-shared-83d68e.md) | 75 | 11 | 23 |
| [Intro rescue, first-hit latch and passenger handoff to the second shot](x1/x1-shared-83cfe1.md) | 101 | 30 | 21 |
| [Iworm emergence, terrain probes and life requests](x1/x1-actor-iworm.md) | 555 | 26 | 36 |
| [Jamminger pursuit, contact latch and escape](x1/x1-actor-36.md) | 306 | 25 | 27 |
| [Jump requests from pre-walk, full walk and a four-column contact](x1/x1-shared-8183c4.md) | 151 | 10 | 23 |
| [Ladder mount, exit, descent and continuous movement](x1/x1-shared-818d29.md) | 160 | 19 | 25 |
| [Ladder Yadder timing, mirrored offsets and contact queues](x1/x1-actor-ladder-yadder.md) | 409 | 28 | 38 |
| [Launch Octopus arm fragments, motion and alternating visibility](x1/x1-pool-f3cf-07.md) | 221 | 23 | 15 |
| [Launch Octopus attack selection and projectile allocation](x1/x1-launch-octopus.md) | 279 | 23 | 27 |
| [Launch Octopus damage return, interruption and resume](x1/x1-shared-81c54d.md) | 72 | 11 | 13 |
| [Launch Octopus defeat return, pose clock and rematch exit](x1/x1-shared-81c9c4.md) | 21 | 4 | 7 |
| [Launch Octopus escape, drain and captured player](x1/x1-shared-81c7cd.md) | 81 | 10 | 10 |
| [Launch Octopus homing missiles in the enemy pool](x1/x1-actor-08.md) | 479 | 40 | 35 |
| [Launch Octopus stage, dynamically created sinking platform $28](x1/x1-actor-28.md) | 667 | 32 | 54 |
| [Launch Octopus torpedoes, projectile ID $1E](x1/x1-pool-f793-1e.md) | 612 | 42 | 38 |
| [Launch Octopus vortex, hostile selector $1D](x1/x1-pool-f793-1d.md) | 370 | 34 | 31 |
| [Lift Cannon support, firing and linked slots](x1/x1-actor-lift-cannon.md) | 1006 | 44 | 84 |
| [Linked head, discarded random side and material-gated rise](x1/x1-shared-82bf32.md) | 65 | 12 | 13 |
| [Linked head, four eight-tick turning arcs and a signed half-step](x1/x1-shared-82c125.md) | 110 | 17 | 8 |
| [Linked head, horizontal entrance and bounded pursuit](x1/x1-shared-82bfec.md) | 155 | 20 | 15 |
| [Live cave fragment row and the first independent movement](x1/x1-shared-83befe.md) | 63 | 5 | 2 |
| [Long command requests, synchronous transfer control and the queued alternative](x1/x1-shared-8087a2.md) | 671 | 31 | 64 |
| [Long foreground index entry, material callers and a fifteen-cell row](x1/x1-shared-849156.md) | 195 | 15 | 24 |
| [M-501 wingbeat gate before pursuit and vertical return](x1/x1-shared-87a452.md) | 43 | 7 | 6 |
| [Mad Pecker population scan, attack and retained child](x1/x1-actor-mad-pecker.md) | 299 | 26 | 30 |
| [Main $3E counts and releases Tombots](x1/x1-actor-3e.md) | 494 | 24 | 34 |
| [Map inspection mode, entry, alternating display masks and label queue](x1/x1-shared-848373.md) | 150 | 29 | 17 |
| [Map inspection mode, fifteen sampled words, fourteen formatted cells](x1/x1-shared-84851b.md) | 144 | 13 | 10 |
| [Map inspection mode, signed viewport alignment and transition gates](x1/x1-shared-8484cd.md) | 58 | 13 | 9 |
| [Mechanical breakup, ten fragments and the optional two halves](x1/x1-shared-83cc52.md) | 109 | 19 | 14 |
| [Mega Tortoise side checks, launch markers and bomb lifecycle](x1/x1-actor-5b.md) | 372 | 24 | 35 |
| [Metal Wing flight, cart admission and falling impact](x1/x1-actor-metal-wing.md) | 703 | 33 | 49 |
| [Metall C-15 chase gate and aimed shot](x1/x1-actor-2e.md) | 427 | 21 | 30 |
| [Mine cart $34 side collision and eight independent dust searches](x1/x1-shared-889b70.md) | 81 | 15 | 11 |
| [Mine cart $3C contact, three unconditional map clears and camera-limited refresh](x1/x1-shared-889aad.md) | 118 | 11 | 15 |
| [Mine cart attack, owner tracking and full weapon pool behavior](x1/x1-pool-f6a5-1b.md) | 1046 | 26 | 47 |
| [Mine cart floor response, landing effect and rebound threshold](x1/x1-shared-889ae7.md) | 92 | 9 | 15 |
| [Mine cart wreck, previous marker and descending fragment packet](x1/x1-shared-889b12.md) | 135 | 13 | 22 |
| [Missile receiver hit ordering and strip destruction](x1/x1-actor-missile.md) | 304 | 37 | 22 |
| [Modal display, ascending digit slots and the editor cursor](x1/x1-shared-878000.md) | 234 | 26 | 25 |
| [Modal figure slots, cursor acquisition and the 39-visit idle animation](x1/x1-shared-87813b.md) | 187 | 16 | 38 |
| [Mole Borer drill, terrain cache and vertical shake](x1/x1-actor-mole-borer.md) | 651 | 47 | 58 |
| [Mole Borer, walking cue and the idle drill-only lethal transition](x1/x1-shared-83bfba.md) | 62 | 14 | 17 |
| [Moving scene record and the four random draws after each successful allocation](x1/x1-shared-80a258.md) | 88 | 16 | 18 |
| [Native NMI, IRQ acknowledgements and three frame counters](x1/x1-interrupts.md) | 313 | 26 | 13 |
| [Ninety-five lift visits on the approach to the hull](x1/x1-shared-81f5bd.md) | 97 | 7 | 6 |
| [NMI display gates, VRAM clears and three DMA queues](x1/x1-service-8082c8.md) | 158 | 24 | 5 |
| [Normal buster admission, reflection and deferred impact](x1/x1-pool-f6a5-00.md) | 774 | 57 | 31 |
| [Normal Chameleon Sting launch, three-way split and projectile retirement](x1/x1-pool-f6a5-08.md) | 757 | 37 | 42 |
| [Normal Rolling Shield startup before the first opposing-slot test](x1/x1-shared-839387.md) | 13 | 6 | 2 |
| [Object group staging and queued transfers](x1/x1-service-80b087.md) | 299 | 37 | 18 |
| [Opening scene, two text workers and progress-gated camera changes](x1/x1-shared-80a676.md) | 359 | 15 | 74 |
| [Optional weapon demonstration, text waits and scripted player input](x1/x1-shared-80abb0.md) | 559 | 28 | 69 |
| [Options binding masks, six inline rows and two hexadecimal counters](x1/x1-shared-80ecfb.md) | 278 | 9 | 28 |
| [Options repeat delay, opposing directions and paired row redraws](x1/x1-shared-80ee49.md) | 159 | 9 | 11 |
| [Ordinary Cutter bridge, suspended flight and the pending refill byte](x1/x1-shared-80f722.md) | 31 | 7 | 2 |
| [Ordinary Electric Spark and its two secondary shots](x1/x1-pool-f6a5-0c.md) | 390 | 26 | 32 |
| [Ordinary full-charge buster, admission and contact responses](x1/x1-pool-f6a5-03.md) | 672 | 25 | 75 |
| [Ordinary Storm Tornado growth, travel and two additional weapon relays](x1/x1-pool-f6a5-0b.md) | 697 | 60 | 51 |
| [Paired actor with parent-controlled contact and detached motion](x1/x1-pool-f336-0a.md) | 497 | 31 | 23 |
| [Paired moving platforms in the stage 12 Sigma sequence](x1/x1-actor-6b.md) | 546 | 15 | 43 |
| [Paired small objects linked to actor $28](x1/x1-pool-f3cf-26.md) | 207 | 15 | 18 |
| [Palette program loader, destination displacement and status restoration](x1/x1-service-828011.md) | 109 | 12 | 17 |
| [Passenger stun round and rescue actor allocation](x1/x1-actor-scrap-robo.md) | 542 | 36 | 52 |
| [Password screen cursor, competing input edges and shared transfer order](x1/x1-shared-80ef64.md) | 169 | 6 | 41 |
| [Pause armor overlay selection and record lifetime](x1/x1-shared-80c8db.md) | 412 | 29 | 33 |
| [Pause display snapshot, window overrides and four actor view bytes](x1/x1-shared-80c9ae.md) | 104 | 21 | 7 |
| [Pause HP packet, short end cell and reserve redraw order](x1/x1-shared-80cc56.md) | 192 | 13 | 9 |
| [Pause opening, cursor search and selection on close](x1/x1-pause-open.md) | 604 | 25 | 40 |
| [Pause resource load and return, direct VRAM access and the parallel stage preload](x1/x1-shared-80c590.md) | 374 | 15 | 70 |
| [Pause snapshot of the six presentation queues and the weapon-change pass](x1/x1-shared-809ec3.md) | 148 | 11 | 13 |
| [Permanent sub-tank motion and the uncommitted contact visit](x1/x1-shared-81e4cd.md) | 135 | 18 | 24 |
| [Placed and dropped health before recovery](x1/x1-shared-82e3ff.md) | 139 | 22 | 23 |
| [Planty debris $01, three launch vectors and a vertical-only tail](x1/x1-pool-f3cf-01.md) | 230 | 20 | 27 |
| [Planty state transitions, Iworm allocation and debris order](x1/x1-actor-planty.md) | 281 | 30 | 25 |
| [Player actions under grounded goo and the later floor correction](x1/x1-shared-8184c0.md) | 80 | 8 | 3 |
| [Player crossing actions and platform group allocation](x1/x1-event-04.md) | 411 | 31 | 39 |
| [Player death effect with two launch groups and progressively slower turns](x1/x1-pool-f3cf-0e.md) | 152 | 18 | 13 |
| [Player hold guard, retained action and release draw](x1/x1-shared-849f97.md) | 31 | 6 | 11 |
| [Player initialization, checkpoint reselection and initial request fields](x1/x1-shared-8181d4.md) | 83 | 18 | 7 |
| [Player lock via projectile $2F and family 1 overlay $3F](x1/x1-pool-f3cf-3f.md) | 474 | 28 | 41 |
| [Player phase dispatch, retained floor contact and landing priority](x1/x1-player-states.md) | 247 | 14 | 32 |
| [Player post-action sample, breath, image request and facing publication](x1/x1-shared-818167.md) | 79 | 11 | 10 |
| [Player shot $05, eight-step velocity cycle and reversal](x1/x1-pool-f6a5-05.md) | 656 | 33 | 35 |
| [Player shot command selection between weapon admission and slot activation](x1/x1-shared-819ffa.md) | 560 | 28 | 32 |
| [Player submersion, surface marker edges and bubble allocation](x1/x1-water-surface.md) | 369 | 23 | 31 |
| [Pool $F3CF ID $1B, parameter-selected travel and linked oscillation](x1/x1-pool-f3cf-1b.md) | 398 | 30 | 49 |
| [Pose requests and the eight-byte OBJ transfer queue](x1/x1-service-848fca.md) | 191 | 21 | 8 |
| [Power plant discharge source and delayed arc](x1/x1-event-1f.md) | 349 | 24 | 26 |
| [Power plant lighting across two corridors](x1/x1-event-21.md) | 551 | 27 | 25 |
| [Power-plant background bands and two-page transition](x1/x1-event-0d.md) | 389 | 37 | 26 |
| [Progression gates and foreground scene substitutions](x1/x1-stage-variant.md) | 212 | 11 | 13 |
| [Rangda Bangda eye commands and attack timing](x1/x1-actor-5e.md) | 608 | 27 | 66 |
| [Rangda Bangda eye shots, heading selection and contact admission](x1/x1-pool-f793-26.md) | 584 | 50 | 76 |
| [Rangda Bangda nose attachment and slot lifetime](x1/x1-pool-f3cf-3b.md) | 681 | 45 | 57 |
| [Rangda Bangda nose, room commands and linked follower](x1/x1-actor-5f.md) | 405 | 27 | 45 |
| [Rangda Bangda room dispatch, component synchronization and defeat](x1/x1-actor-5d.md) | 539 | 44 | 67 |
| [Rangda Bangda wall travel, player bounds and contact flags](x1/x1-rangda-bangda.md) | 329 | 28 | 16 |
| [Ray Bit laser allocation, formation and flight](x1/x1-pool-f793-22.md) | 664 | 35 | 64 |
| [Ray Bit patrol, jump selection and laser lifetime](x1/x1-actor-51.md) | 438 | 38 | 39 |
| [Ray Field parent, beam and contact routing](x1/x1-actor-ray-field.md) | 431 | 22 | 49 |
| [Ray Trap arming, failed shots and laser retirement](x1/x1-actor-ray-trap.md) | 369 | 26 | 26 |
| [READY reservation, hold and release at the end of the short-slot pool](x1/x1-pool-f3cf-0a.md) | 272 | 25 | 22 |
| [Recoil impulse, Body timing and cancellation of the small pulse](x1/x1-shared-818651.md) | 97 | 14 | 4 |
| [Reserve ownership, recovery drops and pause transfer](x1/x1-sub-tanks.md) | 359 | 21 | 37 |
| [Reset nine inventory words before enabling pause row nine](x1/x1-shared-809f01.md) | 67 | 6 | 3 |
| [Reset vector, register stream and first task](x1/x1-boot-scheduler.md) | 114 | 14 | 17 |
| [Respawn marker admission, side test and retirement](x1/x1-event-0b.md) | 98 | 16 | 6 |
| [Return through the lower cave with a live release flag](x1/x1-shared-83ef38.md) | 53 | 6 | 7 |
| [RGB component reader and writer vectors](x1/x1-shared-848d57.md) | 118 | 8 | 8 |
| [RGB label runs, numeric rows, cursor and backdrop preview](x1/x1-shared-848af0.md) | 304 | 10 | 9 |
| [RGB mode, navigation, window and palette selection](x1/x1-shared-84898a.md) | 234 | 13 | 15 |
| [Ride Armor activation range and post-contact clamps](x1/x1-shared-8387bb.md) | 131 | 15 | 15 |
| [Ride Armor air punch direction, walk and jump speeds](x1/x1-shared-83871d.md) | 283 | 11 | 58 |
| [Ride Armor and two Vile landings, marker consumption and input priority](x1/x1-shared-8382ff.md) | 70 | 10 | 23 |
| [Ride Armor boarding, rider synchronization and ejection](x1/x1-ride-armor.md) | 447 | 22 | 18 |
| [Ride Armor dash continuation and punch movement](x1/x1-shared-838969.md) | 149 | 13 | 33 |
| [Ride Armor double tap and button arbitration](x1/x1-shared-83875b.md) | 106 | 7 | 16 |
| [Ride Armor player fist allocation, contact windows and damage columns](x1/x1-pool-f6a5-19.md) | 637 | 17 | 28 |
| [Ride Armor rider visibility, recoil movement and terminal countdown](x1/x1-shared-838810.md) | 210 | 17 | 26 |
| [Road Attacker delivery clamp and its two parent links](x1/x1-actor-1b.md) | 452 | 20 | 50 |
| [Road Attacker fragments, allocation and alternating retirement](x1/x1-pool-f3cf-0f.md) | 332 | 27 | 34 |
| [Road Attacker shell, reciprocal slot links, suspension and rider contact](x1/x1-actor-12.md) | 487 | 31 | 35 |
| [Road Attacker shot, firing timer and contact order](x1/x1-pool-f793-0a.md) | 482 | 34 | 35 |
| [Road Attacker slot relocation, shell ownership and damage phases](x1/x1-actor-11.md) | 1425 | 75 | 104 |
| [Rolling Gabyoall patrol and transformation timing](x1/x1-actor-rolling-gabyoall.md) | 455 | 28 | 41 |
| [Rolling Shield terrain transitions and opposing projectile contacts](x1/x1-rolling-shield.md) | 259 | 14 | 33 |
| [Room observes retirement, then a deferred pre-owned Body capsule](x1/x1-shared-87fc19.md) | 83 | 5 | 5 |
| [RT-55J alternate claw, wall impact and owner death](x1/x1-shared-81aee5.md) | 73 | 14 | 16 |
| [RT-55J capture poses and the second claw allocation failure](x1/x1-shared-81ce8f.md) | 77 | 11 | 18 |
| [RT-55J claw and ten live links before and during defeat](x1/x1-shared-81f266.md) | 118 | 5 | 7 |
| [RT-55J claw chain spacing, links and release](x1/x1-pool-f3cf-0d.md) | 377 | 30 | 34 |
| [RT-55J claw return, captured handoff and body pull](x1/x1-shared-81af5f.md) | 165 | 13 | 20 |
| [RT-55J guard, body damage and defeat timing](x1/x1-shared-81cc0c.md) | 117 | 15 | 22 |
| [RT-55J initial fall, jump and claw choice](x1/x1-shared-81cd5c.md) | 138 | 15 | 30 |
| [RT-55J room and deferred Body capsule](x1/x1-event-1d.md) | 477 | 19 | 43 |
| [Rush Roader terrain response, turns and damage zones](x1/x1-actor-0d.md) | 513 | 29 | 86 |
| [Scaled integer distance and the different timers derived from it](x1/x1-shared-80ceb0.md) | 668 | 28 | 46 |
| [Scene $23 and its four-location progress sequence](x1/x1-pool-f3cf-3d.md) | 485 | 23 | 85 |
| [Scrap candidate resolves to a passenger and its attached flash](x1/x1-actor-scrap.md) | 252 | 36 | 33 |
| [Sea Attacker groups and the rising preparation effect](x1/x1-event-0f.md) | 401 | 28 | 26 |
| [Sea Attacker movement, hit response and queue selection](x1/x1-actor-sea-attacker.md) | 524 | 37 | 31 |
| [Second layout directory and the independent background map base](x1/x1-shared-80bad7.md) | 86 | 8 | 30 |
| [Segment contact before delayed motion, curved support and player displacement](x1/x1-shared-82c533.md) | 226 | 17 | 12 |
| [Segmented enemy hit precedence and the delayed terminal defeat](x1/x1-shared-82c7ce.md) | 65 | 12 | 2 |
| [Selective weapon and charge-effect reset at $84:A2A7](x1/x1-shared-84a2a7.md) | 608 | 23 | 41 |
| [Selector $39 motion, asymmetric retirement and the $38 emitter](x1/x1-pool-f3cf-39.md) | 476 | 26 | 41 |
| [Seven-byte transfer parser and the exact bank-end exception](x1/x1-shared-808aea.md) | 128 | 11 | 67 |
| [Seven-channel HDMA reset, pause backup and deferred reactivation](x1/x1-shared-808bcb.md) | 695 | 26 | 50 |
| [Shared boss defeat countdown, component changes and late smoke](x1/x1-shared-84a76d.md) | 362 | 21 | 32 |
| [Ship entry with and without the last pre-hull jump](x1/x1-shared-82ec48.md) | 115 | 6 | 15 |
| [Ship-launched Sky Claw, six rising steps or all 32](x1/x1-shared-87c5b0.md) | 54 | 5 | 8 |
| [Short object $42 waits for every active actor $66 to clear](x1/x1-pool-f3cf-42.md) | 546 | 31 | 50 |
| [Shotgun Ice primary, reflected fan and separate trail](x1/x1-pool-f6a5-0e.md) | 858 | 44 | 77 |
| [Shotgun Ice sled breakup and deferred debris velocities](x1/x1-shared-83a55b.md) | 126 | 14 | 24 |
| [Shotgun Ice sled, signed gun offsets and cap rearming](x1/x1-shared-83a3c4.md) | 41 | 13 | 7 |
| [Sigma encounter and handoffs in stage $0C](x1/x1-actor-65.md) | 1434 | 47 | 81 |
| [Sigma Fortress II distance thresholds and palette requests](x1/x1-event-22.md) | 94 | 15 | 12 |
| [Sigma phase $10 feeds a 64-shot descending fan through projectile ID $32](x1/x1-pool-f793-32.md) | 1061 | 29 | 67 |
| [Sigma stage 2 moving platforms and paired crossing gates](x1/x1-pool-f336-14.md) | 360 | 31 | 31 |
| [Sigma summons enemy $26 before his first battle](x1/x1-actor-26.md) | 1310 | 20 | 67 |
| [Sigma terminal ramp, player action $34 and camera exit](x1/x1-shared-84a014.md) | 80 | 19 | 22 |
| [Sigma-linked effect $3E follows the owner until a scripted release](x1/x1-pool-f3cf-3e.md) | 689 | 32 | 110 |
| [Sine Faller spawn countdown and camera lifetime](x1/x1-event-05.md) | 196 | 31 | 23 |
| [Single road slab, byte-indexed release and conditional BRK boundary](x1/x1-shared-82e998.md) | 41 | 5 | 4 |
| [Six button masks, remapping conflicts and weapon-switch edges](x1/x1-service-80e596.md) | 283 | 21 | 11 |
| [Six exit rows and the actual per-life release point](x1/x1-shared-87fcc8.md) | 74 | 5 | 6 |
| [Six replenished actors with timed vertical motion](x1/x1-actor-4b.md) | 467 | 26 | 42 |
| [Sixteen reserved OAM entries, player HP segments and the idle HUD phase](x1/x1-shared-80d902.md) | 164 | 10 | 8 |
| [Sky Claw blast scheduling and the previous visibility flag](x1/x1-actor-sky-claw.md) | 357 | 21 | 22 |
| [Sky Claw destruction, fragment priority and per-slot admission](x1/x1-shared-87c646.md) | 141 | 14 | 21 |
| [Sky Claw escape ends placement while the claim remains](x1/x1-shared-87c568.md) | 68 | 7 | 7 |
| [Sky Claw mouth overlap and the first capture write](x1/x1-shared-87c62e.md) | 80 | 8 | 9 |
| [Sky Claw patrol bounds and a dive from marker nine](x1/x1-shared-87c44a.md) | 88 | 7 | 16 |
| [Sky Claw places the player opposite the live shot direction](x1/x1-shared-87c6d0.md) | 119 | 9 | 12 |
| [Sky Claw player placement, facing and final release](x1/x1-shared-87c6b1.md) | 330 | 26 | 39 |
| [Sky Claw timeout, blast admission and actual damage order](x1/x1-shared-87c58e.md) | 100 | 8 | 11 |
| [Slide Cannon owner and independent child allocation](x1/x1-event-1e.md) | 394 | 22 | 17 |
| [Slide Cannon patrol, rider contact and laser retirement](x1/x1-actor-slide-cannon.md) | 474 | 29 | 28 |
| [Small $05 links in Hoganmer's five-record chain](x1/x1-pool-f3cf-05.md) | 729 | 23 | 56 |
| [Small $1A from enemy $23, temporary terrain probe and periodic $0C allocation](x1/x1-pool-f3cf-1a.md) | 701 | 23 | 48 |
| [Small $43 and the three acknowledgements in Sigma's phase change](x1/x1-pool-f3cf-43.md) | 716 | 24 | 57 |
| [Small effect 02 from allocation through retirement](x1/x1-service-84a4ab.md) | 157 | 23 | 14 |
| [Small effect nine, signed drift and one extra rightward visit](x1/x1-shared-81f01a.md) | 39 | 6 | 7 |
| [Small object $13, parameter-selected ballistic step and sequence retirement](x1/x1-pool-f3cf-13.md) | 283 | 25 | 18 |
| [Small-effect $23 debris from highway collapses and Mole Borer](x1/x1-pool-f3cf-23.md) | 268 | 21 | 23 |
| [Snow Shooter aim limits and deferred projectile dispatch](x1/x1-actor-53.md) | 348 | 38 | 30 |
| [Snow Shooter aim, slot allocation and hostile projectile $23](x1/x1-pool-f793-23.md) | 589 | 31 | 35 |
| [Snowball growth, terrain samples and delayed breakup](x1/x1-actor-54.md) | 378 | 22 | 15 |
| [Spark Mandrill admission, fixed-color subtraction and descent to the meter](x1/x1-shared-889bee.md) | 109 | 13 | 30 |
| [Spark Mandrill airborne freeze, grounded hold and thaw eligibility](x1/x1-shared-88a275.md) | 50 | 9 | 3 |
| [Spark Mandrill attack decisions and post-action interrupts](x1/x1-spark-mandrill.md) | 273 | 13 | 26 |
| [Spark Mandrill BG3 vertical scroll clamp](x1/x1-event-10.md) | 275 | 16 | 15 |
| [Spark Mandrill ceiling grab, marker-indexed traverse and release](x1/x1-shared-889f37.md) | 124 | 12 | 6 |
| [Spark Mandrill defeat return, pose clock and rematch exit](x1/x1-shared-88a334.md) | 19 | 3 | 7 |
| [Spark Mandrill discharge pair turns by comparing terrain bytes at two fixed offsets](x1/x1-pool-f793-28.md) | 771 | 45 | 79 |
| [Spark Mandrill leap, landing and the simultaneous attack decision](x1/x1-shared-88a17d.md) | 56 | 10 | 4 |
| [Spark Mandrill running punch, stationary fallback and impact gates](x1/x1-shared-88a068.md) | 107 | 12 | 25 |
| [Spark Mandrill thaw fragments and overlapping velocity lookups](x1/x1-pool-f3cf-06.md) | 272 | 30 | 25 |
| [Spiky shell, slope recovery and exposed-wheel countdown](x1/x1-actor-15.md) | 505 | 34 | 29 |
| [Stage $01 four-column contact and timed child requests](x1/x1-pool-f3cf-16.md) | 319 | 26 | 37 |
| [Stage $01 horizontal region controller and linked actor](x1/x1-pool-f336-0c.md) | 351 | 24 | 43 |
| [Stage $05 type 0 ID $16 moves the player left through a three-row gate](x1/x1-pool-f336-16.md) | 388 | 20 | 31 |
| [Stage $0C actor $65 and its nine-direction projectile $31](x1/x1-pool-f793-31.md) | 772 | 33 | 80 |
| [Stage $0C Sigma encounter and pool $F793 projectile $30](x1/x1-pool-f793-30.md) | 774 | 26 | 58 |
| [Stage 01 alternating background scroll lists](x1/x1-pool-f3cf-27.md) | 225 | 14 | 8 |
| [Stage 01 linked head, descent threshold and 200-visit oscillation](x1/x1-shared-82beed.md) | 43 | 7 | 11 |
| [Stage 01 successive segment carries and an unlinked flat support test](x1/x1-shared-82c648.md) | 42 | 9 | 3 |
| [Stage 02 camera-relative spawner and subtype-zero enemy admission](x1/x1-pool-f336-0d.md) | 298 | 18 | 29 |
| [Stage 05 checkpoint actor and the distinct player wait action $46](x1/x1-shared-849ff2.md) | 91 | 17 | 18 |
| [Stage 05 delayed falling supports](x1/x1-pool-f336-10.md) | 262 | 17 | 17 |
| [Stage 05 platform group and two closed movement paths](x1/x1-pool-f336-0e.md) | 387 | 28 | 27 |
| [Stage 05 rider carry with an inherited subpixel](x1/x1-shared-84ab9f.md) | 94 | 7 | 10 |
| [Stage 05 rotating background scroll and camera crossing](x1/x1-pool-f3cf-2f.md) | 355 | 23 | 31 |
| [Stage 05 rows 94 through 96, rearming after rejection and after a fall](x1/x1-shared-87eebb.md) | 65 | 4 | 4 |
| [Stage 05 two-channel window controller](x1/x1-pool-f3cf-2e.md) | 460 | 32 | 33 |
| [Stage 08 tired idle triggers small effect $31/07](x1/x1-service-819e45.md) | 244 | 24 | 18 |
| [Stage 09 actor $66, encounter phases and the Arm Parts decision](x1/x1-actor-66.md) | 1095 | 56 | 130 |
| [Stage 09 actor $69, post-attack damage and release inside the level](x1/x1-shared-88dc97.md) | 224 | 27 | 41 |
| [Stage 09 actor $69, two dash thresholds and dust before the movement step](x1/x1-shared-88df83.md) | 111 | 18 | 20 |
| [Stage 09 auxiliary door and its separate opening signal](x1/x1-pool-f336-15.md) | 311 | 23 | 23 |
| [Stage 09 capsule trigger, fragment burst and map change](x1/x1-actor-64.md) | 408 | 25 | 27 |
| [Stage 09 moving platforms, partial groups and player contact](x1/x1-pool-f336-13.md) | 366 | 28 | 32 |
| [Stage 09 Ride Armor retreat, firing pose and stun shot allocation](x1/x1-shared-83ec30.md) | 60 | 15 | 12 |
| [Stage 09 timed door command order and stack on closure](x1/x1-shared-81ec07.md) | 18 | 2 | 6 |
| [Stage 09 Vile armor, camera equality and independent window reservations](x1/x1-shared-83e813.md) | 120 | 31 | 24 |
| [Stage 12 periodic source and falling patrol](x1/x1-actor-68.md) | 287 | 32 | 50 |
| [Stage command lookup, map writes and paired transfer records](x1/x1-service-848000.md) | 521 | 28 | 31 |
| [Stage entry refills owned words, including the ninth record](x1/x1-shared-809f0f.md) | 47 | 6 | 4 |
| [Stage five actor $48, player attributes, lift path and group-seven handoff](x1/x1-shared-87c242.md) | 303 | 22 | 49 |
| [Stage information panel, priority clear and delayed single-cell updates](x1/x1-shared-80c262.md) | 158 | 14 | 11 |
| [Stage nine actor $69, window attempts, re-entry and presentation](x1/x1-shared-88db7e.md) | 260 | 17 | 42 |
| [Stage palette selection and restoration after capsule dialogue](x1/x1-service-80b4f3.md) | 149 | 21 | 7 |
| [Stage portraits, equipment display and the sign that freezes a sequence](x1/x1-shared-82edf9.md) | 41 | 9 | 13 |
| [Stage Select cursor, confirmation and stage handoff](x1/x1-stage-route.md) | 454 | 26 | 48 |
| [Stage Select HDMA address updates and the four channel records](x1/x1-shared-80c2ff.md) | 823 | 31 | 107 |
| [Stage Select rectangle rows appended to the VRAM queue](x1/x1-shared-808be4.md) | 160 | 15 | 57 |
| [Stage transfer lists, worker completion and VRAM queue publication](x1/x1-shared-80b301.md) | 460 | 24 | 40 |
| [Stage-entry vertical sweep through equality and one overshoot](x1/x1-shared-8090c3.md) | 87 | 9 | 9 |
| [Stage-select cursor positioning and confirmation hold](x1/x1-shared-818000.md) | 632 | 36 | 56 |
| [Stage-zero completion, two text requests and a terminal yielding loop](x1/x1-shared-80a520.md) | 158 | 9 | 35 |
| [Stage-zero window controller and delayed completion signal](x1/x1-pool-f3cf-44.md) | 519 | 24 | 53 |
| [Staged map palette change and the two scrolling palette sequences](x1/x1-shared-809390.md) | 328 | 21 | 30 |
| [Startup status gates, retained settings and the skip branch with a saved index](x1/x1-shared-808556.md) | 171 | 11 | 49 |
| [Stationary $10/$0B effect before landing dust or on a boarding marker](x1/x1-shared-83cd41.md) | 212 | 14 | 33 |
| [Sting Chameleon aerial tongue aim, 32-visit retest and attack markers](x1/x1-shared-888e4f.md) | 232 | 24 | 52 |
| [Sting Chameleon cloak, reveal gates and scanline transfer](x1/x1-sting-chameleon.md) | 589 | 37 | 57 |
| [Sting Chameleon defeat return, pose clock and rematch exit](x1/x1-shared-888cf3.md) | 24 | 5 | 7 |
| [Sting Chameleon ground tongue gate and landing timeout](x1/x1-shared-888ea4.md) | 159 | 15 | 32 |
| [Sting Chameleon hit, recoil selection and contact cadence](x1/x1-shared-88877b.md) | 112 | 10 | 15 |
| [Sting Chameleon spike rain and aimed dart volley](x1/x1-pool-f793-11.md) | 467 | 34 | 45 |
| [Storm Eagle $52, fresh pose markers before the damage scan](x1/x1-shared-87de3f.md) | 208 | 14 | 43 |
| [Storm Eagle defeat return, pose clock and rematch exit](x1/x1-shared-87dde0.md) | 69 | 14 | 13 |
| [Storm Eagle egg flight, slot pressure and ordered hatching](x1/x1-actor-55.md) | 288 | 31 | 38 |
| [Storm Eagle flight, repeat targeting and return](x1/x1-storm-eagle.md) | 233 | 17 | 15 |
| [Storm Eagle hatchling launch, single retarget and collision exits](x1/x1-actor-56.md) | 148 | 18 | 16 |
| [Storm Eagle room crossing, camera lock and slot retries](x1/x1-event-20.md) | 96 | 19 | 11 |
| [Storm Eagle tornado $24 admission, expansion and player displacement](x1/x1-pool-f793-24.md) | 513 | 31 | 61 |
| [Storm Eagle wind puff, allocation clock and retirement](x1/x1-pool-f3cf-29.md) | 555 | 33 | 42 |
| [Terminal segment defeat, two retirement routes and six moving drop attempts](x1/x1-shared-82c4e5.md) | 196 | 9 | 23 |
| [Text attributes and the optional next-cell write](x1/x1-shared-80e709.md) | 161 | 10 | 27 |
| [Text worker startup threshold, advance input and page marker](x1/x1-shared-80e9d8.md) | 116 | 13 | 19 |
| [Text-counter display slots and camera tracking](x1/x1-pool-f3cf-45.md) | 253 | 18 | 17 |
| [The falling rock posts a collision before its receiver advances](x1/x1-shared-83a7dc.md) | 50 | 4 | 9 |
| [The first rising deck step moves the player two pixels](x1/x1-shared-87c12e.md) | 66 | 7 | 8 |
| [The live buster breaks only the second settled cave rock](x1/x1-shared-83be9d.md) | 129 | 5 | 9 |
| [The second floor, sequence completion and first reload](x1/x1-shared-83d99c.md) | 86 | 8 | 12 |
| [Thirty-two directions from explicit points or the player position](x1/x1-shared-84a097.md) | 766 | 29 | 44 |
| [Three ballistic fragments from a linked component](x1/x1-pool-f3cf-04.md) | 397 | 24 | 33 |
| [Three repeated proposals during live Anglerge combat](x1/x1-shared-82b046.md) | 118 | 6 | 5 |
| [Three whirlpool activations under continuous control](x1/x1-shared-81f51f.md) | 95 | 7 | 7 |
| [Three-choice title menu, idle expiry and confirmation wait](x1/x1-shared-8092a2.md) | 248 | 7 | 61 |
| [Thunder Slimer admission, held background, motion and slime burst conditions](x1/x1-actor-03.md) | 904 | 40 | 117 |
| [Thunder Slimer admits four shots during camera convergence at full HP](x1/x1-shared-84b64d.md) | 149 | 9 | 14 |
| [Thunder Slimer approach through both camera rectangles and the ladder](x1/x1-shared-81f708.md) | 130 | 7 | 9 |
| [Thunder Slimer bolt, hostile projectile $18](x1/x1-pool-f793-18.md) | 488 | 32 | 41 |
| [Thunder Slimer defeat cadence, competing effect requests and one-shot bounce](x1/x1-shared-84b791.md) | 499 | 40 | 56 |
| [Thunder Slimer goo, four-shot launch, attachment and release](x1/x1-pool-f793-19.md) | 724 | 38 | 94 |
| [Thunder Slimer landing, alternating BG2 scroll buffers and the staged HDMA list](x1/x1-shared-84b479.md) | 185 | 13 | 9 |
| [Thunder Slimer linked effect and defeat signals](x1/x1-pool-f3cf-32.md) | 291 | 19 | 37 |
| [Thunder Slimer release by ordinary zero and by an edge after wrap](x1/x1-shared-83aa94.md) | 55 | 9 | 7 |
| [Tile index viewer, edge priority and four queue grants per grid](x1/x1-shared-80cf65.md) | 288 | 14 | 35 |
| [Tombot takeoff, first aim and turning velocity](x1/x1-actor-3a.md) | 573 | 25 | 28 |
| [Transition display reset, direct-page aliases and deferred register writes](x1/x1-shared-80891b.md) | 669 | 18 | 131 |
| [Transition reset, pending map clears and the task yield at $80:8A45](x1/x1-shared-808a45.md) | 872 | 26 | 63 |
| [Turn Cannon mounting, volleys and projectile lifetimes](x1/x1-actor-17.md) | 486 | 33 | 63 |
| [Two 28-word transfers for a diagnostic row](x1/x1-shared-84893d.md) | 35 | 3 | 2 |
| [Two bomb trigger paths with the same player](x1/x1-shared-87c95c.md) | 61 | 5 | 8 |
| [Two capsule pulse directions and the delayed period change](x1/x1-shared-87cef3.md) | 197 | 13 | 27 |
| [Two cave rocks settle at different floor heights in one approach](x1/x1-shared-83bce4.md) | 67 | 4 | 9 |
| [Two clocks retire the airport panes before the last map change](x1/x1-shared-87b6f5.md) | 167 | 9 | 18 |
| [Two controller commands against the moving RT-55J guard and body](x1/x1-shared-81a0d9.md) | 158 | 6 | 15 |
| [Two grid bolts, two proximity bolts and live damage on the fourth](x1/x1-shared-81b500.md) | 113 | 10 | 9 |
| [Two page requests and the return to the shell slope](x1/x1-shared-80e01a.md) | 136 | 5 | 12 |
| [Two palette programs, three transfer requests and the final task suspension](x1/x1-shared-80935d.md) | 80 | 9 | 22 |
| [Two projectile arcs from the stage $0C encounter](x1/x1-pool-f793-29.md) | 792 | 37 | 40 |
| [Two requests for player action $3C and actor $67's grip offsets](x1/x1-shared-84a026.md) | 268 | 19 | 46 |
| [Two-stage activation of the segmented enemy and its camera bounds](x1/x1-event-14.md) | 779 | 41 | 49 |
| [Type 1 effect $33 palette selection, clocks and shared color transfer](x1/x1-map-animation.md) | 222 | 25 | 22 |
| [Type 2 slot dispatch, retirement and camera admission](x1/x1-event-dispatch.md) | 408 | 26 | 52 |
| [Type 3 actor $69, hostile projectile $2F and the player-following effect $3F](x1/x1-pool-f793-2f.md) | 487 | 34 | 43 |
| [Unplaced camera lock and interrupted setup](x1/x1-event-0a.md) | 135 | 15 | 15 |
| [Unplaced camera window event and its six-byte descriptor](x1/x1-event-01.md) | 118 | 21 | 3 |
| [Unplaced proximity spawner for Launch Octopus](x1/x1-event-06.md) | 270 | 24 | 17 |
| [Unplaced proximity trigger for actor $02](x1/x1-event-07.md) | 252 | 25 | 21 |
| [Upgraded Buster muzzle, repeated contact and the separate $1D selectors](x1/x1-pool-f6a5-1d.md) | 888 | 47 | 57 |
| [Upper cave entry, camera convergence and six actual wall pieces](x1/x1-shared-87fb91.md) | 107 | 7 | 16 |
| [Vertical boss door from contact through scroll equality and release](x1/x1-boss-door.md) | 365 | 29 | 27 |
| [Victory exit request, centering and departure timing](x1/x1-service-8196dc.md) | 257 | 31 | 32 |
| [Vile’s two Ride Armors, dash aliases, inherited punch timer and charged dash](x1/x1-shared-83d233.md) | 264 | 8 | 86 |
| [Vile’s two Ride Armors, distance gates, random decisions and capture priority](x1/x1-shared-83d0da.md) | 161 | 7 | 48 |
| [Vile’s two Ride Armors, pursuit, punch, jump reversal and fall](x1/x1-shared-83d159.md) | 218 | 9 | 66 |
| [VRAM initialization at $80:8B90 and the two destination selectors](x1/x1-shared-808b90.md) | 510 | 22 | 65 |
| [Wall kick side selection, break flags and effect offsets](x1/x1-service-849a24.md) | 242 | 15 | 20 |
| [Wall slide admission, kick priority, descent and effect timing](x1/x1-wall-contact.md) | 313 | 23 | 20 |
| [Wall-kick preparation, ten-update Dash reservation and release](x1/x1-shared-81873c.md) | 185 | 16 | 31 |
| [Weapon HUD, packed energy writeback and the zero-selection guard](x1/x1-shared-80d90b.md) | 170 | 8 | 10 |
| [X1 Axe Max base, rising logs, release and player displacement](x1/x1-pool-f793-08.md) | 735 | 49 | 87 |
| [X1 class $11 floor sinking and fractional carry](x1/x1-shared-84992c.md) | 17 | 4 | 2 |
| [X1 positional requests, signed offsets and the interrupt queue](x1/x1-shared-8088a2.md) | 1223 | 30 | 153 |
| [X1 semi-charged Buster, muzzle attachment, flight and retirement](x1/x1-pool-f6a5-01.md) | 643 | 37 | 41 |
| [X1 small effect $22 animates in place and retires on the next negative control byte](x1/x1-pool-f3cf-22.md) | 345 | 25 | 18 |
| [X1 stage-select window HDMA by progress mask](x1/x1-shared-80c18d.md) | 786 | 23 | 41 |
| [X1 type 1 ID $18 water-surface follower and periodic child](x1/x1-pool-f3cf-18.md) | 183 | 25 | 16 |
| [X1 type 1 ID $24 nine-member fragment burst](x1/x1-pool-f3cf-24.md) | 228 | 28 | 21 |
| [X1 upgraded Arm Buster waves, slot order and history readers](x1/x1-pool-f6a5-02.md) | 935 | 38 | 78 |
| [Zero in stage 09, the two dialogue windows and opposite exits](x1/x1-shared-88a40b.md) | 130 | 12 | 12 |

## X2

[Call index](x2-calls.md). 102,269 distinct instruction addresses covering 232,445 bytes, 13,728 pointer locations and 12,637 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [A scene checks three launch counts before it visits six fixed records](x2/x2-shared-00a652.md) | 79 | 7 | 21 |
| [Aclanda body volleys and head shots in the $FA37 pool](x2/x2-pool-fa37-29.md) | 714 | 21 | 63 |
| [Aclanda body, linked head and allocation failures](x2/x2-actor-5b.md) | 604 | 20 | 53 |
| [Actor $46 and the stage 07 foreground changes](x2/x2-actor-46.md) | 320 | 20 | 29 |
| [Actor $63 in the Serges Tank encounter](x2/x2-actor-63.md) | 809 | 37 | 69 |
| [Actor $6D writes paired Cx4 rows and requests a transfer to VRAM word $1000](x2/x2-shared-04cb8e.md) | 293 | 23 | 30 |
| [Actor overlap supplies a wall-kick side to the player](x2/x2-service-08d651.md) | 121 | 13 | 20 |
| [Agile delayed copies, two lag offsets and final queue post](x2/x2-shared-04bbe8.md) | 39 | 9 | 10 |
| [Agile Flyer and its two linked side actors](x2/x2-actor-59.md) | 1214 | 41 | 99 |
| [Agile Flyer attack launch and companion synchronization](x2/x2-actor-5d.md) | 589 | 33 | 79 |
| [Agile Flyer projectile $2A, paired split and tracked horizontal routes](x2/x2-pool-fa37-2a.md) | 608 | 31 | 93 |
| [Agile projectile launch heights and marker-controlled flight](x2/x2-pool-fa37-18.md) | 427 | 43 | 29 |
| [Agile reserves two child slots in descending role order](x2/x2-shared-04bc3c.md) | 23 | 7 | 3 |
| [Agile Y history fill, rolling writes and sentinel clock](x2/x2-shared-04bc6b.md) | 61 | 7 | 7 |
| [Air dash admission, release and the grounded recovery fork](x2/x2-air-dash.md) | 457 | 37 | 38 |
| [Alarm and proximity paths for falling floor blocks](x2/x2-actor-54.md) | 277 | 29 | 35 |
| [Alternating eight-effect tail and preserved slot links](x2/x2-shared-038b7c.md) | 40 | 5 | 6 |
| [Alternating weather rows, attenuation, weapon input and HDMA publication](x2/x2-service-07fe93.md) | 133 | 16 | 16 |
| [An expanding and contracting pair of indirect window pages](x2/x2-shared-00a702.md) | 128 | 14 | 19 |
| [Animation selection, countdown and relative loops](x2/x2-service-08c690.md) | 130 | 18 | 18 |
| [Arm upgrade, independent Buster stocks and release routing](x2/x2-buster-storage.md) | 410 | 36 | 67 |
| [Auxiliary pool $09 Shoryuken trail emission and retirement](x2/x2-pool-f9ea-09.md) | 404 | 29 | 56 |
| [B107. Stage-zero arrival, retry and the partner crossing](x2/x2-shared-08954c.md) | 279 | 10 | 17 |
| [B109. CF-0 role assembly under actor and small-slot pressure](x2/x2-shared-08c7b1.md) | 286 | 9 | 13 |
| [B57. Beetron charge, upper and lower wall changes and slot pressure](x2/x2-shared-07d47b.md) | 305 | 5 | 11 |
| [B59. Beetron deck, weapon priorities, player hurt and recoil](x2/x2-shared-07d6b6.md) | 301 | 5 | 11 |
| [B60. Beetron death, interrupted wall edits and timed effects](x2/x2-shared-07d558.md) | 276 | 6 | 15 |
| [B61. Morgun at six stage 04 markers and the two vents](x2/x2-shared-02b982.md) | 320 | 8 | 14 |
| [B61. Morgun body and weapon edges before tail publication](x2/x2-shared-02b98e.md) | 201 | 6 | 4 |
| [B61. Morgun firing path, two near releases and the third slot](x2/x2-shared-02bb7d.md) | 215 | 7 | 8 |
| [B61. Morgun projectile position, contact eligibility and final movement](x2/x2-shared-15fa1f.md) | 169 | 6 | 7 |
| [B61. Two gas pipes, the published tail and the first overlapping actor](x2/x2-shared-02cb81.md) | 228 | 6 | 12 |
| [B73. Captured player records, trap growth, vertical shake and release](x2/x2-shared-02db1e.md) | 439 | 13 | 21 |
| [B74. Crystal Snail landing requests, stored angle and display origin](x2/x2-shared-07b592.md) | 301 | 11 | 14 |
| [B74. Detached-shell fractions, facing, ground contacts and final submission](x2/x2-shared-02dcde.md) | 261 | 13 | 15 |
| [B75. Crystal Snail trail origin and the three shell rotation requests](x2/x2-shared-07b9d0.md) | 575 | 21 | 17 |
| [B76. Crystal Snail crossing shots, wall direction and independent retirement](x2/x2-shared-02da5d.md) | 451 | 13 | 18 |
| [B90. Weather commands, competing region changes and the linked movement pass](x2/x2-shared-07fd27.md) | 485 | 12 | 13 |
| [B90. Weather orb camera admission, weapon feedback and placement reuse](x2/x2-shared-0498c5.md) | 307 | 10 | 19 |
| [B91. Sole Solar stem and charge through one full height cycle](x2/x2-shared-03eb98.md) | 379 | 11 | 12 |
| [B92. Sole Solar landing, carriage, side slide and underside guard](x2/x2-shared-07b3ae.md) | 396 | 9 | 18 |
| [Bar Waying linkage, contact and destruction](x2/x2-actor-bar-waying.md) | 701 | 32 | 46 |
| [Barite Laser carriers in the approach to the stage 09 wall](x2/x2-shared-07dc95.md) | 171 | 12 | 40 |
| [Barite Laser mounts, firing delays and beam release](x2/x2-actor-barite-laser.md) | 636 | 49 | 77 |
| [Barrier Attacker patrol, field lock and death requests](x2/x2-actor-barrier-attacker.md) | 804 | 43 | 45 |
| [Batton Bone wake range, pursuit and ceiling return](x2/x2-actor-50.md) | 494 | 37 | 61 |
| [Beetron linked encounter and terrain exits](x2/x2-actor-beetron.md) | 1037 | 39 | 55 |
| [BG3 waterline bands and duplicate suppression](x2/x2-pool-f653-20.md) | 180 | 13 | 9 |
| [Blecker side contact and delayed projectile targeting](x2/x2-actor-blecker.md) | 396 | 25 | 32 |
| [Blecker spotlight sweep, alarm retention and slot order](x2/x2-actor-blecker-spotlight.md) | 332 | 20 | 16 |
| [Boot Cx4 diagnostic, second-controller selector and completion gate](x2/x2-shared-13f800.md) | 70 | 9 | 26 |
| [Boss defeat palette task, six flashes and the alternate status-four exit](x2/x2-shared-0093a8.md) | 118 | 8 | 20 |
| [Brightness descent, forced blank and task resumption](x2/x2-shared-008619.md) | 368 | 13 | 42 |
| [Bubble Crab 112-line horizontal wave and final discarded read](x2/x2-shared-07ce77.md) | 65 | 10 | 3 |
| [Bubble Crab action draw and the right edge carry](x2/x2-shared-07c38d.md) | 23 | 5 | 2 |
| [Bubble Crab attack selection and linked barrier](x2/x2-bubble-crab.md) | 252 | 22 | 29 |
| [Bubble Crab body palette staging and full CGRAM transfer](x2/x2-service-07d081.md) | 176 | 17 | 8 |
| [Bubble Crab channel-four indirect runs and zero padding](x2/x2-shared-07cf2c.md) | 80 | 7 | 3 |
| [Bubble Crab creates small-slot ID $1C for a moving level and two transient variants](x2/x2-pool-f653-1c.md) | 296 | 18 | 37 |
| [Bubble Crab hit flash and last-frame restoration](x2/x2-shared-07ca70.md) | 20 | 4 | 1 |
| [Bubble Crab projectile $09 links, spread and summon shields](x2/x2-pool-fa37-09.md) | 637 | 30 | 65 |
| [Bubble Crab shared dash, timer edge and Guard interruption](x2/x2-shared-07c846.md) | 41 | 12 | 7 |
| [Bubble Crab shield edge runs and BG2 transfer](x2/x2-service-07cff4.md) | 234 | 21 | 9 |
| [Bubble Crab simultaneous contact, death pose and water shutdown](x2/x2-shared-07ca3d.md) | 40 | 12 | 11 |
| [Bubble Crab Spin Wheel recoil, floor precedence and counterattack](x2/x2-shared-07c6ea.md) | 57 | 12 | 10 |
| [Bubble Crab summons, individual shields and the transition from ascent to pursuit](x2/x2-actor-25.md) | 384 | 38 | 70 |
| [Bubble Crab through the hub pads, shared water and player handoff](x2/x2-shared-07c0bf.md) | 138 | 31 | 26 |
| [Bubble Splash orbit, visibility and receiver contacts](x2/x2-bubble-splash-orbit.md) | 120 | 17 | 20 |
| [Building row and column transfers for the large inline queue](x2/x2-shared-00b441.md) | 349 | 19 | 11 |
| [Buster request overrides before shot activation](x2/x2-shared-08c4f0.md) | 12 | 1 | 1 |
| [Camera admission, event indexing and retirement](x2/x2-proximity.md) | 498 | 32 | 32 |
| [Camera admission, six slot queues and restored-list displacement](x2/x2-service-00d834.md) | 296 | 24 | 17 |
| [Camera follow, edge clamps and delayed lock changes](x2/x2-camera-scroll.md) | 301 | 29 | 11 |
| [Camera lower-bound damage and the shared hurt entry](x2/x2-shared-08dbdf.md) | 28 | 9 | 1 |
| [Camera region selection, ordered limit writes and retirement](x2/x2-event-00.md) | 215 | 28 | 32 |
| [Camera window table and six-byte descriptor](x2/x2-event-01.md) | 118 | 15 | 3 |
| [Camera-gated transfer controller with paired subtypes](x2/x2-actor-02.md) | 174 | 20 | 15 |
| [Cancel selected task headers with a seven-bit mask](x2/x2-shared-0081bd.md) | 487 | 29 | 55 |
| [Cannon Driver firing order and projectile slot reuse](x2/x2-actor-cannon-driver.md) | 756 | 34 | 55 |
| [Cannon Driver heavy firing smoke in the $1818 pool](x2/x2-pool-f653-0d.md) | 346 | 20 | 37 |
| [Cannon Driver opening smoke, allocation order and retained fractions](x2/x2-shared-03909e.md) | 547 | 26 | 44 |
| [Capsule acquisition, overlay allocation and part-specific reward writes](x2/x2-capsule.md) | 350 | 34 | 24 |
| [Capsule admission, stage 7 state and Shoryuken routing](x2/x2-actor-4d.md) | 654 | 27 | 88 |
| [Capsule bursts, random velocity and delayed small-slot release](x2/x2-pool-f653-39.md) | 302 | 24 | 25 |
| [Capsule celebration request, action $38 and crystal allocation](x2/x2-shared-08dd15.md) | 52 | 12 | 9 |
| [Capsule hologram, mouth transition and idle text-slot latch](x2/x2-shared-29b4be.md) | 13 | 2 | 3 |
| [Capsule hologram, three visible visits and one hidden transfer path](x2/x2-shared-29b41f.md) | 26 | 5 | 5 |
| [Capsule portrait allocation, slot order and mouth changes](x2/x2-shared-29b571.md) | 71 | 13 | 12 |
| [CF-0 defeat pulses override one row of the palette mirror](x2/x2-shared-07a3c4.md) | 77 | 9 | 11 |
| [CF-0 linked type 1 $01 records, defeat pulses and release order](x2/x2-pool-f653-01.md) | 709 | 44 | 78 |
| [CF-0 linked-part commands and completion timing](x2/x2-shared-08c705.md) | 854 | 23 | 219 |
| [Charge palette requests, next selector and stored-shot event](x2/x2-shared-08be18.md) | 41 | 7 | 4 |
| [Charge particle allocation, phase gates and exact counter transitions](x2/x2-pool-f9ea-01.md) | 462 | 35 | 21 |
| [Charged Bubble Splash emitter, child reservation and final orbit step](x2/x2-pool-f90d-11.md) | 373 | 42 | 52 |
| [Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries](x2/x2-pool-f90d-10.md) | 508 | 31 | 23 |
| [Charged Magnet Mine, projectile attraction and Giga Crush meter conversion](x2/x2-pool-f90d-16.md) | 909 | 48 | 62 |
| [Charged selection $0A and the five-way shot in pool $F90D](x2/x2-pool-f90d-14.md) | 617 | 28 | 40 |
| [Charged Silk Shot allocation, release and material branches](x2/x2-pool-f90d-12.md) | 940 | 31 | 39 |
| [Charged Spin Wheel root, burst allocation and fragment retirement](x2/x2-pool-f90d-13.md) | 483 | 40 | 36 |
| [Charged Strike Chain initializes an eight-pixel hook and a distinct refund path](x2/x2-shared-01a6de.md) | 39 | 8 | 13 |
| [Checkpoint handoff and the stage-five request override](x2/x2-shared-009823.md) | 19 | 5 | 3 |
| [Checkpoint lookup, camera limits and teleport handoff](x2/x2-checkpoint-loader.md) | 209 | 28 | 18 |
| [Checkpoint marker admission, axis tests and retirement](x2/x2-event-0b.md) | 227 | 24 | 14 |
| [Checkpoint-zero burst and child attachment checks](x2/x2-event-09.md) | 198 | 17 | 17 |
| [Chop Register state, room limits and projected contacts](x2/x2-actor-chop-register.md) | 1071 | 59 | 122 |
| [Chop Register, three room colors and the first palette transfer](x2/x2-shared-298083.md) | 8 | 1 | 3 |
| [Common palette calls and two serialized resource tasks](x2/x2-shared-009eee.md) | 22 | 3 | 10 |
| [Compact Giga Crush windows from live room writers and Bubble Crab shield release](x2/x2-shared-07c34d.md) | 64 | 6 | 1 |
| [Complete parts, three scene effects and a bounded eight-fragment burst](x2/x2-shared-29c10b.md) | 96 | 10 | 15 |
| [Configurable controller masks, conflict swaps and rising edges](x2/x2-shared-00e56b.md) | 173 | 15 | 9 |
| [Crash Roader wall kicks, dust and fragment attempts](x2/x2-actor-crash-roader.md) | 480 | 28 | 66 |
| [Croaker Hopper body, companion handoff and volley slots](x2/x2-actor-croaker-hopper.md) | 1164 | 31 | 138 |
| [Crossing direction and resource selection](x2/x2-event-15.md) | 261 | 29 | 51 |
| [Crystal Block $51, four moving solids and stage $06 terrain changes](x2/x2-actor-51.md) | 674 | 65 | 92 |
| [Crystal Hunter applies gravity before limiting only the velocity high byte](x2/x2-shared-018dbc.md) | 60 | 7 | 16 |
| [Crystal Hunter hit admission, retained enemy and frozen platform](x2/x2-crystal-hunter.md) | 360 | 32 | 20 |
| [Crystal Snail armor rescan, Magnet Mine dislodging and forced wall loss](x2/x2-shared-07b5e8.md) | 78 | 11 | 15 |
| [Crystal Snail attached and detached falls, floor-latched landing and idle return](x2/x2-shared-07ba2d.md) | 35 | 6 | 10 |
| [Crystal Snail burst, capture latch and escape timing](x2/x2-pool-fa37-0b.md) | 533 | 48 | 31 |
| [Crystal Snail checkpoint 4 and player state $18](x2/x2-additional-checkpoints-06.md) | 361 | 24 | 28 |
| [Crystal Snail defeat, task publication and the eight stage clocks](x2/x2-shared-07bd4a.md) | 16 | 6 | 5 |
| [Crystal Snail dive distance, scaled squares and strict trial bound](x2/x2-shared-00cc51.md) | 94 | 10 | 1 |
| [Crystal Snail ejection expiry, trail reuse and small-slot display visits](x2/x2-shared-03ebb3.md) | 15 | 3 | 4 |
| [Crystal Snail ejection hold, effect allocation and alternate landing paths](x2/x2-shared-07bba2.md) | 61 | 13 | 16 |
| [Crystal Snail facing at the end of the opening animation](x2/x2-shared-07bdb4.md) | 11 | 3 | 2 |
| [Crystal Snail five-step armor push before the flash update](x2/x2-shared-07bd97.md) | 20 | 4 | 1 |
| [Crystal Snail flash reload, frame mask and expiry](x2/x2-shared-07bd72.md) | 34 | 5 | 2 |
| [Crystal Snail from ordinary and pad seven admission through five rebounds and HP release](x2/x2-shared-07b455.md) | 206 | 31 | 46 |
| [Crystal Snail ground decision shared by recoil, opening and time release](x2/x2-shared-07be9b.md) | 14 | 3 | 4 |
| [Crystal Snail hide and rise under weapon pulses, timer expiry and slow selection](x2/x2-shared-07b720.md) | 90 | 10 | 28 |
| [Crystal Snail ice block initialization and shared state](x2/x2-event-11.md) | 401 | 13 | 21 |
| [Crystal Snail jumping pursuit from ground selection to the landing marker](x2/x2-shared-07bcbf.md) | 83 | 14 | 12 |
| [Crystal Snail last dive movement, retry masks and opening alignment](x2/x2-shared-07b990.md) | 54 | 11 | 9 |
| [Crystal Snail restores the exposed body before the optional second animation](x2/x2-shared-07be83.md) | 36 | 5 | 8 |
| [Crystal Snail run toward a kicked shell and wall restart](x2/x2-shared-07bd21.md) | 23 | 4 | 7 |
| [Crystal Snail shell recovery, kick dispatch and time gates](x2/x2-crystal-snail.md) | 504 | 27 | 42 |
| [Crystal Snail shell rotation and six-record transfer queue](x2/x2-service-07bdc6.md) | 321 | 20 | 14 |
| [Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors](x2/x2-shared-07b89d.md) | 68 | 17 | 15 |
| [Crystal Snail shot $0C, active counts and the final buffer byte](x2/x2-pool-fa37-0c.md) | 314 | 19 | 27 |
| [Crystal Snail trail request cadence and 32 velocity pairs](x2/x2-shared-07c021.md) | 54 | 8 | 4 |
| [Crystal Snail volley windup, marker timing and allocation pressure](x2/x2-shared-07ba80.md) | 13 | 4 | 3 |
| [Cx4 check labels, status records and NMI gates](x2/x2-shared-13fa57.md) | 70 | 7 | 7 |
| [Cx4 command vectors, busy polling and interrupt control in WRAM](x2/x2-service-7e2686.md) | 103 | 8 | 5 |
| [Cx4 register readback, triplet pattern and descending RAM checks](x2/x2-shared-13f8b7.md) | 81 | 7 | 12 |
| [Dash Buster admission, reflected motion and two impact states](x2/x2-pool-f90d-06.md) | 727 | 31 | 45 |
| [Death palette clock and independent five-bit saturation](x2/x2-shared-08c253.md) | 37 | 5 | 1 |
| [Default IRQ target, its self-loop and the alternate trampoline](x2/x2-service-7e23c0.md) | 10 | 2 | 3 |
| [Defeat setup, actor scheduling and player requests](x2/x2-shared-2ac082.md) | 659 | 24 | 80 |
| [Deferred staging wrapper, selector lifetime and accumulated transfer offset](x2/x2-service-00b058.md) | 86 | 12 | 8 |
| [Demo load order, initial seed and ninth camera sample](x2/x2-shared-008e68.md) | 25 | 9 | 6 |
| [Detached Pararoid script selection, jump launch and wait](x2/x2-shared-01c48f.md) | 108 | 13 | 19 |
| [Detailed check three and the mirrored internal ROM sum](x2/x2-shared-13f96e.md) | 80 | 10 | 8 |
| [Detailed checks four and five, command stepping and signed squares](x2/x2-shared-13f985.md) | 71 | 7 | 11 |
| [Dialogue request $02:E7B4, small actor $2A and caller completion signals](x2/x2-shared-02e7b4.md) | 913 | 36 | 105 |
| [Dialogue task registration, ten request sites and thirteen command handlers](x2/x2-shared-00ea07.md) | 763 | 30 | 122 |
| [Direct Cx4 upload lists for seven caller sites](x2/x2-shared-08ca5c.md) | 133 | 15 | 59 |
| [Direct pause bars, ownership and quarter-cell energy](x2/x2-shared-00c838.md) | 67 | 5 | 3 |
| [Discrete launch solver at $04:81C1 and three velocity consumers](x2/x2-shared-0481c1.md) | 595 | 29 | 37 |
| [Disk Boy 08, shield handoff and the remaining flight budget](x2/x2-actor-disk-boy08.md) | 1287 | 51 | 146 |
| [Door action override, save slot and competing release requests](x2/x2-shared-08dcb1.md) | 29 | 7 | 6 |
| [Dynamic tile queue, budget stalls and the post-transfer palette call](x2/x2-service-00b110.md) | 70 | 11 | 11 |
| [Dynamic weapon labels, icon strides and the separate Exit block](x2/x2-shared-00c8c8.md) | 76 | 3 | 20 |
| [Eight-pixel refresh gates and wrapped strip selection for both layers](x2/x2-shared-00b3a9.md) | 98 | 13 | 12 |
| [Enemy-clear gate and timed map replacement](x2/x2-event-02.md) | 145 | 19 | 18 |
| [Fall into Land, ladder sampling and first-shot priority](x2/x2-shared-0898cd.md) | 59 | 15 | 17 |
| [Family 0 $0C falling record, grip gate and ten-fragment retirement](x2/x2-pool-f59a-0c.md) | 377 | 24 | 25 |
| [Family 1 ID $3D and the three Hunter position flags](x2/x2-pool-f653-3d.md) | 444 | 24 | 47 |
| [Family 1 ID $3E controls half-speed BG3 scrolling](x2/x2-pool-f653-3e.md) | 186 | 15 | 9 |
| [Family 1 record $38 and its dynamic creation path](x2/x2-pool-f653-38.md) | 367 | 27 | 23 |
| [First background dispatch defers half tracking](x2/x2-shared-00df1b.md) | 7 | 1 | 1 |
| [First opening screen, Start gate and register handoff](x2/x2-shared-008bb0.md) | 36 | 6 | 12 |
| [Fishern tracking overlap and timed child spawning](x2/x2-actor-fishern.md) | 797 | 27 | 72 |
| [Five $F0 call sites and their inherited argument bytes](x2/x2-shared-0084f5.md) | 138 | 10 | 31 |
| [Five drive classes and the asymmetric speed limit on descents](x2/x2-shared-02a4ca.md) | 181 | 13 | 42 |
| [Fixed stage-end palette controls outside the placement set](x2/x2-shared-00f4a4.md) | 71 | 7 | 4 |
| [Flame Stag airborne defeat and the two landing gates](x2/x2-shared-04c250.md) | 71 | 12 | 12 |
| [Flame Stag combat dispatch, forced choices and recoil](x2/x2-flame-stag.md) | 299 | 31 | 26 |
| [Flame Stag dash counts its opening visit and skips the terminal move](x2/x2-shared-04c48b.md) | 46 | 11 | 11 |
| [Flame Stag followers and the two projectile trajectories](x2/x2-pool-fa37-1a.md) | 855 | 26 | 61 |
| [Flame Stag grab charge, asymmetric catch boundary and wall exit](x2/x2-shared-04c722.md) | 52 | 14 | 20 |
| [Flame Stag head flame uses horizontal carry in its vertical anchor](x2/x2-shared-04c98c.md) | 97 | 20 | 8 |
| [Flame Stag in checkpoint five, the two captures and the rebound](x2/x2-shared-04c7ce.md) | 95 | 12 | 21 |
| [Flame Stag paired shots, second marker and rest](x2/x2-shared-04c6b9.md) | 27 | 7 | 4 |
| [Flame Stag room admission, the unchecked head slot and entrance rebound](x2/x2-shared-04bf3e.md) | 133 | 21 | 28 |
| [Flame Stag trail companion and shared volley gate](x2/x2-pool-f653-26.md) | 262 | 16 | 22 |
| [Flame Stag wall jumps, corrected heights and the first ordinary decision](x2/x2-shared-04c357.md) | 112 | 12 | 24 |
| [Flame Stag wall rise and the width of the receiver check on allocation failure](x2/x2-shared-04c5a1.md) | 82 | 16 | 21 |
| [Foreground fill, shared row pairs and the first combined background batch](x2/x2-shared-00b347.md) | 36 | 5 | 10 |
| [Four cursor positions insert six scheduler waits before label publication](x2/x2-shared-00ed85.md) | 34 | 3 | 8 |
| [Four Mode 7 port writes after the inline queue jump](x2/x2-shared-0882cf.md) | 8 | 2 | 1 |
| [Four moving supports summoned by the stage $0A controller](x2/x2-pool-f59a-17.md) | 474 | 32 | 29 |
| [Four synchronized stage presentation actors](x2/x2-actor-69.md) | 320 | 25 | 31 |
| [Four-word component packing before the $19 controller updates its working bytes](x2/x2-shared-07fda2.md) | 671 | 25 | 43 |
| [Full-charge launch still runs the camera test before the first movement](x2/x2-shared-018b09.md) | 98 | 12 | 30 |
| [Garakuta Robot repair links and terminal weapon-energy drops](x2/x2-actor-garakuta-robot.md) | 586 | 25 | 54 |
| [Garakuta Robot two ordered debris attempts after a nonterminal break](x2/x2-shared-07a60e.md) | 38 | 7 | 2 |
| [Gas Pipe ignition and first-overlap priority](x2/x2-actor-gas-pipe.md) | 534 | 28 | 42 |
| [Giga Crush admission, deferred weapon $0F and receiver responses](x2/x2-pool-f90d-0f.md) | 517 | 28 | 34 |
| [Giga Crush midpoint extents and the zero-radius tail calls](x2/x2-shared-08a276.md) | 120 | 9 | 6 |
| [Giga Crush outer and inner extent reset](x2/x2-shared-08a20e.md) | 24 | 2 | 2 |
| [Giga Crush paired outer and inner interval initialization](x2/x2-shared-08a236.md) | 36 | 4 | 2 |
| [Giga Crush phase clocks, line expansion and channel setup](x2/x2-shared-089f23.md) | 184 | 11 | 22 |
| [Giga Crush pool $F9EA ID zero, corner followers and rising slots](x2/x2-pool-f9ea-00.md) | 609 | 41 | 66 |
| [Giga Crush scanline plotters, shared cursor and WRAM aliases](x2/x2-shared-08a38e.md) | 165 | 15 | 20 |
| [Giga Crush seven suspension bits and increment-based restore](x2/x2-shared-08a59f.md) | 33 | 3 | 3 |
| [Gigantic Mechaniloid CF-0 linked countdowns and completion signals](x2/x2-shared-08c6db.md) | 439 | 27 | 60 |
| [Gigantic Mechaniloid CF-0 refreshes existing child records](x2/x2-shared-08c861.md) | 702 | 30 | 158 |
| [Gigantic Mechaniloid CF-0, six linked roles and defeat gates](x2/x2-actor-0e.md) | 2126 | 66 | 484 |
| [Greenhouse platform group, rider motion and BG2 scroll](x2/x2-actor-1c.md) | 301 | 25 | 21 |
| [Grid navigation tests the unwrapped row before allowing a horizontal step](x2/x2-shared-00ee81.md) | 55 | 6 | 1 |
| [Ground dash entry, movement budget and auxiliary slot gates](x2/x2-service-08ba64.md) | 265 | 20 | 19 |
| [Hanged Reploid defeat, drops and fragment scheduling](x2/x2-actor-hanged-reploid.md) | 457 | 20 | 32 |
| [Hanged Reploid gravity uses the raw field parameter](x2/x2-shared-01c2f6.md) | 46 | 6 | 4 |
| [Hanged Reploid release, three-hop sequence and marker-gated dwell](x2/x2-shared-01bf9b.md) | 122 | 12 | 17 |
| [Hanged Reploid support and eight-update motion cycle](x2/x2-pool-f653-0f.md) | 360 | 19 | 51 |
| [Hanged Reploid surviving head, weapon priority, body burst and fall](x2/x2-shared-01c192.md) | 71 | 13 | 20 |
| [Hanged Reploid surviving-head projectile, hostile ID $03](x2/x2-pool-fa37-03.md) | 407 | 33 | 44 |
| [Header-dependent delay and three holds around the startup input polls](x2/x2-shared-0082b4.md) | 18 | 3 | 7 |
| [Held direction and horizontal speed in jumps, falls and airborne arm shots](x2/x2-service-08beb3.md) | 290 | 21 | 30 |
| [Helmet sheet selection and the three fixed armor slots](x2/x2-service-08b97c.md) | 222 | 20 | 28 |
| [Horizontal camera shake requests and expiration](x2/x2-shared-08df87.md) | 484 | 27 | 48 |
| [Hurt recovery tests the old completion flag but current directional contact](x2/x2-shared-089a1a.md) | 43 | 8 | 8 |
| [Ice block map updates at the current integer position](x2/x2-shared-03cd05.md) | 813 | 30 | 75 |
| [Immediate staging list continuation and repeated source offsets](x2/x2-service-00afde.md) | 49 | 10 | 3 |
| [Inclusive receiver and candidate hitbox overlap](x2/x2-service-08d865.md) | 160 | 26 | 7 |
| [Installer selector calls, lock countdown and the bank-$2A return paths](x2/x2-shared-2acaef.md) | 483 | 22 | 87 |
| [Installer terrain patches, breakable receivers and destruction slots](x2/x2-actor-installer.md) | 454 | 20 | 30 |
| [Interrupt either airborne arm shot with Jump and test the queued wall shot](x2/x2-shared-08ae2b.md) | 78 | 12 | 34 |
| [Intro five-item batches and delayed group activation](x2/x2-event-06.md) | 355 | 23 | 18 |
| [Intro hatch map writes and clipped tile updates](x2/x2-service-01de92.md) | 322 | 24 | 29 |
| [Intro horizontal hatch, item scheduling and player action handoff](x2/x2-intro-door.md) | 322 | 26 | 22 |
| [Item Tracer target activation and camera release](x2/x2-pool-f653-3b.md) | 443 | 17 | 32 |
| [Item Tracer target scan, camera gate and release](x2/x2-item-tracer.md) | 295 | 33 | 26 |
| [Jelly Seeker companion, alternating visibility and death sequence](x2/x2-actor-jelly-seeker.md) | 537 | 31 | 46 |
| [Jump admission, walking impulses and first displacement](x2/x2-service-08b9c8.md) | 323 | 27 | 41 |
| [Ladder action selectors and the same-update descent handoff](x2/x2-shared-08bacb.md) | 21 | 3 | 7 |
| [Last inward window step, two palette rows and fixed-color descent](x2/x2-shared-00a985.md) | 71 | 8 | 1 |
| [Lift Platform boarding, route changes and helper lifetime](x2/x2-actor-62.md) | 409 | 26 | 38 |
| [Linked lifetime and a rising water probe](x2/x2-pool-f653-17.md) | 109 | 17 | 18 |
| [Linked Rideroid effects and terminal marker timing](x2/x2-pool-f653-2c.md) | 217 | 19 | 12 |
| [Lives words and the carry inherited from the icon writer](x2/x2-shared-00c9c0.md) | 32 | 3 | 1 |
| [Long movement bridge for projectile $2C and conversion timing](x2/x2-shared-2ad9df.md) | 19 | 8 | 4 |
| [Magna Centipede arrival, tail slot order and gauge handoff](x2/x2-shared-04ac3e.md) | 63 | 8 | 20 |
| [Magna Centipede event routing and attack selection](x2/x2-magna-centipede.md) | 413 | 27 | 77 |
| [Magna Centipede facing, launch signs and tail animation requests](x2/x2-service-04b394.md) | 119 | 14 | 24 |
| [Magna Centipede final body orientation merge](x2/x2-shared-04b2e4.md) | 6 | 2 | 1 |
| [Magna Centipede floor and ceiling landing command on original terrain](x2/x2-shared-04ae6f.md) | 23 | 3 | 11 |
| [Magna Centipede four cumulative drain levels](x2/x2-shared-04b6a2.md) | 45 | 9 | 9 |
| [Magna Centipede grab handshake, struggle deadline and grip pulse](x2/x2-shared-04afe9.md) | 180 | 14 | 36 |
| [Magna Centipede hit response and tail fragment slots](x2/x2-service-04b2eb.md) | 289 | 31 | 29 |
| [Magna Centipede projectile $14 with mirrored launch offsets and a timed steering window](x2/x2-pool-fa37-14.md) | 421 | 43 | 38 |
| [Magna Centipede pull and throw publish integer coordinates](x2/x2-shared-04b538.md) | 25 | 8 | 4 |
| [Magna Centipede pull helper, resistance and two post-publication checks](x2/x2-shared-04b254.md) | 181 | 14 | 14 |
| [Magna Centipede tail volley, approach coordinates and return masks](x2/x2-pool-fa37-16.md) | 828 | 38 | 69 |
| [Magna Centipede throw allocation and first displacement within the actor pass](x2/x2-shared-04b299.md) | 41 | 7 | 8 |
| [Magna Centipede transform sampling, Cx4 command and seven transfer records](x2/x2-shared-04b740.md) | 267 | 18 | 36 |
| [Magna Quartz admission, damage and linked actor](x2/x2-actor-53.md) | 647 | 24 | 41 |
| [Magna Quartz mobile actor, two-stage shutdown and projectile handoff](x2/x2-actor-4c.md) | 853 | 35 | 86 |
| [Magna Quartz projectile timing, terrain rebounds and short-lived trail](x2/x2-pool-fa37-24.md) | 1130 | 36 | 83 |
| [Magnet Mine steering, attachment and chain reaction](x2/x2-pool-f90d-0d.md) | 540 | 33 | 38 |
| [Magnetic field links, ordered release and a width-dependent timer after exhaustion](x2/x2-shared-29d2f1.md) | 101 | 9 | 10 |
| [Magnetic field restoration copies three neutral colors on both release paths](x2/x2-shared-29d2da.md) | 47 | 7 | 18 |
| [Master brightness rise and the scheduler wait at $00:85F7](x2/x2-shared-0085f7.md) | 409 | 30 | 57 |
| [Mecha Arm chain construction, target priority and reverse teardown](x2/x2-actor-mecha-arm.md) | 657 | 22 | 51 |
| [Mecha Arm claw steering, shared angular commands and pose timing](x2/x2-shared-078e68.md) | 671 | 29 | 65 |
| [Mecha Arm claw weapon results, reflection and published X](x2/x2-shared-078cf9.md) | 11 | 4 | 2 |
| [Menu player initialization, forced second pass and cursor position](x2/x2-shared-009080.md) | 58 | 12 | 16 |
| [Morgun movement, shot slots and flame contact](x2/x2-actor-morgun.md) | 581 | 33 | 44 |
| [Morph Moth adult handoff, wing link, scatter, beam and defeat](x2/x2-actor-4b.md) | 1126 | 36 | 114 |
| [Morph Moth catch flag and the first pull visit](x2/x2-shared-03ae80.md) | 20 | 6 | 4 |
| [Morph Moth cocoon angle step and sign-crossing clock](x2/x2-shared-03b4ac.md) | 89 | 8 | 14 |
| [Morph Moth cocoon scrap projectiles, loose launch and returning spin](x2/x2-pool-fa37-22.md) | 908 | 33 | 50 |
| [Morph Moth release vectors on the ordinary drop and transformation](x2/x2-shared-03b06f.md) | 102 | 13 | 14 |
| [Morph Moth rolling alignment, wall reversal and asymmetric braking](x2/x2-shared-03adcf.md) | 129 | 15 | 18 |
| [Morph Moth roof pairs, shared explosion slots and adult scheduling](x2/x2-shared-03b175.md) | 84 | 9 | 5 |
| [Morph Moth saves the base script even while the burn selector is locked](x2/x2-shared-03b650.md) | 170 | 12 | 36 |
| [Morph Moth scatter $23, pre-move dust, collision and the two camera windows](x2/x2-pool-fa37-23.md) | 778 | 55 | 53 |
| [Morph Moth snapshots angle once and queues six strips together](x2/x2-shared-03b364.md) | 213 | 20 | 49 |
| [Morph Moth thread extension and the terminal return at $03:E8B9](x2/x2-pool-f653-2e.md) | 336 | 22 | 27 |
| [Morph Moth thread head and strand allocation](x2/x2-pool-f59a-13.md) | 300 | 14 | 20 |
| [Morph Moth thread link projection](x2/x2-pool-f653-2d.md) | 378 | 24 | 39 |
| [Morph Moth transformation and actor slot handoff](x2/x2-morph-moth.md) | 265 | 23 | 12 |
| [Mounted destruction begins with nine effects and a two-effect continuation](x2/x2-shared-038b11.md) | 61 | 9 | 8 |
| [Moving-water gravity selector and equality retention](x2/x2-shared-08c00b.md) | 16 | 3 | 2 |
| [Neo Sigma approach limits the stored rightward speed after moving](x2/x2-shared-2ae5e4.md) | 41 | 5 | 4 |
| [Neo Sigma emergence, color controls and paired projectile barrier](x2/x2-shared-2ae053.md) | 15 | 4 | 3 |
| [Neo Sigma entry effect, room setup and player positioning](x2/x2-shared-2adf85.md) | 81 | 10 | 11 |
| [Neo Sigma paired palette copies with two offset sources](x2/x2-shared-2ae6c8.md) | 38 | 6 | 2 |
| [Neo Sigma projectile $30 contact, horizontal shot and ordered fan](x2/x2-pool-fa37-30.md) | 867 | 29 | 65 |
| [Neo Sigma switches five contact and terrain descriptor pairs](x2/x2-shared-2ae6ba.md) | 283 | 17 | 52 |
| [Neo Sigma wall contact, reversal and landing redispatch](x2/x2-shared-2ae3d7.md) | 33 | 7 | 7 |
| [Neo Sigma window return, health publication and exact fill condition](x2/x2-shared-2ae0de.md) | 21 | 4 | 7 |
| [NMI fixed fills and three VRAM transfer queues](x2/x2-service-7e219d.md) | 250 | 27 | 8 |
| [NMI frame handshake and two-port joypad latches](x2/x2-interrupts.md) | 207 | 21 | 17 |
| [NMI object and palette DMA with seven HDMA descriptors](x2/x2-service-7e2043.md) | 195 | 22 | 4 |
| [Nonlethal spikes on original X2 foregrounds, vertical rejection and body armor](x2/x2-shared-08d509.md) | 66 | 9 | 9 |
| [Normal Bubble Splash shot lifecycle and slot mask](x2/x2-pool-f90d-08.md) | 833 | 36 | 83 |
| [One scheduler suspension inside the optional intermediate sequence](x2/x2-shared-00abcc.md) | 44 | 5 | 7 |
| [One-shot map commands and display boundaries](x2/x2-event-1b.md) | 570 | 29 | 25 |
| [One-time eligibility check and camera lock past the event X](x2/x2-event-13.md) | 93 | 17 | 6 |
| [Opening actor $12 builds and retires channel-five horizontal scroll](x2/x2-shared-04d7c4.md) | 127 | 11 | 2 |
| [Opening actor $13 terrain impact, ten fragment reservations and retirement](x2/x2-shared-02b7a4.md) | 60 | 14 | 6 |
| [Opening actor $13, Scrambler conversion and the alternative Mecha Arm target](x2/x2-shared-02b5f7.md) | 175 | 24 | 12 |
| [Opening actor $43 periodic children and the linked phase-six request](x2/x2-shared-2af4f3.md) | 117 | 14 | 20 |
| [Opening actor $6C and its completion signal](x2/x2-actor-6c.md) | 379 | 22 | 38 |
| [Opening CPU consumer for synthetic Cx4 result records](x2/x2-shared-078340.md) | 159 | 11 | 3 |
| [Opening group four horizontal thresholds and the fall decision](x2/x2-shared-07f4f9.md) | 82 | 8 | 4 |
| [Opening group member two tests player overlap and latches contact](x2/x2-shared-07f50f.md) | 31 | 8 | 3 |
| [Opening group members finish falling before the item slot is freed](x2/x2-shared-07f4b4.md) | 18 | 5 | 2 |
| [Opening group palette children, launch interval and two restore paths](x2/x2-shared-07f387.md) | 64 | 15 | 2 |
| [Opening marker admission and deferred controller allocation](x2/x2-event-07.md) | 243 | 25 | 13 |
| [Opening palette sequence, queue rewind and paired VRAM writes](x2/x2-shared-009248.md) | 59 | 6 | 15 |
| [Opening point five clears 32 VRAM words and defers display release](x2/x2-shared-008a5d.md) | 35 | 9 | 10 |
| [Opening scroll pair, staggered starts and four palette passes](x2/x2-shared-008c80.md) | 277 | 18 | 26 |
| [Opening scroll shadows and their six ordered register pairs](x2/x2-shared-008df8.md) | 19 | 12 | 3 |
| [Opening sequence checkpoint selection and event handoff](x2/x2-additional-checkpoints-00.md) | 787 | 19 | 78 |
| [Opening task at slot one, fixed-color rise, hold and descent](x2/x2-shared-00931a.md) | 37 | 5 | 10 |
| [Opening trail, linked bike effects and release to Cannon Driver](x2/x2-shared-03eb84.md) | 86 | 10 | 12 |
| [Opening transform preparation, interrupt handoff and actor release](x2/x2-shared-078000.md) | 180 | 12 | 13 |
| [Opening-stage controller batch and slot retry](x2/x2-event-05.md) | 114 | 18 | 8 |
| [Opening-stage repeat spawner and linked moving actor](x2/x2-event-03.md) | 320 | 26 | 22 |
| [Optional weapon sequence waits for the last stage table and uses resource A1](x2/x2-shared-00a825.md) | 42 | 7 | 11 |
| [Optional weapon sequence, stage substitution and two attempts](x2/x2-shared-00acff.md) | 215 | 22 | 20 |
| [Options binding labels select the highest set bit or a ninth fallback](x2/x2-shared-00ec69.md) | 83 | 6 | 6 |
| [Options initialization separates title templates, assignments and the last setting](x2/x2-shared-00ea50.md) | 42 | 6 | 15 |
| [Options moves the cursor before consuming a row action](x2/x2-shared-00eac0.md) | 60 | 5 | 6 |
| [Options repeat requires shared direction bits and reverses tie priority](x2/x2-shared-00ed33.md) | 33 | 5 | 2 |
| [Ordered sprite packing, C4 submission and conditional OAM staging](x2/x2-service-00d25a.md) | 332 | 32 | 39 |
| [Ordinary Buster separates visibility retirement from two contact exits](x2/x2-shared-018623.md) | 30 | 6 | 12 |
| [Ordinary READY updates, release and the isolated seed write](x2/x2-shared-0098b7.md) | 21 | 5 | 4 |
| [Ordinary Silk Shot, material-dependent dispatch and fragment lifetimes](x2/x2-pool-f90d-09.md) | 630 | 37 | 88 |
| [Ordinary Sonic Slicer history followers, pool $0B48 ID $02](x2/x2-pool-f9ea-02.md) | 475 | 29 | 29 |
| [Ordinary Strike Chain creates a five-pixel hook and changes the scheduler gate](x2/x2-shared-019858.md) | 42 | 8 | 15 |
| [Ostrich transfer and restart load the same base before selector two](x2/x2-shared-01cc88.md) | 177 | 13 | 9 |
| [Ostrich wall conversion, map changes and ramp contact](x2/x2-actor-52.md) | 398 | 34 | 40 |
| [Overdrive Ostrich acceleration clocks shared by Run and Hop](x2/x2-shared-08eb87.md) | 60 | 6 | 18 |
| [Overdrive Ostrich alternating hop and landing-before-brake order](x2/x2-shared-08ecd7.md) | 102 | 13 | 23 |
| [Overdrive Ostrich and the two extra stage 07 checkpoint selectors](x2/x2-additional-checkpoints-07.md) | 471 | 24 | 46 |
| [Overdrive Ostrich blade release, aiming and slot allocation](x2/x2-overdrive-ostrich.md) | 190 | 25 | 25 |
| [Overdrive Ostrich checks facing once, aims later and advances the landing pose immediately](x2/x2-shared-08eebd.md) | 45 | 8 | 11 |
| [Overdrive Ostrich damage, recoil and first defeat submission](x2/x2-shared-08e9e9.md) | 56 | 13 | 10 |
| [Overdrive Ostrich decision rows, forced volleys and retry limits](x2/x2-shared-08ea62.md) | 80 | 12 | 5 |
| [Overdrive Ostrich five-blade rise, column assignment, impact and reuse](x2/x2-shared-08fc4b.md) | 86 | 22 | 12 |
| [Overdrive Ostrich HP fill, both arena requests and player release](x2/x2-shared-08e8fe.md) | 52 | 14 | 5 |
| [Overdrive Ostrich jump, screen exit and deferred signal](x2/x2-shared-08f2c9.md) | 112 | 21 | 8 |
| [Overdrive Ostrich landing, turn, call and hold](x2/x2-shared-08e887.md) | 54 | 6 | 18 |
| [Overdrive Ostrich launch width, interrupted hop and first buster response](x2/x2-shared-08f644.md) | 102 | 15 | 24 |
| [Overdrive Ostrich lower-route background switch](x2/x2-event-0e.md) | 305 | 31 | 22 |
| [Overdrive Ostrich opening request and body readback](x2/x2-shared-08e78b.md) | 55 | 16 | 7 |
| [Overdrive Ostrich palette save, combat prepass and recoil exception](x2/x2-shared-08f477.md) | 72 | 22 | 5 |
| [Overdrive Ostrich recoil terrain gate, landing and volley transition](x2/x2-shared-08f01f.md) | 46 | 8 | 9 |
| [Overdrive Ostrich return runner and delayed player alignment](x2/x2-shared-08f0c3.md) | 62 | 17 | 6 |
| [Overdrive Ostrich run and hop contact, player carry and simultaneous shot](x2/x2-shared-08f66d.md) | 55 | 11 | 3 |
| [Overdrive Ostrich runner projection, crossing and three submissions](x2/x2-shared-08f152.md) | 147 | 21 | 15 |
| [Overdrive Ostrich running threshold and shared braking steps](x2/x2-shared-08ebfd.md) | 71 | 12 | 16 |
| [Overdrive Ostrich scale parameters and three-part Cx4 publication](x2/x2-shared-08f3ef.md) | 53 | 12 | 3 |
| [Overdrive Ostrich shard allocation and later action choice](x2/x2-shared-08f691.md) | 20 | 10 | 1 |
| [Overdrive Ostrich single blade steering, signed projection and retirement](x2/x2-shared-08fb12.md) | 147 | 29 | 22 |
| [Overdrive Ostrich single blade turn, release preparation and recovery](x2/x2-shared-08edde.md) | 60 | 9 | 15 |
| [Overdrive Ostrich type 1 children, two rise rates and a timed follower](x2/x2-pool-f653-24.md) | 313 | 23 | 39 |
| [Overdrive Rocket activation, boarding, flight and current-contact carry](x2/x2-shared-01cb41.md) | 161 | 17 | 29 |
| [Overdrive Rocket white transition, masked explosions and arena transfer](x2/x2-shared-01cc61.md) | 99 | 12 | 11 |
| [Packed weapon meter, icon sharing and zero-selection behavior](x2/x2-shared-00d5e3.md) | 137 | 8 | 5 |
| [Paired bouncing shots and delayed position readers](x2/x2-pool-f90d-0b.md) | 395 | 28 | 28 |
| [Palette crossings and ordered partial row updates](x2/x2-dynamic-trigger.md) | 170 | 19 | 20 |
| [Palette descriptor copying and caller status](x2/x2-service-018011.md) | 257 | 21 | 57 |
| [Pararoid body reacquires its own hitbox and saved HP on action $0E](x2/x2-shared-01c918.md) | 24 | 10 | 11 |
| [Pararoid center armor, lethal signal and one-visit pose delay](x2/x2-shared-0489e9.md) | 94 | 17 | 25 |
| [Pararoid chassis fall posts the body request before 128 more motion updates](x2/x2-shared-048994.md) | 33 | 8 | 8 |
| [Pararoid exit flight, two range checks and retry timing](x2/x2-shared-01c55b.md) | 90 | 10 | 12 |
| [Pararoid marker-gated ascent, landing direction and animation clocks](x2/x2-shared-01c745.md) | 107 | 11 | 16 |
| [Pararoid R-5 capture, input edges and detached wall recovery](x2/x2-actor-pararoid-r5.md) | 622 | 28 | 37 |
| [Pararoid R5 contact-only terrain entry and stationary bypass](x2/x2-shared-08cd4d.md) | 33 | 4 | 3 |
| [Pararoid S-38 action bands, jump preparation and field timing](x2/x2-shared-048607.md) | 169 | 13 | 34 |
| [Pararoid S-38 airborne body kill and final queue lifetime](x2/x2-shared-01c7ef.md) | 113 | 8 | 9 |
| [Pararoid S-38 center from thirty HP through Buster slot reuse](x2/x2-shared-08b7a1.md) | 62 | 5 | 3 |
| [Pararoid S-38 central tube change before the first flight](x2/x2-shared-01c87a.md) | 140 | 7 | 17 |
| [Pararoid S-38 chassis activation and emergence in both rooms](x2/x2-shared-048516.md) | 83 | 10 | 12 |
| [Pararoid S-38 chassis attachment and delayed pose selection](x2/x2-shared-01c666.md) | 79 | 10 | 16 |
| [Pararoid S-38 chassis components, delayed poses and staged detachment](x2/x2-actor-15.md) | 982 | 37 | 105 |
| [Pararoid S-38 component cleanup and 16-word staging call](x2/x2-shared-01ca3a.md) | 46 | 6 | 3 |
| [Pararoid S-38 defeat pose, clock parity and terminal queue exclusion](x2/x2-shared-01c350.md) | 76 | 9 | 9 |
| [Pararoid S-38 delayed contact pieces, facing and range checks](x2/x2-shared-048e02.md) | 218 | 8 | 25 |
| [Pararoid S-38 exit debris and the descent delay draw](x2/x2-shared-01c9d9.md) | 66 | 9 | 16 |
| [Pararoid S-38 falling pieces and the last center submissions](x2/x2-shared-048f7b.md) | 132 | 8 | 22 |
| [Pararoid S-38 final item, bounds release and 180-visit defeat clock](x2/x2-shared-01c9b1.md) | 22 | 8 | 5 |
| [Pararoid S-38 landing priority and long-jump limb release](x2/x2-shared-0487f8.md) | 62 | 6 | 19 |
| [Pararoid S-38 last body blast and independent effect lifetime](x2/x2-shared-08e0c9.md) | 91 | 7 | 11 |
| [Pararoid S-38 live gate and ordered detachment requests](x2/x2-shared-0485de.md) | 137 | 5 | 11 |
| [Pararoid S-38 lower receiver and ordered component allocation](x2/x2-shared-0484a8.md) | 202 | 7 | 23 |
| [Pararoid S-38 magnetic field, chassis jumps and scrap launch](x2/x2-actor-pararoid-s38.md) | 897 | 26 | 66 |
| [Pararoid S-38 one-update reflection during dismantling and the free-body hit](x2/x2-shared-01c6d9.md) | 86 | 7 | 9 |
| [Pararoid S-38 ordinary Buster center and competing reflectors](x2/x2-shared-048a58.md) | 136 | 7 | 9 |
| [Pararoid S-38 paired emitters and transient type $16](x2/x2-pool-f653-16.md) | 353 | 24 | 29 |
| [Pararoid S-38 pulse gates, transformation, flight and off-center landing](x2/x2-shared-01c8b7.md) | 94 | 10 | 25 |
| [Pararoid S-38 release shot from a continuous charge](x2/x2-shared-08bc92.md) | 167 | 7 | 6 |
| [Pararoid S-38 tube queue and scroll limits](x2/x2-shared-2aa8f2.md) | 155 | 6 | 5 |
| [Pararoid subtype six follows the chassis then plays a separate one-shot animation](x2/x2-shared-048ad7.md) | 42 | 10 | 10 |
| [Pararoid V-1 flight carry and lethal drop selection](x2/x2-actor-pararoid-v1.md) | 340 | 28 | 39 |
| [Patterned VRAM rows and the 2848-word zero tail](x2/x2-shared-0782c3.md) | 33 | 3 | 2 |
| [Pause close dispatch and the two mapped input samples](x2/x2-pause-return.md) | 258 | 18 | 14 |
| [Pause close restores the window, reloads the foreground and waits on three bytes](x2/x2-shared-00c46e.md) | 91 | 8 | 19 |
| [Pause health updates and the shared transfer queue](x2/x2-shared-00ca79.md) | 337 | 19 | 19 |
| [Pause opening, cursor routing and deferred equipment changes](x2/x2-pause-open.md) | 565 | 31 | 41 |
| [Pause request pair, preserving close call and interrupt gates](x2/x2-shared-0084e3.md) | 57 | 8 | 6 |
| [Pause reserve label queue and cursor transitions](x2/x2-shared-00c96c.md) | 707 | 30 | 37 |
| [Pause workspace, recovered parts and armor mask order](x2/x2-shared-00c4ec.md) | 432 | 26 | 51 |
| [Pickup contact boxes before and after Strike Chain attachment](x2/x2-shared-01d3ed.md) | 568 | 16 | 38 |
| [Placed and dropped extra lives](x2/x2-pool-f59a-04.md) | 226 | 20 | 26 |
| [Playback admission, packed controller words and the shared return](x2/x2-shared-008fdb.md) | 129 | 22 | 20 |
| [Playback equipment header and two bank-relative clears](x2/x2-shared-00e4d5.md) | 68 | 14 | 1 |
| [Playback pause sign branch and post-restoration ramp](x2/x2-shared-008fee.md) | 10 | 3 | 2 |
| [Playback READY slot, suppression and phase release on visit 164](x2/x2-shared-008ef9.md) | 55 | 12 | 8 |
| [Player action $16 selects a capture pose while retaining both velocity words](x2/x2-shared-08a726.md) | 6 | 1 | 2 |
| [Player contact damage, body armor and Giga Crush charge](x2/x2-body-giga-crush.md) | 103 | 18 | 7 |
| [Player dispatch, walk startup and ground speed selection](x2/x2-player-states.md) | 373 | 24 | 61 |
| [Player effect $04 from the action-four weapon branch](x2/x2-pool-f9ea-04.md) | 430 | 33 | 34 |
| [Player health records, capacity clamp and shared reservation](x2/x2-shared-00d4bb.md) | 144 | 9 | 6 |
| [Player pose cache and conditional queue call](x2/x2-shared-08949c.md) | 10 | 4 | 1 |
| [Player release requests and Flame Stag impact ordering](x2/x2-service-08dc3c.md) | 385 | 19 | 31 |
| [Player shot admission, special-weapon charge release and energy debit](x2/x2-weapon-slots.md) | 375 | 37 | 15 |
| [Player slope drift, lock and fractional carry](x2/x2-shared-089481.md) | 42 | 11 | 4 |
| [Player vertical integration, two ladder gates and the $41 exit request](x2/x2-shared-08c615.md) | 129 | 18 | 28 |
| [Player wait integrates before the terminal clamp and defers loss of support](x2/x2-shared-08a76e.md) | 24 | 6 | 3 |
| [Player-linked effect $0B, ground and air dash sparks in the small-slot pool](x2/x2-pool-f653-0b.md) | 250 | 25 | 22 |
| [Player-state bursts into type 1 $0E with increasing turn intervals](x2/x2-pool-f653-0e.md) | 356 | 27 | 35 |
| [Pool $F9EA ID $06, free motion and paired followers of weapon $0E](x2/x2-pool-f9ea-06.md) | 355 | 26 | 30 |
| [Pose upload requests and the eight-byte VRAM queue](x2/x2-service-08c9b8.md) | 99 | 20 | 8 |
| [Preparing two indirect HDMA pages and waiting for role zero](x2/x2-shared-00a6ed.md) | 108 | 22 | 22 |
| [Presentation palette clear and the later replacement transfer](x2/x2-shared-018115.md) | 22 | 3 | 3 |
| [Projectile $0F from the stage 04 paired actor chain](x2/x2-pool-fa37-0f.md) | 592 | 29 | 84 |
| [Projectile $2E, five selector paths and the type 3 $68 replacement](x2/x2-pool-fa37-2e.md) | 807 | 35 | 86 |
| [Projectile $2F from stage 05 actor $67, paired spawners and completion signals](x2/x2-pool-fa37-2f.md) | 539 | 34 | 127 |
| [Projectile pool ID $10 and its eight subtype offsets](x2/x2-pool-fa37-10.md) | 1165 | 28 | 61 |
| [Purple Buster satellite history, pooled readers and delayed retirement](x2/x2-pool-f9ea-05.md) | 500 | 33 | 70 |
| [Quarter-health pose offset and recovery edge](x2/x2-shared-08bfad.md) | 20 | 5 | 1 |
| [Rabbit Ride Armor active loop, hit response and delayed bounds](x2/x2-shared-03807a.md) | 165 | 22 | 20 |
| [Rabbit Ride Armor attack collision and the $19 to $1A weapon change](x2/x2-pool-f90d-19.md) | 479 | 25 | 55 |
| [Rabbit Ride Armor boarding, exit, free fall and finite hover](x2/x2-shared-038128.md) | 321 | 26 | 35 |
| [Rabbit Ride Armor charge latch and the two charged release routes](x2/x2-shared-038634.md) | 134 | 9 | 39 |
| [Rabbit Ride Armor dash arbitration, continuation and dash punch](x2/x2-shared-0383c9.md) | 219 | 13 | 31 |
| [Rabbit Ride Armor source retention rectangle](x2/x2-shared-038ab1.md) | 20 | 4 | 2 |
| [Rabbit Ride Armor terminal flashes, forced ejection and retirement](x2/x2-shared-03899a.md) | 59 | 12 | 7 |
| [Rabbit Ride Armor walking, jump priority and ordinary armor strikes](x2/x2-shared-03818f.md) | 248 | 11 | 54 |
| [Raider Killer introduction and scanner fragment handshake](x2/x2-actor-43.md) | 590 | 35 | 88 |
| [Raider Killer projectiles, their four variants and the scanner counter](x2/x2-pool-fa37-15.md) | 789 | 34 | 125 |
| [Raider Killer room lock and scanner-dependent attacks](x2/x2-actor-33.md) | 1044 | 33 | 95 |
| [Refleczer beam allocation, reflection and trail ownership](x2/x2-actor-refleczer.md) | 338 | 19 | 34 |
| [Refleczer destruction selects type-one ID $37 before the shared allocator](x2/x2-shared-02c11b.md) | 31 | 8 | 3 |
| [Rematch pad overlay follows current integer player position until the negative marker](x2/x2-shared-03ec5e.md) | 26 | 7 | 5 |
| [Request and position draws for the auxiliary boss effect](x2/x2-shared-15f9d3.md) | 49 | 10 | 7 |
| [Request selection, transfer cursor and port acknowledgement](x2/x2-service-008457.md) | 156 | 14 | 10 |
| [Reset, interrupt relocation and task startup](x2/x2-boot-scheduler.md) | 270 | 24 | 24 |
| [Restoring the default IRQ target after two opening phases or a skip](x2/x2-shared-00885b.md) | 143 | 15 | 21 |
| [Reverse word fill and a twelve-by-twelve numbered region in WRAM](x2/x2-shared-00a151.md) | 38 | 5 | 3 |
| [Ride Chaser ascent, landing lag and direction-sensitive turn braking](x2/x2-shared-02a1a4.md) | 36 | 6 | 7 |
| [Ride Chaser post-action terrain pass, rider synchronization and blink gates](x2/x2-shared-02a0b1.md) | 84 | 19 | 10 |
| [Rideroid G approach, competing claims and the last boarding step](x2/x2-shared-0398e9.md) | 69 | 10 | 20 |
| [Rideroid G armor arbitration and mounted recoil](x2/x2-actor-rideroid-g.md) | 450 | 28 | 22 |
| [Rideroid G dash, shared punch deadline and braking](x2/x2-shared-039b20.md) | 80 | 9 | 22 |
| [Rideroid G fist contact descriptors, equality edges and body restoration](x2/x2-shared-039d5c.md) | 39 | 4 | 10 |
| [Rideroid G jump, air punch continuation and landing requests](x2/x2-shared-039ac1.md) | 113 | 8 | 27 |
| [Rideroid G pilot projectile $21, release, visibility and player contact](x2/x2-pool-fa37-21.md) | 383 | 27 | 44 |
| [Rideroid G walk priorities and simultaneous shot and wall](x2/x2-shared-039a1c.md) | 89 | 12 | 14 |
| [Rightod attachment and lightning selection](x2/x2-actor-rightod.md) | 623 | 41 | 50 |
| [Rightod hunting timer, direction words and weather transitions](x2/x2-shared-02c289.md) | 173 | 14 | 37 |
| [Rising effect shared by dash and actor emitters](x2/x2-pool-f653-31.md) | 332 | 18 | 17 |
| [Road Rider and vehicle crest launch before ground integration](x2/x2-shared-02a381.md) | 72 | 11 | 15 |
| [Road Rider attachment and bouncing projectile](x2/x2-actor-road-rider.md) | 569 | 35 | 42 |
| [Road Rider correction when the player is on the opposite side](x2/x2-shared-02aa45.md) | 23 | 4 | 1 |
| [Road Rider grade changes reload a fixed body selector](x2/x2-shared-02aa17.md) | 12 | 3 | 4 |
| [Roaming Agile arrival, the seen bit and the thirty-third HP check](x2/x2-shared-04b8a8.md) | 52 | 7 | 19 |
| [Roaming Agile damage, award write and two routes to the farewell](x2/x2-shared-04b91b.md) | 82 | 15 | 27 |
| [Roaming Agile dash, two contact origins and the temporary row-zero receiver](x2/x2-shared-04b996.md) | 47 | 10 | 11 |
| [Roaming Agile decision bands, turn and wait actions](x2/x2-shared-04b968.md) | 90 | 11 | 20 |
| [Roaming Agile rise, landing latency and projectile timing in scheduler order](x2/x2-shared-04ba0b.md) | 29 | 6 | 9 |
| [Roaming X-Hunter selection, child allocation and shared room setup](x2/x2-fortress-boss.md) | 280 | 22 | 28 |
| [Sabottein growth, collision and delayed population release](x2/x2-actor-sabottein.md) | 474 | 26 | 31 |
| [Saturating per-channel palette addition and subtraction](x2/x2-shared-009545.md) | 77 | 7 | 8 |
| [Saved firing pose, initial muzzle position and X-only buster tracking](x2/x2-service-01892b.md) | 217 | 19 | 21 |
| [Saving and restoring a VRAM window through DMA channel zero](x2/x2-shared-00cb05.md) | 55 | 4 | 6 |
| [Scene follower linked 28 pixels above its parent](x2/x2-pool-f653-15.md) | 293 | 15 | 27 |
| [Scene transition HDMA reset and mask publication order](x2/x2-shared-0087fc.md) | 532 | 18 | 108 |
| [Scrambler admission, rotor release and Crystal Hunter reflection](x2/x2-actor-scrambler.md) | 839 | 46 | 52 |
| [Scriver type 3 ID $09, variant dispatch, drill and hop lifecycle](x2/x2-actor-09.md) | 490 | 28 | 31 |
| [Sea Canthller bubble launch, velocity capture and expanded contact](x2/x2-pool-fa37-12.md) | 699 | 23 | 42 |
| [Sea Canthller exit selects four weapon-energy drops before the final signal](x2/x2-shared-07dc0b.md) | 96 | 10 | 10 |
| [Sea Canthller gate timing and stage 03 foreground writes](x2/x2-sea-canthller.md) | 266 | 31 | 13 |
| [Sea Canthller narrow hit, second reversal and body release](x2/x2-shared-039331.md) | 49 | 11 | 3 |
| [Sea Canthller next magnitude before the current motion step](x2/x2-shared-07db87.md) | 40 | 5 | 1 |
| [Sea Canthller part allocation, breakage and drifting debris](x2/x2-actor-sea-canthller.md) | 505 | 20 | 20 |
| [Sea Canthller projectile $13 initial turn, periodic steering and deferred removal](x2/x2-pool-fa37-13.md) | 469 | 40 | 33 |
| [Sea Canthller searchlight dispatch, exclusion boxes and rearming](x2/x2-shared-0391b2.md) | 106 | 14 | 11 |
| [Sea Canthller wide sweep, camera-gated acquisition and Cx4 aim inputs](x2/x2-shared-03924f.md) | 103 | 17 | 5 |
| [Searchlight C4 edge requests and alternating HDMA buffers](x2/x2-shared-039671.md) | 174 | 9 | 13 |
| [Searchlight shutdown, mask restoration and inactive refresh](x2/x2-shared-03963f.md) | 47 | 8 | 4 |
| [Secondary mode eight uploads sixteen saved rows while maintaining a live camera](x2/x2-shared-00e05f.md) | 49 | 7 | 15 |
| [Selector $44 in the $F653 directory, player action $64 and the linked follower](x2/x2-pool-f653-44.md) | 233 | 22 | 31 |
| [Semi-charged Buster retains its preparation hitbox for the transition update](x2/x2-shared-01865d.md) | 112 | 11 | 33 |
| [Serges floor hazard and five-position reservation mask](x2/x2-pool-fa37-25.md) | 855 | 29 | 100 |
| [Serges introduction projectile, camera checks and meter charge](x2/x2-pool-fa37-27.md) | 868 | 30 | 90 |
| [Serges platform, paired end contacts and rider correction](x2/x2-shared-299ee7.md) | 78 | 8 | 21 |
| [Serges projectile $26 in the $1318 pool, shot cadence and camera retirement](x2/x2-pool-fa37-26.md) | 633 | 40 | 65 |
| [Serges role four, two owners and a timed receiver](x2/x2-shared-299f81.md) | 50 | 7 | 7 |
| [Serges Tank body, four guns and linked parts](x2/x2-actor-61.md) | 594 | 35 | 32 |
| [Serges, entering combat and the mapped input wait](x2/x2-shared-299c62.md) | 18 | 4 | 2 |
| [Serges, three projection phases before a projectile attempt](x2/x2-shared-29a0e3.md) | 41 | 6 | 2 |
| [Shared Cx4 checks six and seven, full-span comparison and signature](x2/x2-shared-13f9ef.md) | 43 | 4 | 10 |
| [Shoryuken directional prefix, expiry and action acceptance](x2/x2-shared-08c52e.md) | 65 | 8 | 7 |
| [Shoryuken weapon $04 and independently scheduled trail $09](x2/x2-pool-f90d-04.md) | 694 | 29 | 62 |
| [Shot admission and fixed firing poses by player state](x2/x2-service-08b79a.md) | 239 | 28 | 19 |
| [Shot-pose expiry, animation phase and ladder movement](x2/x2-service-08b957.md) | 224 | 17 | 20 |
| [Shoulder selection • conditional charge reset and shared palette copies](x2/x2-shared-08bf56.md) | 25 | 9 | 3 |
| [Side material dispatch and the nonblocking stop result](x2/x2-service-08ceb5.md) | 107 | 18 | 69 |
| [Sigma Virus activation ramp, receiver release and first action](x2/x2-shared-2ad1ed.md) | 53 | 8 | 5 |
| [Sigma Virus admission, forced player walk and delayed gate](x2/x2-shared-2ad101.md) | 19 | 6 | 3 |
| [Sigma Virus BG3 mask, scroll window and hidden intervals](x2/x2-shared-2add04.md) | 188 | 17 | 28 |
| [Sigma Virus color shadows, HDMA preparation and alternate windows](x2/x2-shared-2ada86.md) | 66 | 9 | 5 |
| [Sigma Virus defeat, nonzero palette gate and final progression handoff](x2/x2-shared-2ad674.md) | 168 | 15 | 28 |
| [Sigma Virus hit response, temporary damage row and mosaic clock](x2/x2-shared-2adcb8.md) | 110 | 14 | 8 |
| [Sigma Virus owns projectile ID $2D as a moving contact column](x2/x2-pool-fa37-2d.md) | 690 | 21 | 38 |
| [Sigma Virus post-command coordinate additions and paired launch](x2/x2-shared-2adbd3.md) | 11 | 6 | 2 |
| [Sigma Virus three-channel return to phase zero](x2/x2-shared-2ada71.md) | 612 | 13 | 65 |
| [Single-cell breakable and its four debris requests](x2/x2-actor-64.md) | 451 | 33 | 26 |
| [Six acceleration variants share signed two-axis displacement](x2/x2-service-00d98d.md) | 250 | 12 | 17 |
| [Six shared projectile forms and the alternating four-way split](x2/x2-pool-fa37-2b.md) | 829 | 35 | 116 |
| [Six-way type 1 controller with paired crossing and delayed bursts](x2/x2-pool-f653-14.md) | 649 | 27 | 52 |
| [Sixteen brightness writes precede a fixed color from the saved stage](x2/x2-shared-00a8e8.md) | 61 | 8 | 2 |
| [Sixteen stage-end display slots and the shared selector override](x2/x2-shared-00f418.md) | 74 | 11 | 3 |
| [Sky Farmer rotor damage and falling body](x2/x2-actor-sky-farmer.md) | 404 | 23 | 26 |
| [Slidame body ownership and the two attachment paths](x2/x2-actor-slidame.md) | 1191 | 31 | 63 |
| [Slidame ladder approaches before and after the foreground closes](x2/x2-shared-08b334.md) | 89 | 10 | 11 |
| [Slidame moving field contacts and side handshakes](x2/x2-pool-f59a-03.md) | 401 | 26 | 36 |
| [Slidame pinch after a fresh ground Jump](x2/x2-shared-01adea.md) | 111 | 8 | 13 |
| [Slidame prior field range changes the lethal ladder visit](x2/x2-shared-01d784.md) | 45 | 3 | 7 |
| [Slope bases, nested floor sampling and half-pixel motion](x2/x2-shared-08d432.md) | 98 | 12 | 10 |
| [Slot $40 brightness request, two-visit ramp and completion polls](x2/x2-shared-008641.md) | 375 | 28 | 73 |
| [Small $0C water splashes, rising bubbles and allocation cadence](x2/x2-pool-f653-0c.md) | 593 | 27 | 43 |
| [Sole Solar rider motion, linked slots and attack phases](x2/x2-actor-sole-solar.md) | 1002 | 31 | 54 |
| [Solid actor push, floor squeeze and platform carry](x2/x2-service-08cc7f.md) | 140 | 21 | 3 |
| [Spare lives, heart grants and death recovery](x2/x2-life-cycle.md) | 538 | 27 | 40 |
| [Spatial request entry and signed horizontal displacement](x2/x2-service-00851e.md) | 49 | 7 | 3 |
| [Speed Burner charged displacement and preemption](x2/x2-speed-burner.md) | 228 | 20 | 22 |
| [Speed Burner shot $0E, ground child and underwater alias $23](x2/x2-pool-f90d-0e.md) | 594 | 25 | 40 |
| [Spin Wheel $0A saves its movement state across impacts and links to a dust slot](x2/x2-pool-f90d-0a.md) | 766 | 42 | 57 |
| [Spin Wheel dust allocation, commands and release](x2/x2-pool-f9ea-07.md) | 661 | 22 | 55 |
| [Spin Wheel ground probes and the reference height at a ledge](x2/x2-spin-wheel.md) | 408 | 27 | 30 |
| [Stage $02 weather mode eight, linked movement helper and horizontal player displacement](x2/x2-pool-fa37-19.md) | 550 | 36 | 52 |
| [Stage $03 camera convergence and ID $36 handoff](x2/x2-pool-f653-36.md) | 300 | 21 | 18 |
| [Stage $05 falling map blocks, type 3 ID $41 and type 0 owner $15](x2/x2-actor-41.md) | 413 | 30 | 23 |
| [Stage $07 large drillable receiver, ID $66, and its type 1 children](x2/x2-actor-66.md) | 349 | 33 | 35 |
| [Stage 00 player landing and delayed stage-effect release](x2/x2-pool-f653-0a.md) | 423 | 30 | 45 |
| [Stage 02 weather queue, duplicate control and player displacement](x2/x2-pool-f653-19.md) | 958 | 32 | 87 |
| [Stage 03 checkpoint 4 from actor admission to the player completion signal](x2/x2-shared-2af1cf.md) | 37 | 9 | 16 |
| [Stage 03 paired overlap gates and three-step map changes](x2/x2-pool-f59a-0f.md) | 271 | 17 | 22 |
| [Stage 03 scene loads for checkpoint records 4 and 5](x2/x2-additional-checkpoints-03.md) | 487 | 25 | 50 |
| [Stage 03 waterline descent and camera hold](x2/x2-pool-f59a-10.md) | 240 | 19 | 23 |
| [Stage 03/5 fixed-color sweep and paired actor requests](x2/x2-shared-00a409.md) | 103 | 8 | 13 |
| [Stage 03/5 HDMA producers and the nine-byte overlap with the command ring](x2/x2-shared-15f95a.md) | 63 | 10 | 22 |
| [Stage 03/5 role eight, timer groups and a repeating palette sweep](x2/x2-shared-2ffa80.md) | 53 | 6 | 9 |
| [Stage 03/5 role ten, eight short palette updates independent of the exit signal](x2/x2-shared-2ffaf6.md) | 28 | 4 | 4 |
| [Stage 04 moving hazard and paired command receiver](x2/x2-actor-31.md) | 424 | 24 | 69 |
| [Stage 04 rising hazard, camera control and linked children](x2/x2-actor-2e.md) | 673 | 31 | 48 |
| [Stage 04 type 0 selector $12 platform, rider transfer and timed descent](x2/x2-pool-f59a-12.md) | 261 | 38 | 30 |
| [Stage 05 completion count and ordered slot requests](x2/x2-pool-f59a-18.md) | 250 | 18 | 16 |
| [Stage 05 floor-block bursts and missed allocations](x2/x2-pool-f653-3c.md) | 201 | 19 | 14 |
| [Stage 05 scanner chain and capture count](x2/x2-actor-3d.md) | 601 | 32 | 58 |
| [Stage 05 scripted checkpoint selection](x2/x2-additional-checkpoints-05.md) | 595 | 28 | 60 |
| [Stage 05/7 role six, 61-visit shake cadence](x2/x2-shared-2ffa40.md) | 29 | 6 | 4 |
| [Stage 05/7 role two uses three position requests before one spatial request](x2/x2-shared-2ff991.md) | 66 | 12 | 12 |
| [Stage 05/7 role zero, three flashes per exit poll](x2/x2-shared-2ff91b.md) | 52 | 8 | 4 |
| [Stage 06 fixed-color cycle and duplicate suppression](x2/x2-pool-f653-27.md) | 189 | 14 | 14 |
| [Stage 07 alternating scroll bands](x2/x2-pool-f653-28.md) | 196 | 16 | 13 |
| [Stage 07 checkpoint 4 • action $64 window, message gates and exit](x2/x2-shared-08ab24.md) | 82 | 15 | 11 |
| [Stage 07 overlay admission, scroll and retirement](x2/x2-pool-f653-32.md) | 197 | 24 | 11 |
| [Stage 07 scene scroll bands and duplicate admission](x2/x2-pool-f653-2f.md) | 167 | 11 | 10 |
| [Stage 07 segmented surface and contact checks](x2/x2-actor-48.md) | 475 | 26 | 29 |
| [Stage 07 vehicle placement and boarding](x2/x2-pool-f653-35.md) | 237 | 17 | 23 |
| [Stage 07 vertical BG2 switch and two-page rise](x2/x2-event-0f.md) | 219 | 26 | 22 |
| [Stage 12 transport pads and rematch checkpoints](x2/x2-additional-checkpoints-12.md) | 574 | 34 | 43 |
| [Stage five checkpoint seven replaces the running action before its local stop](x2/x2-shared-08b522.md) | 56 | 13 | 10 |
| [Stage presentation countdown and three fixed-color shadow writes](x2/x2-shared-018139.md) | 659 | 41 | 86 |
| [Stage Select conditionally appends two base and three independent template groups](x2/x2-shared-00bd62.md) | 52 | 7 | 11 |
| [Stage Select cursor, map movement and stage handoff](x2/x2-stage-select.md) | 406 | 21 | 19 |
| [Stage Select map, five palette bands and repeated endpoint transfers](x2/x2-shared-2aaefa.md) | 28 | 4 | 6 |
| [Stage Select prepares eight lists and initializes three Hunter records](x2/x2-shared-00bc9c.md) | 83 | 6 | 29 |
| [Stage Select preview motion, cursor changes and three-part projection](x2/x2-shared-2aaf38.md) | 320 | 21 | 42 |
| [Stage Select raises brightness after the marker call and resets a separate page](x2/x2-shared-00bdfd.md) | 35 | 5 | 3 |
| [Stage Select return, confirmation and replay routing](x2/x2-stage-route.md) | 448 | 30 | 31 |
| [Stage Select short transfers copy literal bytes using a masked selector](x2/x2-shared-2aad17.md) | 41 | 5 | 10 |
| [Stage Select, eight dynamic type 1 ID $25 markers](x2/x2-pool-f653-25.md) | 266 | 25 | 36 |
| [Stage selection, X-Hunter rotation and room admission](x2/x2-hunter-rotation.md) | 275 | 12 | 17 |
| [Stage seven point four resumes into a second display setup](x2/x2-shared-00a58e.md) | 77 | 10 | 21 |
| [Stage-dependent setup lists and the unconditional final yield](x2/x2-shared-009d98.md) | 31 | 6 | 11 |
| [Stage-end display inputs and sixteen presentation cells](x2/x2-shared-00f013.md) | 240 | 10 | 2 |
| [Staging worker, history copies and scheduling checkpoints](x2/x2-resource-worker.md) | 124 | 15 | 9 |
| [Startup region test and the two reads of the cold-start marker](x2/x2-shared-0081df.md) | 30 | 3 | 12 |
| [Strike Chain damage rows, repeated contact and a surviving target](x2/x2-shared-08db02.md) | 164 | 12 | 18 |
| [Strike Chain extension, pickups and return crossing](x2/x2-strike-chain.md) | 392 | 24 | 27 |
| [Strike Chain facing, gun alignment and release](x2/x2-service-019bcf.md) | 242 | 25 | 27 |
| [Strike Chain on the Counter Hunter I wall and both carrier mounts](x2/x2-shared-07df4f.md) | 155 | 9 | 19 |
| [Strike Chain pressed-bit injection before command processing](x2/x2-shared-08c43e.md) | 11 | 4 | 1 |
| [Strike Chain restores the phase after dispatch and only offset six requests a drop](x2/x2-shared-01a874.md) | 43 | 6 | 9 |
| [Strike Chain rope coordinates and link lifetime](x2/x2-service-019abf.md) | 195 | 19 | 18 |
| [Sub-tank constructor at drop index six with zero weight](x2/x2-shared-08e07f.md) | 30 | 6 | 10 |
| [Sub-tank descriptor selected after every outer phase](x2/x2-shared-01dc7e.md) | 51 | 7 | 11 |
| [Sub-tank ownership, full-HP drops and pause transfer](x2/x2-sub-tanks.md) | 410 | 27 | 20 |
| [Targeting Scanner assembly and dispersal through type 0 ID $14](x2/x2-pool-f59a-14.md) | 763 | 28 | 60 |
| [Terrain material probes and the two-pass scene loader](x2/x2-service-08cb60.md) | 272 | 24 | 21 |
| [The optional weapon scene emits armor records in native bit order](x2/x2-shared-00a896.md) | 64 | 11 | 3 |
| [The Rabbit rider initializes the selected pose and advances it on the same pass](x2/x2-shared-08b3a4.md) | 11 | 4 | 2 |
| [The seven-step scene palette signals completion only on the seventh copy](x2/x2-shared-2ffd1d.md) | 35 | 5 | 1 |
| [The title-grid cursor advances even when feedback hides its submission](x2/x2-shared-018256.md) | 83 | 8 | 5 |
| [The title-grid feedback record changes pose and position](x2/x2-shared-00f4f5.md) | 38 | 6 | 3 |
| [Three direct HDMA tables for the point-five opening scene](x2/x2-shared-008a8d.md) | 77 | 8 | 3 |
| [Three fixed launch slots use a pre-motion removal test](x2/x2-shared-2ffcb8.md) | 45 | 6 | 5 |
| [Three menu clear ranges and the forced return data bank](x2/x2-shared-0092f2.md) | 35 | 3 | 3 |
| [Three palette pulses and the two distinct WRAM snapshots](x2/x2-shared-0095fa.md) | 60 | 7 | 6 |
| [Three X-Hunter attribute clocks and expiry values](x2/x2-shared-04bcd1.md) | 30 | 6 | 3 |
| [Tiranos patrol, timed spawns and projectile ownership](x2/x2-actor-tiranos.md) | 1058 | 70 | 68 |
| [Title grid dispatch separates active presentation from the last yield](x2/x2-shared-00edd8.md) | 66 | 7 | 26 |
| [Tracked health updates, partial segments and the common return](x2/x2-shared-00d7e6.md) | 147 | 8 | 6 |
| [Transition register reset, shadow state and the shorter death path](x2/x2-shared-00859d.md) | 623 | 30 | 127 |
| [Transition requests at $00:84EF and their caller arguments](x2/x2-shared-0084ef.md) | 337 | 14 | 34 |
| [Tubamail S release, slot accounting and child retirement](x2/x2-actor-tubamail-s.md) | 614 | 31 | 33 |
| [Turn on the grounded stored-shot handoff and preserve phase on interruption](x2/x2-shared-08a7cf.md) | 82 | 10 | 23 |
| [Two alternating effect regions at Sigma Virus defeat](x2/x2-shared-2ad8eb.md) | 54 | 10 | 6 |
| [Two entry points for 32-way aim and three uses of a supplied target](x2/x2-shared-08dd85.md) | 346 | 28 | 40 |
| [Two followers track the same actor but draw on different visits](x2/x2-shared-2ffc72.md) | 39 | 6 | 6 |
| [Two recovery items, launch, post-motion clamp and animation on a miss](x2/x2-shared-01d205.md) | 98 | 9 | 20 |
| [Two setup destinations and the delayed display-control write](x2/x2-shared-0087af.md) | 242 | 13 | 42 |
| [Two short-lived effects and a thirty-visit wait before the weapon demonstration](x2/x2-shared-00aa16.md) | 56 | 9 | 7 |
| [Two-byte command ring and NMI acknowledgement gate](x2/x2-service-008549.md) | 85 | 12 | 8 |
| [Type $10 action $1C checks lifetime before moving and display afterwards](x2/x2-shared-03ec7c.md) | 8 | 6 | 6 |
| [Type $10 offset $16 follows a record through a stored low-memory pointer](x2/x2-shared-03ec25.md) | 27 | 6 | 6 |
| [Type $6B palette lookup and shared descending word copy](x2/x2-shared-2ffd7a.md) | 45 | 6 | 4 |
| [Type $6B role $0C, paired red additions and release](x2/x2-shared-2ffb34.md) | 42 | 8 | 6 |
| [Type 0 $15 and the stage $05 falling column controller](x2/x2-pool-f59a-15.md) | 374 | 26 | 21 |
| [Type 0 ID $0A and the stage 02 lightning chain](x2/x2-pool-f59a-0a.md) | 324 | 28 | 46 |
| [Type 0 ID $19, one-pixel vertical camera step](x2/x2-pool-f59a-19.md) | 172 | 14 | 13 |
| [Type 1 $1D and the CF-0 completion signal](x2/x2-pool-f653-1d.md) | 268 | 21 | 31 |
| [Type 1 $33 activation windows, duplicate suppression and program clocks](x2/x2-pool-f653-33.md) | 263 | 20 | 33 |
| [Type 1 $3F and its seven dynamic subtypes](x2/x2-pool-f653-3f.md) | 385 | 22 | 40 |
| [Type 1 ID $02, shared short-lived effects and the body explosion](x2/x2-pool-f653-02.md) | 280 | 19 | 17 |
| [Type 1 ID $06 returns immediately in both object passes](x2/x2-pool-f653-06.md) | 344 | 16 | 20 |
| [Type 1 ID $09 stationary and decelerating effects](x2/x2-pool-f653-09.md) | 237 | 23 | 32 |
| [Type 1 ID $11, three random draws and two camera windows](x2/x2-pool-f653-11.md) | 233 | 23 | 15 |
| [Type 1 ID $1A movement under the stage 01 magnetic field](x2/x2-pool-f653-1a.md) | 495 | 28 | 56 |
| [Type 1 ID $29 randomized horizontal offset and marker-limited drift](x2/x2-pool-f653-29.md) | 231 | 20 | 16 |
| [Type 1 selector $18 watches the player and samples collision code $0E](x2/x2-pool-f653-18.md) | 423 | 31 | 32 |
| [Type 2 camera admission, slot dispatch and retirement](x2/x2-event-dispatch.md) | 377 | 25 | 49 |
| [Type 3 actor $01 and its linked segments](x2/x2-actor-01.md) | 357 | 25 | 31 |
| [Type 3 actor $0F player displacement, channel response and two launch profiles](x2/x2-actor-0f.md) | 401 | 33 | 41 |
| [Type 3 defaults, resource lookup and slot reuse](x2/x2-service-00da22.md) | 391 | 40 | 24 |
| [Type one $3A effects produced by body $4C and its projectile $24](x2/x2-pool-f653-3a.md) | 633 | 18 | 52 |
| [Unchanged cursor redraws assigned controls but the final row can simply wait](x2/x2-shared-00ebf7.md) | 15 | 3 | 13 |
| [Unplaced BG2 controller with two rising pages](x2/x2-event-0d.md) | 307 | 28 | 23 |
| [Unplaced camera lock with overlapping call targets](x2/x2-event-0a.md) | 55 | 11 | 11 |
| [Unplaced crossing controller and directional actions](x2/x2-event-04.md) | 416 | 35 | 41 |
| [Unplaced Wire Sponge constructor and enemy pool reset](x2/x2-event-14.md) | 282 | 24 | 24 |
| [Vehicle and Road Rider debris batches, slot exhaustion and random consumption](x2/x2-shared-02a6b2.md) | 106 | 11 | 16 |
| [Vehicle and Road Rider phase-gated effects follow the owner’s integer displacement](x2/x2-shared-02a82b.md) | 65 | 13 | 12 |
| [Vehicle contact clears an eight-cell strip](x2/x2-actor-4f.md) | 197 | 18 | 16 |
| [Vehicle grade changes adjust the pose base before release](x2/x2-shared-02a305.md) | 36 | 5 | 7 |
| [Vehicle release creates weapon $25](x2/x2-pool-f90d-25.md) | 445 | 22 | 33 |
| [Vehicle reverse input, turn admission and same-call overrides](x2/x2-shared-02a5e3.md) | 88 | 9 | 20 |
| [Vehicle shot that inherits its launch frame motion](x2/x2-pool-f90d-24.md) | 495 | 23 | 34 |
| [Vertical doors, hunter admission and the Wheel Gator handoff](x2/x2-pool-f59a-07.md) | 522 | 29 | 83 |
| [Vertical probes • static water on the upper and lower faces](x2/x2-shared-08d0f1.md) | 36 | 5 | 9 |
| [Victory admission, player departure and stage routing](x2/x2-boss-victory.md) | 747 | 32 | 64 |
| [Violen family 1 ID $34 and the seven links between body and weapon](x2/x2-pool-f653-34.md) | 400 | 32 | 42 |
| [Violen pre-volley effect in the forty-slot pool](x2/x2-shared-29ae23.md) | 19 | 7 | 3 |
| [Violen projectile volleys and the eight-slot allocation limit](x2/x2-pool-fa37-28.md) | 546 | 43 | 106 |
| [Violen receiver row and the rotating stage-nine recipe sequence](x2/x2-shared-29ae6d.md) | 106 | 9 | 22 |
| [Violen weapon attachment refresh from the linked body](x2/x2-shared-29ae4b.md) | 18 | 5 | 6 |
| [Violen, arc sectors, reverse rate and contact priority](x2/x2-shared-29a9dd.md) | 91 | 9 | 18 |
| [Violen, contact order and the first accepted buster hit](x2/x2-shared-29a3be.md) | 30 | 7 | 8 |
| [Violen, delayed floor test and stage-dependent opening](x2/x2-shared-29a316.md) | 56 | 7 | 11 |
| [Violen, detached victory weapon on alternating display visits](x2/x2-shared-29aa97.md) | 6 | 1 | 2 |
| [Violen, drop after a jump and the delayed landing cue](x2/x2-shared-29a4ac.md) | 28 | 5 | 7 |
| [Violen, five impact particles and the deferred random draws](x2/x2-shared-29ad11.md) | 45 | 10 | 1 |
| [Violen, linear throw velocity, floor reflection and side impact](x2/x2-shared-29a923.md) | 71 | 8 | 16 |
| [Violen, one velocity solve and a distance check before each return step](x2/x2-shared-29a9a0.md) | 48 | 13 | 10 |
| [Violen, player ground gate and fortress clear after common victory](x2/x2-shared-29a86f.md) | 10 | 4 | 2 |
| [Violen, sixty-visit freeze and roaming Hunter retirement](x2/x2-shared-29a75a.md) | 81 | 18 | 15 |
| [Violen, three round trips before calling the weapon back](x2/x2-shared-29a587.md) | 116 | 9 | 21 |
| [Wall kick and death requests for type-one effect $10](x2/x2-shared-08c375.md) | 62 | 8 | 4 |
| [Wall slide admission, kick priority and jump release](x2/x2-wall-contact.md) | 435 | 19 | 25 |
| [Wall-slide dust • independent water gates, pool timing and particle origin](x2/x2-shared-08c182.md) | 32 | 11 | 3 |
| [Wall-slide point geometry and exact terrain codes](x2/x2-shared-08c2a6.md) | 27 | 4 | 2 |
| [Weapon and effect reset with an ID $01 exception](x2/x2-shared-08df21.md) | 595 | 22 | 35 |
| [Weapon collision, resistance lookup and Wire Sponge defeat](x2/x2-boss-damage.md) | 605 | 40 | 43 |
| [Weapon contact point, independent overlap fallbacks and signed offsets](x2/x2-shared-08e191.md) | 130 | 14 | 2 |
| [Weapon hits that request weather changes](x2/x2-actor-20.md) | 453 | 37 | 71 |
| [Weapon slot $05, eight-step flight and reflected return](x2/x2-pool-f90d-05.md) | 537 | 35 | 36 |
| [WeatherSeed release, failed hatches and debris allocation](x2/x2-actor-weather-seed.md) | 362 | 22 | 37 |
| [Wheel Gator admission, combat and rematch routing](x2/x2-actor-3c.md) | 1224 | 37 | 81 |
| [Wheel Gator arena, player switch latch and wave timing](x2/x2-wheel-gator.md) | 346 | 25 | 23 |
| [Wheel Gator projectile modes, ricochet and surface tracking](x2/x2-pool-fa37-1f.md) | 770 | 31 | 70 |
| [Wheel Gator room initialization between Cx4 clearing and command publication](x2/x2-shared-01e32f.md) | 5 | 2 | 1 |
| [Wheel Gator scenery object and horizontal camera shake](x2/x2-gator-scroll.md) | 191 | 26 | 15 |
| [Wheel Gator stage barrier and four-column demolition](x2/x2-actor-42.md) | 453 | 30 | 35 |
| [Wheel Gator sunset timer and duplicate retirement](x2/x2-event-12.md) | 449 | 25 | 11 |
| [Wire Sponge attack choices and storm timing](x2/x2-wire-sponge.md) | 367 | 26 | 30 |
| [Wire Sponge background transitions and re-entry](x2/x2-event-0c.md) | 433 | 27 | 31 |
| [Wire Sponge ceiling hook allocation and early recovery](x2/x2-shared-04a371.md) | 83 | 10 | 7 |
| [Wire Sponge entry, hook acknowledgement and health release](x2/x2-shared-049a56.md) | 202 | 16 | 36 |
| [Wire Sponge guard links return directly after reversal](x2/x2-shared-03ee4f.md) | 60 | 8 | 16 |
| [Wire Sponge spin gate, facing and guard counter](x2/x2-shared-04a1be.md) | 65 | 7 | 9 |
| [X-Hunter departure, reward message, room unlock and exit map writes](x2/x2-shared-04bb64.md) | 44 | 10 | 8 |
| [X2 $F653 selector $42, upward drift and a fixed parent orbit](x2/x2-pool-f653-42.md) | 357 | 27 | 36 |
| [X2 $FA37 selector $0A, reversible vertical motion under stage 01 weather](x2/x2-pool-fa37-0a.md) | 687 | 32 | 74 |
| [X2 class $11 floor sinking and fractional carry](x2/x2-shared-08d589.md) | 17 | 4 | 2 |
| [X2 family 1 ID $1F linked actors, eight selectors and inherited state](x2/x2-pool-f653-1f.md) | 919 | 22 | 66 |
| [X2 floor sampling, twelve ramp profiles and material-driven horizontal motion](x2/x2-terrain-slopes.md) | 535 | 32 | 31 |
| [X2 purple arm shot $1D with two satellites and six possible trail records](x2/x2-pool-f90d-1d.md) | 665 | 33 | 32 |
| [X2 shared transfer requests, seven-byte source lists and the $0500 queue](x2/x2-shared-008707.md) | 413 | 24 | 83 |
| [X2 weapon $17 follows the two charged Speed Burner actions](x2/x2-pool-f90d-17.md) | 746 | 27 | 56 |
| [Zero combat, reflection priority and one-HP exit](x2/x2-shared-29bcf7.md) | 61 | 13 | 4 |
| [Zero dash, temporary grab profile and attachment before wall correction](x2/x2-shared-29bef6.md) | 75 | 14 | 10 |
| [Zero encounter and alternate scene use different animation and projectile clocks](x2/x2-shared-29c7a7.md) | 560 | 17 | 165 |
| [Zero high-target approach and one-time fortress map change](x2/x2-shared-29bfb9.md) | 26 | 4 | 7 |
| [Zero idle decision, global alignment and byte-sized horizontal thresholds](x2/x2-shared-29bd94.md) | 67 | 12 | 5 |
| [Zero part flags, approach and three launch markers in the fixed scene](x2/x2-shared-2ffb93.md) | 87 | 11 | 18 |
| [Zero replacement, exact camera gate and 32-step boss meter](x2/x2-shared-29bad6.md) | 66 | 11 | 7 |
| [Zero reunion, two windows and entry to the shared exit](x2/x2-shared-29c224.md) | 28 | 6 | 5 |
| [Zero scene post-action trail and its 24 upward steps](x2/x2-shared-29c740.md) | 49 | 12 | 2 |
| [Zero scene, player movement command and the same-visit release test](x2/x2-shared-08b634.md) | 65 | 7 | 12 |
| [Zero, post-combat player rendezvous and approach reversal](x2/x2-shared-29c447.md) | 67 | 8 | 10 |
| [Zero, six shared actions from approach through release](x2/x2-shared-29c2e4.md) | 87 | 12 | 16 |

## X3

[Call index](x3-calls.md). 103,511 distinct instruction addresses covering 233,250 bytes, 13,981 pointer locations and 11,520 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [A bank-04 corridor lookalike consumes its own return byte](x3/x3-shared-04ff43.md) | 51 | 4 | 8 |
| [A dash strike consumes its remaining dash even at rest and keeps the step on exit](x3/x3-shared-039c28.md) | 117 | 8 | 20 |
| [A linked column becomes a repeating falling obstacle](x3/x3-actor-4b.md) | 258 | 30 | 34 |
| [Acid Burst impact droplets, allocation and delayed contact](x3/x3-pool-f7a8-18.md) | 517 | 47 | 66 |
| [Acquisition setup, skip timing and two ignored armor checks](x3/x3-shared-00a646.md) | 164 | 7 | 8 |
| [Actor $41 patches five vertical bands in Doppler I](x3/x3-actor-41.md) | 213 | 21 | 16 |
| [Actor $4F spawned by the stage 01 room controller](x3/x3-actor-4f.md) | 802 | 30 | 92 |
| [Actor $5B in Doppler II, capture and paired floor hazards](x3/x3-actor-5b.md) | 1426 | 48 | 83 |
| [Actor $5C waits for dialogue, restores four camera requests and retires on the next visit](x3/x3-capsule-restore.md) | 148 | 22 | 18 |
| [Actor $60, paired CX4 records and the dynamic event $20 retry](x3/x3-shared-05a216.md) | 160 | 16 | 13 |
| [Actor $64 alternate contact, tracking and the clear-bit checkpoint route](x3/x3-shared-03b80e.md) | 110 | 15 | 35 |
| [Actor $64 dialogue requests with a higher, wider window](x3/x3-shared-03afba.md) | 100 | 10 | 7 |
| [Actor 66 action 20, seventeen table positions and the shared release pointer](x3/x3-shared-00b12e.md) | 72 | 11 | 15 |
| [Actor overlap search with an explicit self exclusion](x3/x3-shared-04cbc4.md) | 34 | 7 | 1 |
| [Air punch preserves facing and can keep a live weapon on landing](x3/x3-shared-039ada.md) | 75 | 10 | 8 |
| [Airborne second arm shot after the emission check](x3/x3-shared-049b0b.md) | 17 | 4 | 6 |
| [Alternate saber owner palette pair before refresh key reset](x3/x3-shared-03ba9d.md) | 77 | 7 | 8 |
| [Alternate saber owner, marker timing and the two-byte refresh test](x3/x3-shared-03bb11.md) | 510 | 18 | 72 |
| [Alternating camera-scroll tables for HDMA channel five](x3/x3-pool-f527-03.md) | 258 | 20 | 13 |
| [Alternating draw and delayed release for the shared debris chip](x3/x3-pool-f527-20.md) | 386 | 27 | 28 |
| [Alternating moving walls and vertical terrain updates](x3/x3-actor-38.md) | 391 | 26 | 28 |
| [Anchored Gravity Beetle field and the player Y displacement](x3/x3-shared-04dbc6.md) | 66 | 5 | 6 |
| [Arm orb effect $32 reads shot $1D position history](x3/x3-pool-f527-32.md) | 509 | 31 | 50 |
| [Arm-buster cross shot, five-slot emission and trail lifetime](x3/x3-pool-f7a8-1f.md) | 661 | 39 | 43 |
| [Atareeter paired trails, pass gate and partial pool admission](x3/x3-shared-07de18.md) | 75 | 9 | 8 |
| [Atareeter state dispatch, linked weapon response and recovery](x3/x3-actor-atareeter.md) | 765 | 31 | 90 |
| [Attract checkpoint preparation, vertical preload and READY handoff](x3/x3-shared-008c65.md) | 91 | 16 | 15 |
| [Attract input state machine, progress restore and packed button transitions](x3/x3-service-0588b2.md) | 134 | 13 | 6 |
| [Auxiliary ID $00, attached quadrants and upward motion](x3/x3-pool-f8a4-00.md) | 481 | 34 | 51 |
| [Auxiliary IDs $02 and $03 and the Parasitic Bomb attachment](x3/x3-pool-f8a4-02.md) | 239 | 25 | 24 |
| [Background bosses, Maoh and Hotareeca at the defeat handoff](x3/x3-shared-05925b.md) | 315 | 13 | 38 |
| [Bank-zero transition installer, live task $40 and brightness consumers](x3/x3-shared-008669.md) | 748 | 31 | 134 |
| [BG2 half-speed reset at the camera boundary](x3/x3-event-1f.md) | 146 | 18 | 10 |
| [Bit admission, projectile phases and officer outcomes](x3/x3-actor-46.md) | 714 | 35 | 134 |
| [Bit and Byte from weapon overlap through dialogue, destruction or retreat](x3/x3-shared-05a9cb.md) | 385 | 14 | 67 |
| [Bit projectile $2A in the $1318 pool](x3/x3-pool-f8d8-2a.md) | 619 | 36 | 110 |
| [Blady blade latch, dust ownership and bomb capture](x3/x3-actor-blady.md) | 489 | 35 | 62 |
| [Blast Hornet admission, wing allocation and the final refill interval](x3/x3-shared-399c96.md) | 179 | 16 | 31 |
| [Blast Hornet bee orbit, marker-gated release and missing tracker handoff](x3/x3-shared-08a55f.md) | 188 | 9 | 18 |
| [Blast Hornet targeting, return and swarm selection](x3/x3-blast-hornet.md) | 741 | 44 | 64 |
| [Blast Hornet tests the previous weapon box, then the lower and upper player boxes](x3/x3-shared-399e0f.md) | 123 | 5 | 10 |
| [Blast Hornet tracker display clock, target lock and expiry](x3/x3-shared-08a2fa.md) | 132 | 15 | 22 |
| [Blast Hornet's linked wing effect in the $F527 pool](x3/x3-pool-f527-1d.md) | 387 | 16 | 45 |
| [Blizzard Buffalo entry prepares two disabled window channels](x3/x3-shared-03cfd9.md) | 50 | 10 | 4 |
| [Blizzard Buffalo grab, wall priority and contact damage after a slam](x3/x3-blizzard-buffalo.md) | 256 | 26 | 20 |
| [Blizzard Buffalo projectile $20, ordinary ice and beam](x3/x3-pool-f8d8-20.md) | 776 | 33 | 58 |
| [Blizzard Buffalo snowfall and turbine shutdown](x3/x3-event-03.md) | 625 | 29 | 30 |
| [Blizzard Buffalo, decisions before the second charge or grab](x3/x3-shared-03caa7.md) | 98 | 10 | 12 |
| [Blizzard Buffalo, impact priority, charge recovery and later contact](x3/x3-shared-03cb75.md) | 37 | 6 | 7 |
| [Blizzard Buffalo, loading gate, approach and health clock](x3/x3-shared-03c8b8.md) | 82 | 14 | 11 |
| [Blizzard Buffalo, the stage $0D window and the two stage exit timers](x3/x3-boss-victory.md) | 562 | 48 | 80 |
| [Blizzard Buffalo, three throw attempts and the final wait](x3/x3-shared-03cbbb.md) | 30 | 4 | 10 |
| [Blocking display fade, task countdown and forced blank at $00:8641](x3/x3-shared-008641.md) | 586 | 19 | 55 |
| [Body armor damage, chip requests and the barrier effect](x3/x3-armor-shield.md) | 390 | 35 | 43 |
| [Boss and intermediate doors share a deferred player handoff](x3/x3-boss-door.md) | 489 | 25 | 27 |
| [Boss entrance requests through the synchronous $F9 service](x3/x3-shared-00850f.md) | 321 | 17 | 48 |
| [Boss flash countdown, damage response and Blizzard Buffalo receiver changes](x3/x3-boss-damage.md) | 178 | 16 | 15 |
| [Buffalo BG3 transfer and re-entry timing](x3/x3-event-09.md) | 379 | 27 | 29 |
| [Buffalo movement effects and the small-slot allocator](x3/x3-service-03cde0.md) | 159 | 21 | 15 |
| [Byte encounter, magnet and two carrier attacks](x3/x3-actor-47.md) | 865 | 34 | 88 |
| [Byte magnet and player carriers in the X3 projectile pool](x3/x3-pool-f8d8-1f.md) | 817 | 30 | 82 |
| [Camera event directory, slot allocation and three retirement paths](x3/x3-proximity.md) | 394 | 34 | 15 |
| [Camera lock rectangles, edge commands and release order](x3/x3-event-00.md) | 235 | 33 | 43 |
| [Camera window table and channel alignment](x3/x3-event-01.md) | 152 | 16 | 3 |
| [Camera-clipped windows and the Toxic Seahorse door hold](x3/x3-event-07.md) | 535 | 36 | 34 |
| [Camera-relative scripted actors and their two spawn paths](x3/x3-actor-14.md) | 293 | 21 | 26 |
| [Cap and Kaiser Sigma damage rows and scan rearming](x3/x3-shared-05953b.md) | 135 | 11 | 15 |
| [Cap Sigma entrance, window admission, HP count and first jump](x3/x3-shared-0593d1.md) | 132 | 11 | 28 |
| [Cap Sigma ground volley and projectile capacity](x3/x3-shared-0595ec.md) | 69 | 8 | 15 |
| [Cap Sigma jump windows, landing and airborne launch latch](x3/x3-shared-059677.md) | 119 | 11 | 15 |
| [Cap Sigma shield interception and both throw paths](x3/x3-shared-04e5c6.md) | 135 | 13 | 14 |
| [Capsule admission, chip refusals and reward selection](x3/x3-capsule.md) | 303 | 31 | 43 |
| [Capsule beam palette clock, stage classification and paired destinations](x3/x3-shared-13c520.md) | 129 | 11 | 15 |
| [Capsule particle bursts and effect $39 descent](x3/x3-pool-f527-39.md) | 308 | 30 | 25 |
| [Capsule pose request, marker order and crystal capacity](x3/x3-shared-04a106.md) | 31 | 6 | 8 |
| [Capsule reward overlay and four-part Hyper Chip sequence](x3/x3-actor-4e.md) | 223 | 18 | 33 |
| [Carry Arm arena and scripted player centering](x3/x3-actor-carry-arm.md) | 544 | 33 | 39 |
| [Carry Arm carrier and attachment retire with different effect orders](x3/x3-shared-07a22d.md) | 65 | 5 | 18 |
| [Carry Arm dual HDMA setup, two vertical references and a moving window](x3/x3-shared-07b2ee.md) | 71 | 7 | 4 |
| [Carry Arm transport, attachment and projectile handoff in the $FA2F actor pool](x3/x3-actor-0a.md) | 481 | 33 | 79 |
| [Caterkiller patrol, tread scheduling and bomb capture](x3/x3-actor-caterkiller.md) | 759 | 35 | 55 |
| [Charge release and stored-shot blink preservation](x3/x3-service-04ad76.md) | 298 | 19 | 24 |
| [Charged Acid Burst arcs, splashes and submerged countdown](x3/x3-pool-f7a8-10.md) | 893 | 25 | 47 |
| [Charged and combined buster trail slot lifecycle](x3/x3-pool-f527-34.md) | 179 | 19 | 14 |
| [Charged drill admission, first-free debris and command order](x3/x3-shared-01af4a.md) | 68 | 11 | 7 |
| [Charged Frost Shield in water, rise, surface timer and inhibited weapon scan](x3/x3-shared-01bbb5.md) | 84 | 11 | 15 |
| [Charged Frost Shield projectile scan, response codes and reused rotor slot](x3/x3-shared-04cc0e.md) | 36 | 7 | 1 |
| [Charged Gravity Well platform in Catfish](x3/x3-actor-37.md) | 333 | 26 | 33 |
| [Charged Gravity Well weapon $15 in the $F7A8 pool](x3/x3-pool-f7a8-15.md) | 465 | 47 | 40 |
| [Charged Parasitic Bomb target selection, reticles and child links](x3/x3-pool-f7a8-11.md) | 812 | 26 | 44 |
| [Charged Spinning Blade, link states and release acceleration](x3/x3-pool-f7a8-13.md) | 727 | 34 | 82 |
| [Charged Tornado Fang admission, failed reservation and pose recovery](x3/x3-shared-04b7c5.md) | 73 | 13 | 10 |
| [Charged Tornado Fang attachment, wall probe and collision records](x3/x3-tornado-fang.md) | 171 | 16 | 22 |
| [Charged Tornado Fang graphics clock, reflection and slot release](x3/x3-shared-01befe.md) | 41 | 10 | 12 |
| [Charged Triad Thunder field and ground arcs](x3/x3-pool-f7a8-12.md) | 601 | 32 | 70 |
| [Charged Triad Thunder ground discharge pair](x3/x3-pool-f7a8-0f.md) | 446 | 27 | 39 |
| [Checkpoint buffer geometry and the two helmet resource gates](x3/x3-shared-00a21d.md) | 56 | 7 | 8 |
| [Checkpoint direction and one-time admission](x3/x3-event-0b.md) | 239 | 23 | 14 |
| [Checkpoint four and the first-update exception to the queued-work gate](x3/x3-shared-03ba33.md) | 42 | 8 | 15 |
| [Checkpoint lookup, camera initialization and delayed top limit](x3/x3-checkpoint-loader.md) | 272 | 27 | 22 |
| [Checkpoint three and the two fixed actors paired with stage 00 event $19](x3/x3-shared-03afd5.md) | 99 | 13 | 42 |
| [Checkpoint-four reload, overwritten right limit and the first two scroll records](x3/x3-shared-00ade2.md) | 128 | 9 | 14 |
| [Cold task continuation and the first stage-zero DMA source](x3/x3-shared-0081e2.md) | 101 | 9 | 24 |
| [Conditional player action $74, horizontal input latch and two release paths](x3/x3-shared-0486f8.md) | 123 | 12 | 22 |
| [Contact-triggered ascent, shake and return](x3/x3-actor-05.md) | 279 | 22 | 28 |
| [Controller bindings, mapped held controls and fresh presses](x3/x3-shared-00e49e.md) | 441 | 20 | 41 |
| [CPU opening line consumer, coordinate steps and the zero-key cache](x3/x3-shared-07839e.md) | 169 | 11 | 6 |
| [Crablaster contact and discharge routing](x3/x3-actor-crablaster.md) | 682 | 33 | 39 |
| [Crush Crawfish detached pincer and owner acknowledgment](x3/x3-crush-crawfish.md) | 300 | 32 | 28 |
| [Crush Crawfish floor gate for the Vile route](x3/x3-actor-3b.md) | 255 | 25 | 24 |
| [Crush Crawfish room selection, capture and claw return](x3/x3-actor-54.md) | 1139 | 42 | 116 |
| [Current spray, first motion and pre-move lifetime](x3/x3-shared-02f2fe.md) | 28 | 9 | 7 |
| [Cx4 command vectors, busy polling and interrupt control in WRAM](x3/x3-service-7e26a0.md) | 150 | 8 | 7 |
| [CX4 opening request carries 36 triplets and 54 endpoint pairs](x3/x3-shared-07829b.md) | 74 | 5 | 5 |
| [Dash buster in player weapon slot $06, including reflection and impact](x3/x3-pool-f7a8-06.md) | 421 | 26 | 23 |
| [Dash effect $0B allocation, scheduling and retirement](x3/x3-service-04b497.md) | 186 | 26 | 15 |
| [De Voux impact pieces, signed launch draws and rejected allocations](x3/x3-shared-07ee2e.md) | 149 | 8 | 11 |
| [Dedicated pair of palette effects after the display grid](x3/x3-shared-00f3e4.md) | 102 | 9 | 11 |
| [Deferred object loads and scatter transfers at boss transitions](x3/x3-service-00b1dc.md) | 303 | 31 | 26 |
| [Delayed camera-center effect from player action $5A](x3/x3-pool-f527-0a.md) | 181 | 18 | 20 |
| [Detached Frost Shield trail, following the slot through the terminal marker](x3/x3-shared-02f36f.md) | 14 | 4 | 4 |
| [Diagonal scene particles consume a second draw only on allocation](x3/x3-shared-07fd20.md) | 123 | 7 | 18 |
| [Dialogue departure, upward integration and the transition byte](x3/x3-shared-04a09e.md) | 41 | 10 | 12 |
| [Dialogue task, banked reader, thirteen control handlers and transfer timing](x3/x3-shared-00e66f.md) | 375 | 25 | 57 |
| [Dialogue window allocation, extent counters and scene locks](x3/x3-pool-f527-2a.md) | 475 | 26 | 39 |
| [Direct pause label streams, paired icon writes and the fixed exit row](x3/x3-shared-00d1eb.md) | 89 | 12 | 25 |
| [Direct pause meters, ownership and saturation before label setup](x3/x3-shared-00d113.md) | 90 | 9 | 5 |
| [Direct-page preserving yield during the optional stage weapon sequence](x3/x3-shared-80aa6b.md) | 605 | 29 | 80 |
| [Direction bits and signed word transforms for X3 weapons](x3/x3-service-018ca4.md) | 230 | 26 | 22 |
| [Discrete launch velocity, coefficient selection and three-title execution controls](x3/x3-shared-04de22.md) | 185 | 15 | 7 |
| [Door fallthrough and its two descending Cx4 writes](x3/x3-shared-01e3e5.md) | 11 | 3 | 1 |
| [Door panels update the world before queuing visible tile rows](x3/x3-service-01e317.md) | 382 | 26 | 13 |
| [Door-side player and pause flags](x3/x3-pool-f49b-0a.md) | 191 | 13 | 8 |
| [Doppler I corridor changes and queued map updates](x3/x3-event-21.md) | 513 | 31 | 21 |
| [Doppler I corridor patches and Doppler II stage selection](x3/x3-fortress-boss.md) | 292 | 16 | 17 |
| [Doppler I descending spike strips](x3/x3-actor-36.md) | 216 | 22 | 21 |
| [Doppler II alternate checkpoint selection and reload](x3/x3-additional-checkpoints-14.md) | 483 | 28 | 27 |
| [Doppler III boss admission, eight dispatch words and the first completed load](x3/x3-shared-00fca6.md) | 33 | 5 | 17 |
| [Doppler III rematch hub, completed pad map updates](x3/x3-pool-f527-3a.md) | 273 | 22 | 21 |
| [Doppler III rematch pads and the separate checkpoint 7 route](x3/x3-additional-checkpoints-12.md) | 677 | 37 | 64 |
| [Dr. Doppler defeat uses a retained two-bit trail phase before the completion test](x3/x3-shared-08972a.md) | 81 | 6 | 10 |
| [Dr. Doppler from a lethal hit through two local fades and player victory](x3/x3-shared-13da22.md) | 338 | 16 | 31 |
| [Dr. Doppler projectile $1E uses separate aimed and linked updates](x3/x3-pool-f8d8-1e.md) | 591 | 34 | 50 |
| [Dr. Doppler staging, combat, linked actors and defeat](x3/x3-actor-48.md) | 1347 | 87 | 97 |
| [Drill Waying bit retention after two ordered weapon hits](x3/x3-shared-08c461.md) | 113 | 8 | 14 |
| [Drill Waying bit retention and hub return](x3/x3-actor-drill-waying.md) | 662 | 28 | 44 |
| [Drill Waying ceiling contact, fixed pose and the base release signal](x3/x3-shared-08c69c.md) | 92 | 7 | 12 |
| [Drill Waying range, shared draw queues and contact on a full queue](x3/x3-shared-02d5da.md) | 141 | 13 | 20 |
| [Drill Waying shaft extension and the last usable descriptor](x3/x3-shared-08c582.md) | 79 | 9 | 12 |
| [Drimole-W patrol, independent lob effect and projectile retirement](x3/x3-actor-drimole-w.md) | 592 | 24 | 98 |
| [Dynamic background rise and camera ascent](x3/x3-event-20.md) | 941 | 41 | 66 |
| [Earth Commander paired arcs and parent-relative motion](x3/x3-pool-f8d8-04.md) | 458 | 37 | 52 |
| [Earth Commander rotor loss, landing probes and wall reversal](x3/x3-actor-earth-commander.md) | 707 | 18 | 44 |
| [Earth Commander rotor, prior submission and linked attack modes](x3/x3-pool-f8d8-03.md) | 695 | 30 | 50 |
| [Effect aliases $36 and $37 with optional seeded motion](x3/x3-pool-f527-36.md) | 323 | 24 | 25 |
| [Eight quarter slopes and live transfer of downhill drift onto level ice](x3/x3-shared-04c719.md) | 118 | 9 | 10 |
| [Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows](x3/x3-shared-00b87b.md) | 225 | 14 | 27 |
| [Escanail patrol, shell transitions and platform contacts](x3/x3-actor-escanail.md) | 594 | 24 | 28 |
| [Event $51 patrol, attack branches and timed room companion](x3/x3-actor-51.md) | 821 | 36 | 69 |
| [Falling ceiling section and scripted lead-in](x3/x3-actor-20.md) | 308 | 17 | 30 |
| [Family 1 $25 cursor matching and ownership filter](x3/x3-pool-f527-25.md) | 202 | 22 | 17 |
| [Family zero linked-record setup and relative group loops](x3/x3-service-04b9b2.md) | 106 | 14 | 3 |
| [Fixed firing poses, shot limits and deferred actions](x3/x3-service-04a407.md) | 178 | 30 | 17 |
| [Fixed screen and palette controller at $0D58](x3/x3-actor-10.md) | 403 | 29 | 39 |
| [Fixed-color window shadows between the partial save and initial bounds](x3/x3-shared-03b89f.md) | 63 | 8 | 2 |
| [Foreground and background fills, row segmentation and large queue cursors](x3/x3-shared-00b819.md) | 221 | 15 | 14 |
| [Forward air dash, recovery and ordinary jump release](x3/x3-air-dash.md) | 289 | 19 | 22 |
| [Four half slopes, strict depth and separate horizontal effects](x3/x3-shared-04c627.md) | 123 | 10 | 10 |
| [Four Mode 7 port writes after the inline queue jump](x3/x3-shared-0882cf.md) | 8 | 2 | 1 |
| [Fresh inventory, eleven descending clears and the final high-byte seed](x3/x3-shared-00a3ae.md) | 46 | 6 | 2 |
| [Frog ground steps and the two marker-gated leaps](x3/x3-shared-039767.md) | 152 | 9 | 39 |
| [Frog Ride Armor volley, steering and target acquisition](x3/x3-pool-f7a8-24.md) | 521 | 32 | 31 |
| [Frog swimming uses strict descent, a sixteen-visit Dash window and five renewals](x3/x3-shared-039815.md) | 90 | 8 | 20 |
| [Frost Shield muzzle material, windup and upload gate](x3/x3-shared-01a6c6.md) | 43 | 7 | 6 |
| [Full HP pickup requests around the reserve writes](x3/x3-shared-01d854.md) | 6 | 2 | 3 |
| [Fully charged buster in the nine-slot weapon pool](x3/x3-pool-f7a8-03.md) | 626 | 36 | 47 |
| [Gameplay meter dispatch, refresh bits and overlapping terminal records](x3/x3-shared-039005.md) | 350 | 13 | 17 |
| [Ganseki Carrier destruction before the fifth reward draw](x3/x3-shared-3caccb.md) | 24 | 2 | 6 |
| [Ganseki Carrier forward material probe and branch priority](x3/x3-shared-3cb069.md) | 98 | 6 | 8 |
| [Ganseki Carrier links, mine release and hidden replacement movement](x3/x3-actor-ganseki-carrier.md) | 761 | 29 | 61 |
| [Ganseki Carrier patrol velocity, deployment failures and the separate dive copy](x3/x3-shared-3cb082.md) | 102 | 6 | 13 |
| [Ganseki Carrier projectile $18 and linked attachment](x3/x3-pool-f8d8-18.md) | 838 | 44 | 141 |
| [Ganseki Carrier recoil, release and patrol script selectors](x3/x3-shared-3cb0f6.md) | 220 | 13 | 35 |
| [Ganseki Carrier turn, patrol bounds and preserved empty countdown](x3/x3-shared-3cb0ac.md) | 57 | 6 | 7 |
| [Ganseki mine and Drill Waying share effect $21](x3/x3-pool-f527-21.md) | 315 | 24 | 18 |
| [Ganseki Mine destruction, four orientation draws and the fifth slot](x3/x3-shared-07cb3f.md) | 158 | 11 | 17 |
| [Ganseki Mine landing fragments, fixed selectors and partial allocation](x3/x3-shared-07caac.md) | 183 | 12 | 12 |
| [Giant Dam current, motor cutoffs and spray allocation](x3/x3-event-0e.md) | 192 | 27 | 18 |
| [Godkarmachine arrival and handoff](x3/x3-actor-45.md) | 910 | 54 | 117 |
| [Godkarmachine ascent effects and release conditions](x3/x3-pool-f527-1a.md) | 315 | 29 | 34 |
| [Godkarmachine hands, capture and return signals](x3/x3-actor-43.md) | 574 | 20 | 115 |
| [Godkarmachine projectile $1D, wall split, steering pair and attached cannon](x3/x3-pool-f8d8-1d.md) | 964 | 29 | 97 |
| [Godkarmachine replacement slot, attack timing and child completion](x3/x3-actor-5d.md) | 854 | 30 | 144 |
| [Gravity Beetle admission, combat and rematch exit](x3/x3-actor-59.md) | 864 | 29 | 157 |
| [Gravity Beetle BG2 transfers and alternating scroll](x3/x3-event-05.md) | 188 | 30 | 21 |
| [Gravity Beetle orb launch, slot reuse and reflection](x3/x3-gravity-beetle.md) | 319 | 22 | 22 |
| [Gravity Beetle stage falling platform segments](x3/x3-pool-f8d8-10.md) | 600 | 24 | 40 |
| [Gravity Beetle window, dash trail and short-lived particles in the $23 effect slots](x3/x3-pool-f527-23.md) | 406 | 26 | 36 |
| [Gravity Well conversion and tracking of family 1 objects, ID $07](x3/x3-pool-f527-07.md) | 250 | 30 | 14 |
| [Gravity Well fragment requests, RNG order and velocity assignment](x3/x3-shared-02dc4d.md) | 23 | 3 | 2 |
| [Gravity Well pull, capture window and four signed speed bands](x3/x3-shared-02db76.md) | 134 | 6 | 12 |
| [Gravity Well shake, charged lift and Wall Cancer handoff](x3/x3-shared-02dc83.md) | 74 | 5 | 21 |
| [Gravity Well, ordinary shot and field receivers](x3/x3-pool-f7a8-0c.md) | 712 | 54 | 84 |
| [Ground jump speed selection and recovery input windows](x3/x3-service-04a6fe.md) | 148 | 15 | 15 |
| [Ground ranged pose publishes the accumulator left by the water check](x3/x3-shared-0397f4.md) | 57 | 5 | 10 |
| [Grounded dash dust requests and delayed marker retirement](x3/x3-pool-f527-31.md) | 396 | 32 | 28 |
| [Grounded first arm action $4A across stock release, Hyper Charge and landing](x3/x3-shared-04a873.md) | 644 | 37 | 102 |
| [Hamma Hamma defeat and entrance effects](x3/x3-actor-hamma-hamma.md) | 1930 | 81 | 183 |
| [Hamma Hamma mace links and their shared owner word](x3/x3-pool-f527-24.md) | 449 | 18 | 33 |
| [Hangerter, the Intro scene owner and the suspended Chimera](x3/x3-actor-hangerter.md) | 531 | 23 | 54 |
| [Hanging rock release, terrain replacement and impact queue](x3/x3-actor-hanging-rock.md) | 728 | 22 | 37 |
| [Hawk Ride Armor missile pair and termination effects](x3/x3-pool-f7a8-23.md) | 371 | 33 | 43 |
| [HDMA reset at transitions and pause restoration](x3/x3-shared-008824.md) | 605 | 26 | 105 |
| [Head Gunner Custom mortar timing, aim and slot reuse](x3/x3-actor-head-gunner-customer.md) | 444 | 19 | 21 |
| [Head Gunner firing, receiver order and Parasitic Bomb links](x3/x3-actor-head-gunner.md) | 545 | 29 | 31 |
| [Head Gunner horizontal speed, steering and rising trail](x3/x3-shared-04f66f.md) | 114 | 17 | 10 |
| [Heart Tank capacity, extra lives and death recovery](x3/x3-life-cycle.md) | 568 | 35 | 38 |
| [Heart Tank motion before contact and the three miss exits](x3/x3-shared-01e8ed.md) | 43 | 7 | 6 |
| [Held Frost Shield, first scan, dry expiry and slot-sensitive child timing](x3/x3-shared-01bad9.md) | 241 | 20 | 52 |
| [Helit flight, child dispatch and missile impact ordering](x3/x3-actor-helit.md) | 819 | 43 | 57 |
| [Hell Crusher arm links, drill extension and slot pressure](x3/x3-actor-hell-crusher.md) | 758 | 29 | 54 |
| [Hell Crusher body link, attached X follow and signal ordering](x3/x3-shared-3ca805.md) | 128 | 8 | 17 |
| [Hell Crusher breaches the Tunnel Rhino wall from a descending impact counter](x3/x3-shared-3ca73b.md) | 86 | 7 | 9 |
| [Hell Crusher consumes the launch marker even when all eight projectile records are occupied](x3/x3-shared-3ca8e1.md) | 210 | 9 | 20 |
| [Hell Crusher copies just three attribute bits to each nonzero drill pointer](x3/x3-shared-3ca9db.md) | 62 | 6 | 5 |
| [Hell Crusher waits on shared drill signals across a seven-step vertical attack](x3/x3-shared-3ca2da.md) | 179 | 7 | 18 |
| [Helmet map action $78, nineteen phase offsets and palette timing](x3/x3-shared-048e9f.md) | 253 | 10 | 34 |
| [Helmet map admission from checkpoint recovery and the stage-seven callback](x3/x3-shared-04a81c.md) | 106 | 10 | 20 |
| [Helmet map marker coordinates, ownership masks and linked effects](x3/x3-shared-049036.md) | 148 | 10 | 37 |
| [Hidden Hell Crusher repeatedly resets the track offsets and overwrites one pointer byte](x3/x3-shared-3ca9ca.md) | 99 | 7 | 11 |
| [Horizontal hatch, vertical travel and stage-dependent release](x3/x3-pool-f49b-06.md) | 689 | 38 | 54 |
| [Horizontal patch boundary, tail-first queue and row packing](x3/x3-shared-02c584.md) | 105 | 12 | 6 |
| [Hotareeca room gates, helper links and projectile receivers](x3/x3-actor-hotareeca.md) | 1067 | 47 | 78 |
| [Hurt entry selects stock by weapon and exits into fall without a floor](x3/x3-shared-04862b.md) | 29 | 8 | 4 |
| [Hyper Charge selection, stock latches and conditional energy debit](x3/x3-hyper-charge.md) | 378 | 12 | 16 |
| [Ice De Voux shell release and shard timing](x3/x3-actor-ice-de-voux.md) | 556 | 25 | 35 |
| [ID 02 camera windows, duplicate suppression and transfer deferral](x3/x3-actor-02.md) | 185 | 19 | 30 |
| [ID 0F trail history, allocation order and termination](x3/x3-pool-f527-0f.md) | 485 | 23 | 63 |
| [Idle, walking and stationary Ride Armor actions retain an asymmetric turn test](x3/x3-shared-039683.md) | 201 | 6 | 26 |
| [Integer movement selects Hell Crusher tread patches in both the body and the track slot](x3/x3-shared-3ca8aa.md) | 211 | 7 | 22 |
| [Interrupted first airborne arm shot and pending request ownership](x3/x3-shared-049c31.md) | 556 | 37 | 88 |
| [Intro actor $62 and its $1C projectiles in the $F8D8 pool](x3/x3-pool-f8d8-1c.md) | 716 | 29 | 142 |
| [Intro actor $62, paired effects and release of the parent](x3/x3-shared-03aae9.md) | 145 | 18 | 28 |
| [Intro dual-window controller in the type 0 pool](x3/x3-pool-f49b-09.md) | 290 | 16 | 18 |
| [Intro fade, transfer waits and background tracking](x3/x3-event-0f.md) | 276 | 33 | 30 |
| [Intro fixed actor, linked flight and release to the player](x3/x3-shared-03a85c.md) | 100 | 15 | 25 |
| [Intro fixed scene assembly switch and first pending image](x3/x3-shared-03bb75.md) | 63 | 8 | 4 |
| [Intro fixed-color pulse and camera signal](x3/x3-event-0d.md) | 100 | 15 | 12 |
| [Intro handoff to Zero, ordered player requests and a deferred load](x3/x3-shared-03ac7c.md) | 60 | 19 | 13 |
| [Intro rescue, the two ground checks and the return from Zero to X](x3/x3-shared-03ad9c.md) | 122 | 19 | 37 |
| [Intro signal, pulse timing and alternate contact states](x3/x3-shared-00f4f0.md) | 174 | 19 | 26 |
| [Isolated effect $10/$11 constructor and eight-dispatch lifetime](x3/x3-shared-04b66b.md) | 85 | 8 | 8 |
| [Iwan de Voux placement, hanging pieces and first fall](x3/x3-actor-iwan-de-voux.md) | 507 | 27 | 32 |
| [Kaiser Sigma burst selection, projectile contention and window wait](x3/x3-shared-059d04.md) | 114 | 13 | 20 |
| [Kaiser Sigma resource grants, BG2 selection and combat gate](x3/x3-shared-059948.md) | 67 | 8 | 6 |
| [Kaiser Sigma traversal, landing and response from the linked part](x3/x3-shared-059c9d.md) | 135 | 17 | 19 |
| [Kangaroo can lose the drill request while the release animation advances through recoil](x3/x3-shared-039f1d.md) | 163 | 6 | 22 |
| [Kangaroo charge advances before the water and action checks](x3/x3-shared-03a74d.md) | 62 | 6 | 10 |
| [Kangaroo drill follower allocation can wrap a retained subtype into a second head](x3/x3-shared-01c7a0.md) | 75 | 3 | 4 |
| [Ladder entry, signed climbing motion and the lethal-contact action](x3/x3-service-04a89d.md) | 332 | 12 | 22 |
| [Ladder-body mount probes and signed horizontal alignment](x3/x3-service-04b723.md) | 88 | 12 | 9 |
| [Landing shake resets one camera axis and its phase clock](x3/x3-service-04d5a2.md) | 183 | 13 | 14 |
| [Linked and water-tested paths for small effect $17](x3/x3-pool-f527-17.md) | 269 | 18 | 24 |
| [Mac attack choices and the last shot that extends his defeat](x3/x3-shared-08bc25.md) | 77 | 10 | 29 |
| [Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory](x3/x3-shared-03aef9.md) | 231 | 18 | 39 |
| [Maoh impact allocates a prefix of four effects](x3/x3-shared-02f02d.md) | 72 | 8 | 12 |
| [Maoh impact reads ten map cells and commits eleven](x3/x3-shared-02edbc.md) | 188 | 10 | 8 |
| [Maoh the Giant, type 3 actor $50 and its linked parts](x3/x3-actor-50.md) | 775 | 41 | 64 |
| [Map inspection, optional setup, display bridge and label queue](x3/x3-shared-03874c.md) | 159 | 29 | 18 |
| [Map inspection, previous point, new cursor and shared map writes](x3/x3-shared-038b1b.md) | 235 | 25 | 14 |
| [Map inspection, signed row alignment, map and material views](x3/x3-shared-0388c1.md) | 260 | 20 | 15 |
| [Meta Capsule launch, owner loss and late floor detachment](x3/x3-actor-meta-capsule.md) | 1352 | 60 | 105 |
| [Mine impact signal triggers delayed foreground patches](x3/x3-actor-21.md) | 144 | 10 | 16 |
| [Mine Tortoise return width and failed effect requests](x3/x3-actor-mine-tortoise.md) | 676 | 24 | 29 |
| [Mosquitus and the linked $26 effect](x3/x3-pool-f527-26.md) | 358 | 15 | 29 |
| [Moving wall correction, side masks and the pressure latch](x3/x3-shared-04dd88.md) | 70 | 9 | 1 |
| [Mud Pourer ownership and vehicle contact](x3/x3-actor-mud-pourer.md) | 606 | 46 | 75 |
| [Neon Tiger actor bridge, entrance gates and handoff to combat](x3/x3-shared-00fcb5.md) | 122 | 18 | 28 |
| [Neon Tiger can guard on the release visit, until the decision timer expires](x3/x3-shared-13ded0.md) | 54 | 13 | 8 |
| [Neon Tiger charge and recoil update two palette ranges](x3/x3-shared-13e3bf.md) | 320 | 25 | 24 |
| [Neon Tiger charge jump, aerial claw and landing](x3/x3-neon-tiger.md) | 205 | 22 | 18 |
| [Neon Tiger flag and one-shot camera limit request](x3/x3-event-13.md) | 46 | 16 | 12 |
| [Neon Tiger ray and claw lifecycle in projectile slot $25](x3/x3-pool-f8d8-25.md) | 414 | 35 | 52 |
| [Neon Tiger traverse, wall choices and diving claw](x3/x3-shared-13df4b.md) | 188 | 16 | 40 |
| [Nine additional small-effect actions and their release gates](x3/x3-shared-02f2de.md) | 75 | 8 | 35 |
| [Nine capsule walkouts, controller restoration and the two barrier requests](x3/x3-shared-13c3fb.md) | 78 | 10 | 15 |
| [NMI channel 0 VRAM fills and three transfer queues](x3/x3-service-7e219d.md) | 180 | 14 | 5 |
| [Normal buster slot dispatch, launch and receiver contact](x3/x3-buster-hit.md) | 442 | 21 | 12 |
| [Notor Banger volley interruption and launch offsets](x3/x3-actor-notor-banger.md) | 698 | 20 | 34 |
| [OAM source selection, palette requests and HDMA mask](x3/x3-service-7e2043.md) | 153 | 23 | 2 |
| [Occupied Ride Armor landing accepts attacks and steering while ignoring an isolated Jump](x3/x3-shared-039a5e.md) | 84 | 10 | 17 |
| [Odd opening IRQ, two channel-zero requests and scroll publication](x3/x3-shared-0884e4.md) | 111 | 9 | 4 |
| [On-foot ground dash eligibility, wall buffer and competing inputs](x3/x3-shared-04a93f.md) | 71 | 5 | 12 |
| [One free slot lets the moving defeat effect consume two draws before the periodic burst](x3/x3-shared-3fe2fc.md) | 103 | 6 | 12 |
| [One pending background anchor between primary and secondary scroll](x3/x3-shared-00dd27.md) | 58 | 11 | 6 |
| [One-shot map patch with a selectable origin](x3/x3-event-1b.md) | 366 | 16 | 19 |
| [One-shot VRAM transfer following the paired Cx4 record consumer](x3/x3-service-7e2388.md) | 23 | 5 | 2 |
| [Opening actor $07, long render entry, queue order and optional transfer](x3/x3-shared-00dd55.md) | 317 | 12 | 23 |
| [Opening flight, the two camera thresholds and a word-sized pose](x3/x3-shared-049672.md) | 46 | 9 | 5 |
| [Opening IRQ restoration, timed handoff and task $40](x3/x3-shared-0088a2.md) | 199 | 12 | 22 |
| [Opening map uploads, discarded queue entry and repeated palette setup](x3/x3-shared-009043.md) | 197 | 10 | 33 |
| [Opening palette sequence and the interrupted index push](x3/x3-shared-00832c.md) | 82 | 8 | 11 |
| [Opening scratch reset versus the menu’s full player-area clear](x3/x3-shared-008b7c.md) | 93 | 9 | 13 |
| [Opening selector, stage $11 and return from the bank-seven task](x3/x3-shared-008913.md) | 31 | 8 | 10 |
| [Opening VRAM writes and the recurring WRAM fill](x3/x3-shared-078321.md) | 62 | 6 | 5 |
| [Optional stage entry, temporary object directory and return to play](x3/x3-shared-00bf32.md) | 34 | 4 | 13 |
| [Optional stage entry, two palette requests and the three command positions](x3/x3-shared-0181d3.md) | 132 | 8 | 8 |
| [Options navigation, held-repeat timing, mode selection and six binding labels](x3/x3-shared-00ea2f.md) | 325 | 12 | 38 |
| [Ordered headroom probes and jump priority across airborne actions](x3/x3-service-04c988.md) | 330 | 28 | 17 |
| [Ordinary Acid Burst $07 launch branches, impact and linked droplets](x3/x3-pool-f7a8-07.md) | 575 | 34 | 73 |
| [Ordinary CX4 startup diagnostics and their WRAM boundaries](x3/x3-shared-05f800.md) | 269 | 9 | 54 |
| [Ordinary Frost Shield flight, rebound and grounded break](x3/x3-frost-shield.md) | 346 | 35 | 28 |
| [Ordinary player animation family and transfer selection](x3/x3-service-04a63c.md) | 165 | 21 | 31 |
| [Ordinary Tornado Fang allocation, movement and contact](x3/x3-pool-f7a8-0e.md) | 479 | 23 | 46 |
| [Owner-linked ascent and deferred slot release](x3/x3-pool-f527-13.md) | 363 | 28 | 41 |
| [Palette convergence and delayed completion in X3 boss polling](x3/x3-service-02e016.md) | 138 | 17 | 10 |
| [Parasitic Bomb carrier search, target order and steering](x3/x3-shared-019835.md) | 149 | 11 | 6 |
| [Parasitic Bomb rolling carrier gravity and collision precedence](x3/x3-shared-0198fe.md) | 17 | 4 | 4 |
| [Pause admission and the final parameterized CPU command](x3/x3-shared-008555.md) | 100 | 10 | 8 |
| [Pause close, background DMA, worker waits and optional restore lists](x3/x3-shared-00cc88.md) | 145 | 16 | 24 |
| [Pause equipment opening, cursor and page dispatch](x3/x3-pause-open.md) | 600 | 27 | 26 |
| [Pause health bar, four-point segments and the short final cell](x3/x3-shared-00d521.md) | 133 | 9 | 8 |
| [Pause life digit and the inherited carry from equipment icons](x3/x3-shared-00d451.md) | 38 | 5 | 3 |
| [Pause load groups, the stage $0E alias and the delayed restore source](x3/x3-shared-00cc03.md) | 27 | 7 | 23 |
| [Pause request $76, exchanging X and Zero during the two animations](x3/x3-shared-048d6d.md) | 95 | 22 | 21 |
| [Pause ride armor bits and independent two-row writes](x3/x3-shared-00d160.md) | 48 | 6 | 7 |
| [Pause slide edges dispatch through the current cursor twice](x3/x3-shared-00ca81.md) | 119 | 9 | 34 |
| [Pause snapshot, two restore gates and stale list entries](x3/x3-shared-00a370.md) | 126 | 9 | 19 |
| [Pause tilemap capture and the matching reverse transfer request](x3/x3-shared-00d5b9.md) | 50 | 6 | 4 |
| [Pause weapon changes release linked targets before pool cleanup](x3/x3-shared-00d6d6.md) | 128 | 13 | 7 |
| [Pause weapon row selection and four queued updates](x3/x3-shared-00c80c.md) | 408 | 28 | 56 |
| [Pause window HDMA staging and the two widths of the page selector](x3/x3-shared-00cf2e.md) | 468 | 23 | 43 |
| [Periodic defeat requests change radius before the flashes finish](x3/x3-shared-3fe34a.md) | 112 | 7 | 17 |
| [Placed extra lives use a negative parameter to remove launch speed and expiry](x3/x3-shared-01d942.md) | 171 | 5 | 24 |
| [Placed health recovery from launch through contact, belt release and slot reuse](x3/x3-shared-01d6cc.md) | 203 | 11 | 37 |
| [Player action $0C turning burst effects](x3/x3-pool-f527-0e.md) | 237 | 26 | 17 |
| [Player action $5A, a moving actor and a detaching effect](x3/x3-actor-17.md) | 321 | 29 | 45 |
| [Player action $72, charged Triad markers and the shared equipment triplet](x3/x3-shared-04a6bf.md) | 48 | 13 | 12 |
| [Player action directory, capture, alignment and checkpoint-four poses](x3/x3-shared-04823f.md) | 138 | 16 | 98 |
| [Player charge effect in small slot type $01](x3/x3-pool-f8a4-01.md) | 442 | 32 | 42 |
| [Player crossings change the background offsets after the follow pass](x3/x3-event-04.md) | 519 | 21 | 109 |
| [Player dispatch, walk startup and direction-dependent ground speed](x3/x3-player-states.md) | 448 | 26 | 23 |
| [Player effects with a Hyper Charge latch or helmet recovery marker](x3/x3-pool-f8a4-05.md) | 251 | 21 | 16 |
| [Player entry, stage coordinates and contact descriptor pairs](x3/x3-service-04b645.md) | 289 | 32 | 18 |
| [Player gravity latch and post-movement wall dust use the same water comparison](x3/x3-shared-04b162.md) | 89 | 11 | 8 |
| [Player ice carry and half-pixel floor conveyors](x3/x3-terrain-motion.md) | 186 | 16 | 11 |
| [Player palette selection, blink timing and descriptor writes](x3/x3-service-04b6d6.md) | 152 | 25 | 24 |
| [Player palette wrapper, effect reset and restored object lists](x3/x3-service-04b6d0.md) | 230 | 18 | 24 |
| [Player terrain $30 entry and $31 edges share the small effect pool](x3/x3-shared-04b209.md) | 126 | 8 | 13 |
| [Player-aligned effect at the water surface](x3/x3-pool-f527-18.md) | 348 | 28 | 23 |
| [Pool $F8D8 ID $28 return, timed hazards and restraint](x3/x3-pool-f8d8-28.md) | 948 | 43 | 143 |
| [Pose changes queue VRAM transfers for bosses and claws](x3/x3-service-04bca2.md) | 142 | 24 | 15 |
| [Press Disposer changes the main screen after the flash countdown and before checking cargo](x3/x3-shared-13d299.md) | 221 | 11 | 19 |
| [Press Disposer nozzle expiry patches eight live cells before four independent debris requests](x3/x3-shared-13d17e.md) | 117 | 8 | 12 |
| [Press Disposer pipe links and nozzle recoil](x3/x3-actor-68.md) | 407 | 26 | 35 |
| [Press Disposer projectile $1B and its four variants](x3/x3-pool-f8d8-1b.md) | 1063 | 43 | 109 |
| [Press Disposer queues two tasks and prepares the flood window before enabling it](x3/x3-shared-13d1ed.md) | 122 | 12 | 23 |
| [Press Disposer request arbitration, linked parts and flood completion](x3/x3-actor-5a.md) | 1418 | 25 | 63 |
| [Press Disposer tether links and reversal timing](x3/x3-actor-67.md) | 334 | 16 | 32 |
| [Press Disposer tether map calls and return timing](x3/x3-shared-13cfe6.md) | 776 | 39 | 98 |
| [Press Disposer water effects and the projectile owner link](x3/x3-pool-f527-2f.md) | 519 | 32 | 38 |
| [Primary scroll, follow caps and four requested limits](x3/x3-camera-scroll.md) | 400 | 34 | 12 |
| [Progress five, first checkpoint-four setup and the two task clocks](x3/x3-shared-00abde.md) | 76 | 10 | 7 |
| [Quarter-health selector bias and the idle recovery latch](x3/x3-shared-04b104.md) | 24 | 4 | 2 |
| [Ray Splasher arm emitter, independent rays and delayed trail release](x3/x3-pool-f7a8-0b.md) | 516 | 34 | 31 |
| [Ray Splasher charged emitter and child ray allocation](x3/x3-pool-f7a8-14.md) | 798 | 26 | 48 |
| [Ray Splasher projectile $1C, emitters and trailing samples](x3/x3-pool-f7a8-1c.md) | 676 | 28 | 68 |
| [Relocated NMI and IRQ dispatch, frame gates and controller sampling](x3/x3-interrupts.md) | 164 | 17 | 15 |
| [Reserve label queue and the four pause-menu callers](x3/x3-shared-00d415.md) | 709 | 21 | 115 |
| [Reset, hardware setup stream and the first task switch](x3/x3-boot-scheduler.md) | 281 | 16 | 16 |
| [Resource-offset and actor-attribute reset before stage preparation](x3/x3-shared-00b297.md) | 141 | 7 | 7 |
| [Reward result six, the reachable weights and the unused zero mask](x3/x3-shared-04d66f.md) | 22 | 7 | 3 |
| [REX-2000 creates a parent and three timed terrain writers](x3/x3-actor-3e.md) | 448 | 21 | 31 |
| [REX-2000, the fixed actor timer and the two window attempts](x3/x3-shared-03b0dc.md) | 115 | 19 | 37 |
| [Ride Armor boarding sensor, handoff and delayed script completion](x3/x3-shared-03960e.md) | 162 | 10 | 15 |
| [Ride Armor camera retention before the action pass](x3/x3-shared-03a5ec.md) | 22 | 5 | 5 |
| [Ride Armor centering walks or leaps toward a whole-pixel goal](x3/x3-shared-039f6e.md) | 270 | 13 | 52 |
| [Ride Armor contact clears four foreground columns](x3/x3-actor-3a.md) | 264 | 22 | 30 |
| [Ride Armor dash exit, 65th movement and end-script controls](x3/x3-shared-039b56.md) | 113 | 9 | 27 |
| [Ride Armor destruction phases, release routes and effect attempts](x3/x3-shared-03a4d0.md) | 162 | 29 | 29 |
| [Ride Armor dismount gate and same-visit Frog shot priority](x3/x3-shared-03a25c.md) | 220 | 8 | 35 |
| [Ride Armor double tap, Dash button and drill arbitration](x3/x3-shared-03a3b2.md) | 161 | 10 | 21 |
| [Ride Armor fall handoff, Hawk thrust, signed cap and two touchdown paths](x3/x3-shared-039d79.md) | 97 | 8 | 15 |
| [Ride Armor field modules and collection scheduling](x3/x3-pool-f49b-17.md) | 306 | 26 | 32 |
| [Ride Armor jump can integrate horizontal motion twice at takeoff](x3/x3-shared-0399b0.md) | 88 | 9 | 20 |
| [Ride Armor launcher interlock samples the previous script flag](x3/x3-shared-039b4b.md) | 45 | 3 | 13 |
| [Ride armor pilot animation follows the vehicle visit](x3/x3-shared-04a009.md) | 16 | 6 | 3 |
| [Ride Armor pilot copy, blink and final boundary checks](x3/x3-shared-03a39e.md) | 98 | 11 | 11 |
| [Ride Armor recoil snapshots, integration and grounded effects](x3/x3-shared-03a554.md) | 93 | 10 | 14 |
| [Ride Armor selector register setup, active table and 52-visit reveal](x3/x3-shared-03dae7.md) | 96 | 10 | 6 |
| [Ride Armor station admission, selection and rearming](x3/x3-ride-dock.md) | 469 | 36 | 28 |
| [Ride Armor station beam, live green samples and deployment timing](x3/x3-shared-03db75.md) | 217 | 12 | 28 |
| [Ride Armor station model icons and selection cursor](x3/x3-pool-f527-11.md) | 266 | 23 | 30 |
| [Ride Armor warning reloads the old interval and reaches destruction on visit 494](x3/x3-shared-03a4b7.md) | 54 | 7 | 6 |
| [Ride Armor water sample, persistent flood timer and gravity byte](x3/x3-shared-03a7bf.md) | 70 | 9 | 5 |
| [Ride Armor weapon $22 pairs two timed routines around the $0CC8 record](x3/x3-pool-f7a8-22.md) | 376 | 35 | 68 |
| [Ride Armor weapon attachment and promotion from $19 to $1A](x3/x3-pool-f7a8-19.md) | 415 | 41 | 44 |
| [Rolling rock motion, carrier links and delayed cleanup](x3/x3-actor-rolling-rock.md) | 690 | 29 | 38 |
| [Rolling Rock stationary smoke, displacement pairs and reused priorities](x3/x3-shared-02e572.md) | 156 | 16 | 10 |
| [Room defeat restores the owner and submits the palette request before testing player health](x3/x3-shared-3fe2d3.md) | 95 | 6 | 10 |
| [Route countdown and the three fixed-color shadows](x3/x3-shared-01819a.md) | 206 | 7 | 18 |
| [Saber wave $04 and linked follow-up $05](x3/x3-pool-f7a8-04.md) | 536 | 32 | 43 |
| [Saved-contact reconstruction and stationary impact allocation](x3/x3-service-04d757.md) | 339 | 21 | 24 |
| [Scene character palette versus pause cursor preview](x3/x3-shared-048e49.md) | 69 | 6 | 19 |
| [Scene handoff, working memory reset and task suspension](x3/x3-shared-00a52b.md) | 632 | 31 | 133 |
| [Scene phase ten, conditional fixed-color setup and the 64-byte publication limit](x3/x3-shared-07fdd6.md) | 86 | 5 | 9 |
| [Second ground arm shot, Jump priority and support-loss handoff](x3/x3-shared-0494a9.md) | 14 | 3 | 5 |
| [Secondary scroll modes, word wrap and rise completion](x3/x3-shared-00e1a3.md) | 78 | 11 | 22 |
| [Selected reserve slot, previous selection and pause transfer queue](x3/x3-shared-00c8e9.md) | 575 | 29 | 65 |
| [Selective slot cleanup at doors, Ride Armor stations and capsules](x3/x3-service-04d4c9.md) | 163 | 20 | 7 |
| [Semi-charged shot anchor, flight and two response paths](x3/x3-pool-f7a8-01.md) | 391 | 29 | 24 |
| [Seven-bit task cancellation at stage and menu transitions](x3/x3-shared-0081c0.md) | 396 | 16 | 36 |
| [Seven-step transfer with a separate task caller](x3/x3-actor-6b.md) | 118 | 13 | 21 |
| [Seventeen post-scroll requests, the two task gates and the final window crossing](x3/x3-shared-00af4a.md) | 145 | 10 | 18 |
| [Shared $F527 follower for IDs $28 and $29](x3/x3-pool-f527-28.md) | 242 | 20 | 27 |
| [Shared 15-word rotation and the separate completion poll](x3/x3-shared-13f7d6.md) | 373 | 32 | 98 |
| [Shared boss and projectile reaction at $02:DDFE](x3/x3-shared-02ddfe.md) | 398 | 22 | 100 |
| [Shared CPU command gate, implicit X fallback and deferred queue](x3/x3-shared-0084bc.md) | 761 | 17 | 151 |
| [Shared VRAM initialization during checkpoint and task changes](x3/x3-shared-0087d7.md) | 306 | 15 | 109 |
| [Shoulder eligibility, post-selection updates and the pause cleanup bridge](x3/x3-shared-04afbf.md) | 112 | 10 | 10 |
| [Side changes select resources before camera retirement](x3/x3-event-14.md) | 112 | 17 | 49 |
| [Sigma phase changes, the odd palette boundary and the virus handoff](x3/x3-shared-05979c.md) | 379 | 18 | 34 |
| [Sigma projectile subtypes, splitting and steering](x3/x3-pool-f8d8-2c.md) | 985 | 37 | 143 |
| [Signed actor offset and request admission at weapon contact](x3/x3-service-018000.md) | 82 | 11 | 7 |
| [Signed material probes and mutable scene maps](x3/x3-service-04be4f.md) | 300 | 26 | 14 |
| [Six falling sections triggered in sequence](x3/x3-actor-25.md) | 363 | 39 | 52 |
| [Six opening scroll words and the two request bytes consumed by the alternate IRQ](x3/x3-shared-008bb4.md) | 105 | 11 | 9 |
| [Sixteen display cells, the shared override and the separate prompt](x3/x3-shared-00f322.md) | 128 | 14 | 11 |
| [Slope bases resample an upper cell and can recurse through several rows](x3/x3-shared-04c7ff.md) | 116 | 10 | 9 |
| [Small effect $02 setup, lifetime and release](x3/x3-pool-f527-02.md) | 222 | 23 | 16 |
| [Small effect $33 admission, palette clock and banked word copy](x3/x3-map-animation.md) | 208 | 24 | 18 |
| [Snow Rider ice holds its terminal pose while escape and attachment continue](x3/x3-shared-08bdf5.md) | 132 | 8 | 21 |
| [Snow Rider terrain probes and pilot handoff](x3/x3-actor-snow-rider.md) | 835 | 30 | 100 |
| [Spike floor depth, ordinary side damage and the two initial X3 nonlethal surfaces](x3/x3-shared-04c8e4.md) | 143 | 6 | 16 |
| [Spinning Blade pair, reversal and final movement](x3/x3-shared-01a08f.md) | 62 | 9 | 14 |
| [Stage $06 breakable receiver and forced horizontal transfer (type 3 ID $2A)](x3/x3-actor-2a.md) | 213 | 24 | 25 |
| [Stage $0B room $5B, Zero's intervention and the saber grant](x3/x3-shared-03b23b.md) | 402 | 12 | 31 |
| [Stage $0C boss selection and the zero-HP weapon gate](x3/x3-service-04d8cf.md) | 357 | 25 | 57 |
| [Stage $0C sequence and mirrored movement](x3/x3-pool-f49b-12.md) | 532 | 32 | 60 |
| [Stage $0D position triggers for scripted movement and actor allocation](x3/x3-pool-f527-30.md) | 220 | 21 | 17 |
| [Stage 00 checkpoint 5, paired window channels and a moving argument origin](x3/x3-shared-08d53f.md) | 204 | 15 | 18 |
| [Stage 00 checkpoint 5, two staged BG2 columns and a four-visit scroll clock](x3/x3-shared-009619.md) | 268 | 13 | 13 |
| [Stage 00 dialogue sequencing and linked window requests](x3/x3-pool-f527-19.md) | 328 | 32 | 41 |
| [Stage 00 opening camera effect and asynchronous setup](x3/x3-pool-f527-12.md) | 220 | 18 | 13 |
| [Stage 00 script after checkpoint six, panel waits and effect slot pressure](x3/x3-shared-0091f2.md) | 391 | 29 | 90 |
| [Stage 00 scripted checkpoint selection](x3/x3-additional-checkpoints-00.md) | 668 | 22 | 67 |
| [Stage 01 carrier and its timed actor $4F release](x3/x3-actor-2c.md) | 402 | 30 | 28 |
| [Stage 01 checkpoint one after both doors and on restart](x3/x3-shared-009b44.md) | 601 | 15 | 23 |
| [Stage 03 scrolling BG3 overlay](x3/x3-event-1e.md) | 296 | 23 | 24 |
| [Stage 04 drain release between two NMI publications](x3/x3-shared-39b876.md) | 200 | 17 | 14 |
| [Stage 06 delayed terrain clear after a Triad Thunder field hit](x3/x3-actor-3c.md) | 431 | 22 | 29 |
| [Stage 0C weapon-triggered pickup dispenser](x3/x3-actor-65.md) | 517 | 26 | 49 |
| [Stage 0D actor $64, fixed mode $12 and the ordinary departure](x3/x3-shared-03b6c8.md) | 129 | 16 | 34 |
| [Stage 0D first trigger, scripted crossing and release of both holds](x3/x3-shared-03b3ad.md) | 94 | 13 | 23 |
| [Stage 13 actor $5F and projectile $2D window hazard](x3/x3-pool-f8d8-2d.md) | 517 | 33 | 62 |
| [Stage completion, Stage Select confirmation and the next stage](x3/x3-stage-route.md) | 1047 | 34 | 99 |
| [Stage palette lists, side selection and the two-byte update request](x3/x3-shared-00b67a.md) | 122 | 11 | 5 |
| [Stage requests through $00:84CA and the direct-page wrapper](x3/x3-shared-0084ca.md) | 583 | 33 | 116 |
| [Stage Select helmet panel, cursor lag and three ownership tests](x3/x3-shared-0384b1.md) | 279 | 10 | 16 |
| [Stage Select preview, cursor changes, arrival test and three-part transfer](x3/x3-shared-03822d.md) | 432 | 15 | 21 |
| [Stage Select shake effect requests and conditional draws](x3/x3-shared-0386e9.md) | 71 | 11 | 6 |
| [Stage Select transfer requests from weapon ownership flags](x3/x3-shared-03807d.md) | 496 | 31 | 67 |
| [Stage-end display inputs, work clear and two sixteen-byte presentation lists](x3/x3-shared-00efc9.md) | 214 | 11 | 3 |
| [Stage-entry refill, Hyper Charge threshold and the player flag pair](x3/x3-shared-00a3bc.md) | 58 | 6 | 6 |
| [Stage-zero scripted display setup and paired HDMA seeds](x3/x3-shared-009571.md) | 152 | 15 | 15 |
| [Staging worker, history copies and scheduling checkpoints](x3/x3-resource-worker.md) | 124 | 15 | 9 |
| [Startup probes the cartridge mapping before selecting the diagnostic](x3/x3-shared-00d8d2.md) | 56 | 4 | 7 |
| [Station replacement, mounting and model-specific initialization](x3/x3-shared-0395a6.md) | 26 | 7 | 5 |
| [Straight and steering projectiles from family three ID $51](x3/x3-pool-f8d8-29.md) | 830 | 33 | 118 |
| [Sub Tank placement identities, first support and the restricted item pass](x3/x3-shared-01dae1.md) | 242 | 6 | 27 |
| [Sub-tank ownership, recovery drops and pause transfer](x3/x3-sub-tanks.md) | 413 | 22 | 25 |
| [Surface jump from fall, delayed launch and the first vertical step](x3/x3-shared-0493d9.md) | 28 | 7 | 8 |
| [Symmetric main-screen mask runs during optional entry](x3/x3-shared-0180b8.md) | 90 | 6 | 8 |
| [Terrain group admission, receiver rows and delayed retirement](x3/x3-event-0c.md) | 256 | 24 | 31 |
| [Terrain probes, position restoration and contact bits](x3/x3-service-04c0f7.md) | 486 | 27 | 45 |
| [Terrain receivers, effect lists and the delayed cross-slot fragment test](x3/x3-shared-07baaa.md) | 148 | 7 | 18 |
| [The boss meter keeps 24 reserved entries for its final hide and release pass](x3/x3-shared-0392bf.md) | 176 | 6 | 9 |
| [The capsule resolves each solid before checking that piece’s expanded side box](x3/x3-shared-13c0b2.md) | 119 | 5 | 13 |
| [The capsule spends one enemy slot and the hologram reverses facing in stages $06 and $0A](x3/x3-shared-13c591.md) | 104 | 10 | 19 |
| [The eight Mavericks from a lethal pellet through the first victory dispatch](x3/x3-shared-13e398.md) | 174 | 16 | 31 |
| [The posted defeat palette task advances $0058 before both three-flash groups](x3/x3-shared-0096f6.md) | 281 | 9 | 35 |
| [The stage 04 water window, shared BG3 loads and the 255-step door drain](x3/x3-shared-39b89f.md) | 665 | 15 | 19 |
| [Three Dr. Doppler helper variants and their shared owner word](x3/x3-pool-f527-06.md) | 381 | 35 | 35 |
| [Three fixed armor records, one-time assembly setup and live pose mirroring](x3/x3-shared-00da7f.md) | 125 | 11 | 7 |
| [Three linked actors follow commands from actor $5F](x3/x3-actor-44.md) | 253 | 25 | 27 |
| [Three pending commands and the scripted Buster initialization](x3/x3-shared-04d2e1.md) | 48 | 13 | 7 |
| [Three pickup descriptor selectors and refresh timing](x3/x3-shared-01dabd.md) | 55 | 4 | 20 |
| [Three timed groups in the optional stage entry](x3/x3-actor-69.md) | 312 | 22 | 36 |
| [Title player preparation, menu cursor and acceptance shot](x3/x3-shared-008e5d.md) | 93 | 11 | 20 |
| [Title selector, reader admission and last active visit](x3/x3-service-0089f3.md) | 96 | 11 | 18 |
| [Tombort flight, wing slots and volley release](x3/x3-actor-tombort.md) | 753 | 20 | 42 |
| [Toxic Seahorse acid orbs, droplet splits and paired rebounds](x3/x3-pool-f8d8-23.md) | 816 | 42 | 123 |
| [Toxic Seahorse body dispatch and transitions](x3/x3-toxic-seahorse.md) | 615 | 38 | 67 |
| [Toxic Seahorse foreground overlap from marker admission to the upper door](x3/x3-shared-39b9fd.md) | 311 | 13 | 23 |
| [Transition callers and the two-byte command queue](x3/x3-shared-008561.md) | 353 | 17 | 62 |
| [Transition display reset, caller ordering and buffered register updates](x3/x3-shared-0085c5.md) | 596 | 34 | 156 |
| [Transition reset of object positions and one-count task yield](x3/x3-shared-0086f5.md) | 423 | 20 | 33 |
| [Trapper alarm geometry, linked lights and contact selection](x3/x3-actor-trapper.md) | 732 | 33 | 59 |
| [Trapper scanner script cache, turns and alarm heading](x3/x3-shared-01fcb5.md) | 103 | 8 | 5 |
| [Triad Thunder arc dispatch, link loss and launch](x3/x3-triad-thunder.md) | 314 | 25 | 37 |
| [Triad Thunder nodes, linked discharge and scatter](x3/x3-pool-f7a8-09.md) | 512 | 37 | 65 |
| [Tunnel Rhino charge, drill allocation and impact velocity](x3/x3-tunnel-rhino.md) | 548 | 38 | 39 |
| [Tunnel Rhino entrance, rematch and combat controller](x3/x3-actor-55.md) | 845 | 28 | 67 |
| [Tunnel Rhino recovery gate and drill reservation checks](x3/x3-service-3feb94.md) | 227 | 18 | 30 |
| [Two actor roles and a paired 32-step path](x3/x3-actor-64.md) | 433 | 18 | 61 |
| [Two effect IDs share three part handlers](x3/x3-pool-f527-1b.md) | 345 | 24 | 24 |
| [Two palette snapshots and different refill bounds for Vile and Doppler](x3/x3-shared-02dff7.md) | 88 | 8 | 2 |
| [Two player contacts drive opposite three-step patch passes](x3/x3-pool-f49b-0e.md) | 255 | 16 | 23 |
| [Two player-X thresholds schedule one transfer](x3/x3-event-11.md) | 143 | 17 | 16 |
| [Two staggered opening records, four movements and one shared palette backup](x3/x3-shared-008a40.md) | 249 | 16 | 23 |
| [Two-byte command ring and interrupt handshake](x3/x3-service-01802b.md) | 91 | 10 | 4 |
| [Two-pass layout selection and scene expansion](x3/x3-stage-variant.md) | 214 | 22 | 60 |
| [Type 1 $04 follower linked to Carry Arm in the $1818 pool](x3/x3-pool-f527-04.md) | 247 | 20 | 38 |
| [Type 1 $22 follows the Vile Mk II slot and switches its submission queue](x3/x3-pool-f527-22.md) | 534 | 36 | 44 |
| [Type 1 $38 follows a global mode and expires after 60 eligible ticks](x3/x3-pool-f527-38.md) | 295 | 31 | 44 |
| [Type 1 ID $08, parent tracking and delayed launch](x3/x3-pool-f527-08.md) | 242 | 23 | 17 |
| [Type 2 scheduling, slot allocation and release](x3/x3-event-dispatch.md) | 211 | 14 | 51 |
| [Type 3 $07 opening sequence and menu object in the first actor slot](x3/x3-actor-07.md) | 370 | 20 | 31 |
| [Type 3 $15 entrance, contact ordering and two exit paths](x3/x3-actor-15.md) | 424 | 32 | 102 |
| [Type 3 $26 vertical lift and its linked $1E motor](x3/x3-actor-26.md) | 410 | 27 | 36 |
| [Type 3 ID $01 waits on the object-load scheduler](x3/x3-actor-01.md) | 234 | 13 | 18 |
| [Unconfirmed completion setup and the separately indexed wait](x3/x3-shared-009e59.md) | 3 | 3 | 3 |
| [Unplaced BG3 scroll bands](x3/x3-event-06.md) | 128 | 17 | 8 |
| [Unplaced three-cell gate and checkpoint changes](x3/x3-event-02.md) | 115 | 17 | 16 |
| [Unproven vehicle action $2E cycles paired images and offsets the pilot](x3/x3-shared-039546.md) | 55 | 7 | 5 |
| [Unsigned vertical acceleration and the shared two-axis position update](x3/x3-shared-02d76c.md) | 909 | 21 | 82 |
| [Unused by the eight rematch pads, effect $10 action $1A](x3/x3-shared-01eccc.md) | 43 | 7 | 6 |
| [Upgraded arm core, orbiters, fusion and delayed history readers](x3/x3-pool-f7a8-1d.md) | 771 | 34 | 56 |
| [Upper and lower nonblocking materials write the player’s next fall parameters](x3/x3-shared-04c469.md) | 90 | 5 | 14 |
| [Variable task delay for the X3 pause exit and opening sequence](x3/x3-shared-00816e.md) | 319 | 28 | 40 |
| [Vehicle-linked effect with delayed coordinate tracking](x3/x3-pool-f527-2c.md) | 159 | 18 | 15 |
| [Vertical dash input, movement and stop timing](x3/x3-vertical-dash.md) | 215 | 24 | 19 |
| [Vertical drill links can abort the lift before Hell Crusher reaches the ceiling](x3/x3-shared-39b4d5.md) | 136 | 8 | 12 |
| [Victoroid Customer armor link and grenade cycle](x3/x3-actor-victoroid-customer.md) | 534 | 38 | 43 |
| [Victoroid destruction, late weapon-column choice and same-visit release](x3/x3-shared-07d508.md) | 45 | 4 | 3 |
| [Victoroid horizontal shot, previous display flag and lifetime](x3/x3-shared-04fc91.md) | 28 | 8 | 5 |
| [Victoroid subtype, evasion and horizontal shot records](x3/x3-actor-victoroid.md) | 555 | 28 | 34 |
| [Vile escape floor release chain and fall speed](x3/x3-actor-39.md) | 572 | 24 | 31 |
| [Vile exit passage orders three bursts and six foreground writes](x3/x3-shared-05aad1.md) | 46 | 6 | 8 |
| [Vile fortress access, pilot outcomes and Doppler II selection](x3/x3-doppler-route.md) | 274 | 13 | 19 |
| [Vile fortress deadline, digit scheduling and shared palette target](x3/x3-shared-05c2a5.md) | 296 | 10 | 41 |
| [Vile lift boarding edges and falling projectiles](x3/x3-actor-31.md) | 511 | 48 | 77 |
| [Vile lift falling projectiles and the linked generator at $3FEFBB](x3/x3-pool-f8d8-16.md) | 925 | 54 | 116 |
| [Vile Mk-II armor bombs, ram contact and pulse companions](x3/x3-pool-f8d8-2e.md) | 846 | 33 | 61 |
| [Vile Mk-II armor, attack allocation and pilot handoff](x3/x3-actor-63.md) | 906 | 32 | 92 |
| [Vile Mk-II pulse and its two linked effects](x3/x3-pool-f527-2e.md) | 385 | 29 | 36 |
| [Vile Mk-II ram trail, global phase and movement veto](x3/x3-shared-05b02b.md) | 106 | 9 | 8 |
| [Vile Mk-II wreck bursts, palette-dependent exit and shield clock](x3/x3-shared-05b050.md) | 92 | 8 | 10 |
| [Vile pilot bullet companion and pre-movement rush trail](x3/x3-shared-05aa37.md) | 46 | 5 | 8 |
| [Vile projectile $2B, four role tables and the five-way snare](x3/x3-pool-f8d8-2b.md) | 1094 | 45 | 141 |
| [Vile rider creation and pilot handoff](x3/x3-actor-61.md) | 758 | 31 | 201 |
| [Vile transporter solid and its link to the stage event](x3/x3-pool-f8d8-19.md) | 418 | 25 | 41 |
| [Vile's fortress armor, punch and rider handoff](x3/x3-actor-49.md) | 709 | 32 | 42 |
| [Vile's two armor handoffs, finishing hit and three pilot outcomes](x3/x3-shared-05a398.md) | 547 | 11 | 42 |
| [Virus entrance transfer order and repeated palette word](x3/x3-shared-05a00b.md) | 27 | 5 | 2 |
| [Volt Catfish charge effect in the scene pool](x3/x3-pool-f527-0d.md) | 166 | 14 | 18 |
| [Volt Catfish charge, pulse groups and wall recovery](x3/x3-volt-catfish.md) | 319 | 29 | 30 |
| [Volt Catfish projectile variants and owner links](x3/x3-pool-f8d8-27.md) | 669 | 38 | 54 |
| [Volt Catfish room gates, attack handshakes and defeat](x3/x3-actor-58.md) | 1013 | 37 | 92 |
| [Volt Kurageil missiles, spiral volleys and lower-port return](x3/x3-pool-f8d8-1a.md) | 669 | 22 | 83 |
| [Volt Kurageil port selection and return flight](x3/x3-actor-4a.md) | 1089 | 22 | 78 |
| [Volt Kurageil port transfer queue and its interrupt reader](x3/x3-shared-3cbe48.md) | 324 | 20 | 51 |
| [Walk Blaster attack and projectile submission](x3/x3-actor-walk-blaster.md) | 757 | 25 | 67 |
| [Walking shot admission and phase-preserving launch](x3/x3-service-04a32f.md) | 136 | 26 | 9 |
| [Wall Cancer drop roll, centered effect and four orientation draws](x3/x3-shared-07afba.md) | 73 | 5 | 15 |
| [Wall Cancer firing gates, linked hits and orb collisions](x3/x3-actor-wall-cancer.md) | 1053 | 37 | 50 |
| [Wall Hyper Charge restores the limit even after a failed launch](x3/x3-shared-04ae9b.md) | 50 | 8 | 6 |
| [Wall probe priority and kick effect height](x3/x3-service-04ca52.md) | 116 | 25 | 7 |
| [Wall Shock placement, patrol reversals and retirement](x3/x3-actor-wall-shock.md) | 437 | 24 | 23 |
| [Wall slide hold and shared 24-bit velocity integration](x3/x3-service-04b871.md) | 200 | 17 | 15 |
| [Wall slide, kick preparation and airborne pose handoff](x3/x3-wall-contact.md) | 333 | 36 | 18 |
| [Wall spike damage and deferred player actions](x3/x3-service-04d06f.md) | 223 | 24 | 26 |
| [Water effects, launch flags and surface checks](x3/x3-pool-f527-0c.md) | 376 | 25 | 38 |
| [Weapon energy pickup and fallback distribution](x3/x3-pool-f49b-01.md) | 358 | 16 | 46 |
| [Weapon scan bridges for Spinning Blade and charged Tornado Fang](x3/x3-shared-00f826.md) | 11 | 2 | 4 |
| [Weapon transfer lists on menu return and the fortress pilot handoff](x3/x3-shared-04dcc5.md) | 85 | 7 | 36 |
| [When a flash counter changes damage, motion or capture](x3/x3-service-02df64.md) | 442 | 35 | 29 |
| [Whole-palette brightening from the scene countdown and lethal action](x3/x3-shared-04b4bc.md) | 76 | 8 | 4 |
| [Wild Tank charge delay, shell ownership and bomb capture](x3/x3-actor-wild-tank.md) | 784 | 27 | 42 |
| [Wild Tank emergence groups and trailing dust share one effect factory](x3/x3-shared-07d312.md) | 94 | 7 | 15 |
| [Wind Turbine and width-dependent gust release](x3/x3-actor-wind-turbine.md) | 588 | 23 | 40 |
| [Window edge normalization, HDMA run lengths and four-boundary completion](x3/x3-shared-0095dc.md) | 340 | 12 | 23 |
| [Window state restoration, the skipped mask save and both station exits](x3/x3-shared-048cd4.md) | 154 | 16 | 13 |
| [Worm Seeker-R chain retirement, effect gates and item outcome](x3/x3-shared-39954c.md) | 269 | 11 | 20 |
| [Worm Seeker-R head, trail and paired shots](x3/x3-actor-27.md) | 796 | 40 | 47 |
| [Worm Seeker-R projectile $11, paired allocation and eight collision responses](x3/x3-pool-f8d8-11.md) | 428 | 34 | 59 |
| [X2 scene handlers retained outside the ordinary X3 dispatch tables](x3/x3-shared-01ed81.md) | 339 | 16 | 64 |
| [X3 Carry Arm payload, projectile $0C and linked release](x3/x3-pool-f8d8-0c.md) | 546 | 39 | 58 |
| [X3 pause slot refresh and character page handoff](x3/x3-shared-00cd6e.md) | 582 | 39 | 71 |
| [X3 VRAM request queue and bank boundary handling](x3/x3-service-00872f.md) | 115 | 17 | 11 |
| [Z-Saber action clocks, falling speed and weapon scan order](x3/x3-shared-049c1e.md) | 162 | 12 | 19 |
| [Z-Saber blade slot, alternate owner and wave emission in the $F7A8 pool](x3/x3-pool-f7a8-02.md) | 375 | 39 | 39 |
| [Z-Saber stock, action dispatch and marker timing](x3/x3-z-saber.md) | 421 | 31 | 19 |
