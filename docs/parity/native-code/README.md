# Annotated ROM routines

See [checkpoint tables and relative pointers](../native-checkpoints/README.md). Use each game's call index to find the callers of a routine and the unreviewed destinations.

Each review links the control flow to fields and pointers used by that code. The tables identify the instruction that reads or consumes each pointer and the bank assumed for a short address. The instruction listings retain the CPU address and the width of both register groups.

The local ROM verifies the instructions and pointer values. Field names and branch meanings are reviewed interpretations. See the open questions in each entry before using it as a behavioral reference.

Run `python -B tools/parity/annotated_routines.py` from XSharp with the three `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` paths set. To refresh the documentation after editing `tools/parity/native_notes`, add `--write`. The [source ranges](ranges.json) include hashes of the reviewed blocks and pointer storage. The [coverage audit](../../reverse-engineering-coverage.md) counts each file offset once per revision.

## X1

[Call index](x1-calls.md). 9,324 distinct instruction addresses covering 20,336 bytes, 789 pointer locations and 807 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [Air control, jump exits and the fall-speed limit](x1/x1-airborne-movement.md) | 312 | 21 | 13 |
| [Armored Armadillo dispatch, guard and reflected-hit routing](x1/x1-armored-armadillo.md) | 441 | 26 | 29 |
| [Boomer Kuwanger warp destinations, arrival and next action](x1/x1-boomer-kuwanger.md) | 276 | 23 | 28 |
| [Boomerang Cutter flight phases and vector commits](x1/x1-boomerang-cutter.md) | 259 | 15 | 23 |
| [Bosspider launch order and Petitpider state dispatch](x1/x1-bosspider.md) | 556 | 34 | 29 |
| [Buster countdown, release requests and weapon slot admission](x1/x1-buster-charge.md) | 281 | 26 | 15 |
| [Camera lock rectangles and directional resource crossings](x1/x1-camera-lock.md) | 224 | 28 | 53 |
| [Capsule hologram, small-pool admission and dialogue opening](x1/x1-capsule.md) | 234 | 24 | 20 |
| [Charged Shotgun Ice sled, movement limits and rider contact](x1/x1-shotgun-ice.md) | 426 | 28 | 24 |
| [Checkpoint directory, camera preload and player handoff](x1/x1-checkpoint-loader.md) | 340 | 43 | 31 |
| [Chill Penguin attack selection, recovery and hit overrides](x1/x1-chill-penguin.md) | 381 | 26 | 36 |
| [Conveyor floor correction and horizontal collision recheck](x1/x1-terrain-motion.md) | 216 | 28 | 18 |
| [Event ownership, four slot pools and proximity retirement](x1/x1-proximity.md) | 417 | 24 | 20 |
| [Extra life from drop selection to collection](x1/x1-drop-motion.md) | 401 | 24 | 17 |
| [Flame Mammoth phase transitions, attack selection and burst resumption](x1/x1-flame-mammoth.md) | 782 | 37 | 50 |
| [Floor sampling, slope resolution and center resampling](x1/x1-terrain-slopes.md) | 388 | 32 | 31 |
| [Foreground camera follow, player clipping and four delayed scroll limits](x1/x1-camera-scroll.md) | 369 | 34 | 13 |
| [Horizontal dash input, movement and recovery](x1/x1-dash-command.md) | 283 | 24 | 18 |
| [Launch Octopus attack selection and projectile allocation](x1/x1-launch-octopus.md) | 279 | 23 | 27 |
| [Native NMI, IRQ acknowledgements and three frame counters](x1/x1-interrupts.md) | 313 | 26 | 13 |
| [Player phase dispatch, retained floor contact and landing priority](x1/x1-player-states.md) | 247 | 14 | 32 |
| [Player submersion, surface marker edges and bubble allocation](x1/x1-water-surface.md) | 369 | 23 | 31 |
| [Progression gates and foreground scene substitutions](x1/x1-stage-variant.md) | 212 | 11 | 13 |
| [Rangda Bangda wall travel, player bounds and contact flags](x1/x1-rangda-bangda.md) | 329 | 28 | 16 |
| [Reset vector, register stream and first task](x1/x1-boot-scheduler.md) | 114 | 14 | 17 |
| [Ride Armor boarding, rider synchronization and ejection](x1/x1-ride-armor.md) | 447 | 22 | 18 |
| [Rolling Shield terrain transitions and opposing projectile contacts](x1/x1-rolling-shield.md) | 259 | 14 | 33 |
| [Spark Mandrill attack decisions and post-action interrupts](x1/x1-spark-mandrill.md) | 273 | 13 | 26 |
| [Sting Chameleon cloak, reveal gates and scanline transfer](x1/x1-sting-chameleon.md) | 434 | 28 | 40 |
| [Storm Eagle flight, repeat targeting and return](x1/x1-storm-eagle.md) | 233 | 17 | 15 |
| [Type 1 effect $33 palette selection, clocks and shared color transfer](x1/x1-map-animation.md) | 222 | 25 | 22 |
| [Vertical boss door from contact through scroll equality and release](x1/x1-boss-door.md) | 365 | 29 | 27 |
| [Wall slide admission, kick priority, descent and effect timing](x1/x1-wall-contact.md) | 313 | 23 | 20 |

## X2

[Call index](x2-calls.md). 9,897 distinct instruction addresses covering 21,806 bytes, 875 pointer locations and 933 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [Air dash admission, release and the grounded recovery fork](x2/x2-air-dash.md) | 457 | 37 | 38 |
| [Arm upgrade, independent Buster stocks and release routing](x2/x2-buster-storage.md) | 410 | 36 | 67 |
| [Bubble Crab attack selection and linked barrier](x2/x2-bubble-crab.md) | 252 | 22 | 29 |
| [Bubble Splash orbit, visibility and receiver contacts](x2/x2-bubble-splash-orbit.md) | 120 | 17 | 20 |
| [Camera admission, event indexing and retirement](x2/x2-proximity.md) | 498 | 32 | 32 |
| [Camera follow, edge clamps and delayed lock changes](x2/x2-camera-scroll.md) | 301 | 29 | 11 |
| [Capsule acquisition, overlay allocation and part-specific reward writes](x2/x2-capsule.md) | 350 | 34 | 24 |
| [Checkpoint lookup, camera limits and teleport handoff](x2/x2-checkpoint-loader.md) | 209 | 28 | 18 |
| [Crystal Hunter hit admission, retained enemy and frozen platform](x2/x2-crystal-hunter.md) | 360 | 32 | 20 |
| [Crystal Snail shell recovery, kick dispatch and time gates](x2/x2-crystal-snail.md) | 504 | 27 | 42 |
| [Flame Stag combat dispatch, forced choices and recoil](x2/x2-flame-stag.md) | 299 | 31 | 26 |
| [Intro horizontal hatch, item scheduling and player action handoff](x2/x2-intro-door.md) | 322 | 26 | 22 |
| [Item Tracer target scan, camera gate and release](x2/x2-item-tracer.md) | 295 | 33 | 26 |
| [Magna Centipede event routing and attack selection](x2/x2-magna-centipede.md) | 413 | 27 | 77 |
| [Morph Moth transformation and actor slot handoff](x2/x2-morph-moth.md) | 265 | 23 | 12 |
| [NMI frame handshake and two-port joypad latches](x2/x2-interrupts.md) | 207 | 21 | 17 |
| [Overdrive Ostrich blade release, aiming and slot allocation](x2/x2-overdrive-ostrich.md) | 190 | 25 | 25 |
| [Palette crossings and ordered partial row updates](x2/x2-dynamic-trigger.md) | 170 | 19 | 20 |
| [Pause close dispatch and the two mapped input samples](x2/x2-pause-return.md) | 258 | 18 | 14 |
| [Player contact damage, body armor and Giga Crush charge](x2/x2-body-giga-crush.md) | 103 | 18 | 7 |
| [Player dispatch, walk startup and ground speed selection](x2/x2-player-states.md) | 373 | 24 | 61 |
| [Player shot admission, special-weapon charge release and energy debit](x2/x2-weapon-slots.md) | 375 | 37 | 15 |
| [Reset, interrupt relocation and task startup](x2/x2-boot-scheduler.md) | 268 | 24 | 22 |
| [Roaming X-Hunter selection, child allocation and shared room setup](x2/x2-fortress-boss.md) | 280 | 22 | 28 |
| [Sea Canthller gate timing and stage 03 foreground writes](x2/x2-sea-canthller.md) | 266 | 31 | 13 |
| [Speed Burner charged displacement and preemption](x2/x2-speed-burner.md) | 228 | 20 | 22 |
| [Spin Wheel ground probes and the reference height at a ledge](x2/x2-spin-wheel.md) | 408 | 27 | 30 |
| [Stage Select cursor, map movement and stage handoff](x2/x2-stage-select.md) | 406 | 21 | 19 |
| [Strike Chain extension, pickups and return crossing](x2/x2-strike-chain.md) | 392 | 24 | 27 |
| [Wall slide admission, kick priority and jump release](x2/x2-wall-contact.md) | 435 | 19 | 25 |
| [Weapon collision, resistance lookup and Wire Sponge defeat](x2/x2-boss-damage.md) | 605 | 40 | 43 |
| [Wheel Gator arena, player switch latch and wave timing](x2/x2-wheel-gator.md) | 346 | 25 | 23 |
| [Wheel Gator scenery object and horizontal camera shake](x2/x2-gator-scroll.md) | 191 | 26 | 15 |
| [Wire Sponge attack choices and storm timing](x2/x2-wire-sponge.md) | 367 | 26 | 30 |
| [X2 floor sampling, twelve ramp profiles and material-driven horizontal motion](x2/x2-terrain-slopes.md) | 535 | 32 | 31 |

## X3

[Call index](x3-calls.md). 10,345 distinct instruction addresses covering 22,659 bytes, 816 pointer locations and 844 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [Blast Hornet targeting, return and swarm selection](x3/x3-blast-hornet.md) | 741 | 44 | 64 |
| [Blizzard Buffalo grab, wall priority and contact damage after a slam](x3/x3-blizzard-buffalo.md) | 256 | 26 | 20 |
| [Body armor damage, chip requests and the barrier effect](x3/x3-armor-shield.md) | 343 | 30 | 21 |
| [Boss and intermediate doors share a deferred player handoff](x3/x3-boss-door.md) | 489 | 25 | 27 |
| [Boss flash countdown, damage response and Blizzard Buffalo receiver changes](x3/x3-boss-damage.md) | 178 | 16 | 15 |
| [Camera event directory, slot allocation and three retirement paths](x3/x3-proximity.md) | 394 | 34 | 15 |
| [Capsule admission, chip refusals and reward selection](x3/x3-capsule.md) | 196 | 22 | 30 |
| [Charged Tornado Fang attachment, wall probe and collision records](x3/x3-tornado-fang.md) | 171 | 16 | 22 |
| [Checkpoint lookup, camera initialization and delayed top limit](x3/x3-checkpoint-loader.md) | 272 | 27 | 22 |
| [Crush Crawfish detached pincer and owner acknowledgment](x3/x3-crush-crawfish.md) | 300 | 32 | 28 |
| [Doppler I corridor patches and Doppler II stage selection](x3/x3-fortress-boss.md) | 292 | 16 | 17 |
| [Forward air dash, recovery and ordinary jump release](x3/x3-air-dash.md) | 288 | 19 | 22 |
| [Gravity Beetle orb launch, slot reuse and reflection](x3/x3-gravity-beetle.md) | 319 | 22 | 22 |
| [Hyper Charge selection, stock latches and conditional energy debit](x3/x3-hyper-charge.md) | 378 | 12 | 16 |
| [Neon Tiger charge jump, aerial claw and landing](x3/x3-neon-tiger.md) | 205 | 22 | 18 |
| [Normal buster slot dispatch, launch and receiver contact](x3/x3-buster-hit.md) | 442 | 21 | 12 |
| [Ordinary Frost Shield flight, rebound and grounded break](x3/x3-frost-shield.md) | 346 | 35 | 28 |
| [Player dispatch, walk startup and direction-dependent ground speed](x3/x3-player-states.md) | 448 | 26 | 23 |
| [Player ice carry and half-pixel floor conveyors](x3/x3-terrain-motion.md) | 186 | 16 | 11 |
| [Primary scroll, follow caps and four requested limits](x3/x3-camera-scroll.md) | 400 | 34 | 12 |
| [Relocated NMI and IRQ dispatch, frame gates and controller sampling](x3/x3-interrupts.md) | 164 | 17 | 15 |
| [Reset, hardware setup stream and the first task switch](x3/x3-boot-scheduler.md) | 281 | 16 | 16 |
| [Ride Armor station admission, selection and rearming](x3/x3-ride-dock.md) | 469 | 36 | 28 |
| [Small effect $33 admission, palette clock and banked word copy](x3/x3-map-animation.md) | 208 | 24 | 18 |
| [Toxic Seahorse body dispatch and transitions](x3/x3-toxic-seahorse.md) | 615 | 38 | 67 |
| [Triad Thunder arc dispatch, link loss and launch](x3/x3-triad-thunder.md) | 314 | 25 | 37 |
| [Tunnel Rhino charge, drill allocation and impact velocity](x3/x3-tunnel-rhino.md) | 548 | 38 | 39 |
| [Two-pass layout selection and scene expansion](x3/x3-stage-variant.md) | 214 | 22 | 60 |
| [Vertical dash input, movement and stop timing](x3/x3-vertical-dash.md) | 215 | 24 | 19 |
| [Vile fortress access, pilot outcomes and Doppler II selection](x3/x3-doppler-route.md) | 274 | 13 | 19 |
| [Volt Catfish charge, pulse groups and wall recovery](x3/x3-volt-catfish.md) | 319 | 29 | 30 |
| [Wall slide, kick preparation and airborne pose handoff](x3/x3-wall-contact.md) | 333 | 36 | 18 |
| [Z-Saber stock, action dispatch and marker timing](x3/x3-z-saber.md) | 421 | 31 | 19 |
