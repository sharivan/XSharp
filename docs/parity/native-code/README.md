# Annotated ROM routines

See [checkpoint tables and relative pointers](../native-checkpoints/README.md) and [type 2 event dispatch and placements](../native-events/README.md). Use each game's call index to find the callers of a routine and the unreviewed destinations.

Each review links the control flow to fields and pointers used by that code. The tables identify the instruction that reads or consumes each pointer and the bank assumed for a short address. The instruction listings retain the CPU address and the width of both register groups.

The local ROM verifies the instructions and pointer values. Field names and branch meanings are reviewed interpretations. See the open questions in each entry before using it as a behavioral reference.

Run `python -B tools/parity/annotated_routines.py` from XSharp with the three `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` paths set. To refresh the documentation after editing `tools/parity/native_notes`, add `--write`. The [source ranges](ranges.json) include hashes of the reviewed blocks and pointer storage. The [coverage audit](../../reverse-engineering-coverage.md) counts each file offset once per revision.

## X1

[Call index](x1-calls.md). 31,512 distinct instruction addresses covering 70,373 bytes, 3,049 pointer locations and 3,261 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [Actor $23 creates a timed type 2 emitter](x1/x1-event-12.md) | 267 | 23 | 35 |
| [Actor material probes and Crusher floor replacement](x1/x1-service-8490a0.md) | 314 | 19 | 22 |
| [Actor view flags, six pointer queues and output capacity](x1/x1-service-8280b4.md) | 396 | 26 | 27 |
| [Air control, jump exits and the fall-speed limit](x1/x1-airborne-movement.md) | 312 | 21 | 13 |
| [Airport background crossings and two-page rise](x1/x1-event-03.md) | 292 | 25 | 27 |
| [Airport camera hold after Storm Eagle is cleared](x1/x1-event-13.md) | 204 | 24 | 13 |
| [Alternate vehicle and actor passes during selector changes](x1/x1-service-80d2c1.md) | 340 | 19 | 24 |
| [Amenhopper movement, first-update order and two child pools](x1/x1-actor-amenhopper.md) | 689 | 30 | 42 |
| [Armor Soldier boarding, pursuit and pilot fire](x1/x1-actor-armor-soldier.md) | 901 | 24 | 39 |
| [Armored Armadillo animation requests and marker timing](x1/x1-service-83b9c8.md) | 352 | 16 | 18 |
| [Armored Armadillo dispatch, guard and reflected-hit routing](x1/x1-armored-armadillo.md) | 441 | 26 | 29 |
| [Background tile requests run in scheduler slot $20](x1/x1-service-80b42c.md) | 202 | 23 | 12 |
| [Batton Bone opening latch and shared effect countdown](x1/x1-actor-batton-bone.md) | 667 | 40 | 42 |
| [Batton M-501 return gates and extra-life selection](x1/x1-actor-batton-m501.md) | 570 | 32 | 27 |
| [Bee Blader's two-pass foreground edits](x1/x1-event-1b.md) | 393 | 21 | 36 |
| [Body contact, Ride Armor routing and capture damage](x1/x1-service-849b03.md) | 385 | 36 | 21 |
| [Boomer Kuwanger warp destinations, arrival and next action](x1/x1-boomer-kuwanger.md) | 276 | 23 | 28 |
| [Boomerang Cutter flight phases and vector commits](x1/x1-boomerang-cutter.md) | 259 | 15 | 23 |
| [Boots wall break and shared fragment allocation](x1/x1-service-8198f2.md) | 166 | 22 | 15 |
| [Boss gauge updates and the interrupt-driven command queue](x1/x1-service-8088cd.md) | 94 | 13 | 5 |
| [Boss victory flags and stage exit dispatch](x1/x1-boss-victory.md) | 356 | 29 | 27 |
| [Bosspider launch order and Petitpider state dispatch](x1/x1-bosspider.md) | 556 | 34 | 29 |
| [Bosspider route probes, bridge rows and turn decisions](x1/x1-service-82e0ef.md) | 347 | 25 | 22 |
| [Buster countdown, release requests and weapon slot admission](x1/x1-buster-charge.md) | 281 | 26 | 15 |
| [Camera boundary checks and paired column transfers](x1/x1-service-80b5e6.md) | 260 | 27 | 15 |
| [Camera lock placement aliases and edge requests](x1/x1-event-00.md) | 269 | 26 | 190 |
| [Camera lock rectangles and directional resource crossings](x1/x1-camera-lock.md) | 224 | 28 | 53 |
| [Camera-relative BG3 window with indirect HDMA](x1/x1-event-08.md) | 286 | 16 | 8 |
| [Capsule hologram, small-pool admission and dialogue opening](x1/x1-capsule.md) | 234 | 24 | 20 |
| [Capsule window scanline tables and HDMA channel setup](x1/x1-service-83f67e.md) | 190 | 12 | 7 |
| [Charge particle allocation, dispatch and release](x1/x1-service-819e34.md) | 147 | 16 | 12 |
| [Charged Shotgun Ice sled, movement limits and rider contact](x1/x1-shotgun-ice.md) | 426 | 28 | 24 |
| [Checkpoint directory, camera preload and player handoff](x1/x1-checkpoint-loader.md) | 340 | 43 | 31 |
| [Checkpoint-gated emitter and small effect lifetime](x1/x1-event-09.md) | 238 | 19 | 20 |
| [Chill Penguin attack selection, recovery and hit overrides](x1/x1-chill-penguin.md) | 381 | 26 | 36 |
| [Compressor pressure, plate carry and impact support](x1/x1-actor-compressor.md) | 471 | 23 | 26 |
| [Conveyor floor correction and horizontal collision recheck](x1/x1-terrain-motion.md) | 216 | 28 | 18 |
| [Crag Man landing debris, rock handoff and fragment speeds](x1/x1-actor-crag-man.md) | 655 | 29 | 31 |
| [Creeper held-state checks and retirement](x1/x1-actor-creeper.md) | 409 | 20 | 23 |
| [Dash dust admission, both player call sites and the $31 effect](x1/x1-service-819c0b.md) | 242 | 26 | 30 |
| [Dash exits, collision record timing and jump clearance](x1/x1-service-819e04.md) | 127 | 18 | 14 |
| [Dash recovery firing pose and special weapon energy admission](x1/x1-service-81942b.md) | 117 | 22 | 8 |
| [Death Rogumer Cannon firing order, contact and debris](x1/x1-actor-death-rogumer-cannon.md) | 678 | 28 | 28 |
| [Dodge Blaster firing signal, wall motion and projectile order](x1/x1-actor-dodge-blaster.md) | 389 | 23 | 34 |
| [Dynamic resource line crossings and rearming](x1/x1-event-15.md) | 215 | 16 | 38 |
| [Event ownership, four slot pools and proximity retirement](x1/x1-proximity.md) | 417 | 24 | 20 |
| [Extra life from drop selection to collection](x1/x1-drop-motion.md) | 401 | 24 | 17 |
| [Facing-dependent obstruction before walking and dashing](x1/x1-service-8499af.md) | 121 | 18 | 13 |
| [Factory spawner for regular actor $2A](x1/x1-event-1c.md) | 286 | 20 | 17 |
| [Firing pose expiry and the two player script clocks](x1/x1-service-819536.md) | 159 | 16 | 20 |
| [Flame Mammoth attack rerolls and the separate oil launch draw](x1/x1-service-879663.md) | 364 | 19 | 29 |
| [Flame Mammoth phase transitions, attack selection and burst resumption](x1/x1-flame-mammoth.md) | 782 | 37 | 50 |
| [Flame Pillar floor changes and warning slots](x1/x1-actor-flame-pillar.md) | 443 | 27 | 19 |
| [Flamer from the stage 05 crossing to the fourth link](x1/x1-actor-flamer.md) | 730 | 33 | 48 |
| [Floor sampling, slope resolution and center resampling](x1/x1-terrain-slopes.md) | 388 | 32 | 31 |
| [Foreground and background preload build sixteen rows of paired transfer records](x1/x1-service-80b58d.md) | 244 | 23 | 9 |
| [Foreground camera follow, player clipping and four delayed scroll limits](x1/x1-camera-scroll.md) | 369 | 34 | 13 |
| [Fortress encounter request and right camera limit](x1/x1-event-0c.md) | 338 | 22 | 28 |
| [Fortress gate opening and checkpoint reentry](x1/x1-event-02.md) | 341 | 24 | 26 |
| [Ground Sine Faller pursuit, contact priority and settling](x1/x1-actor-ground-sine-faller.md) | 464 | 20 | 28 |
| [Gulpfer capture, escape and bubble ownership](x1/x1-actor-gulpfer.md) | 774 | 28 | 45 |
| [Heart capacity, death completion and spare lives](x1/x1-life-cycle.md) | 548 | 26 | 38 |
| [Helmet ceiling probes, foreground mutation and redraw queue](x1/x1-service-819e97.md) | 335 | 27 | 17 |
| [Helmet-dependent pose selectors and three armor records](x1/x1-service-819588.md) | 286 | 17 | 24 |
| [Horizontal dash input, movement and recovery](x1/x1-dash-command.md) | 283 | 24 | 18 |
| [Hotarion admission, light buffers and trail lifetime](x1/x1-actor-hotarion.md) | 717 | 39 | 29 |
| [Independent camera shake channels and pulse timing](x1/x1-service-84a333.md) | 131 | 18 | 13 |
| [Intro carrier request, checkpoint and enemy reservation](x1/x1-event-0e.md) | 153 | 15 | 15 |
| [Intro highway lighting and the death fade](x1/x1-event-11.md) | 243 | 22 | 12 |
| [Iworm emergence, terrain probes and life requests](x1/x1-actor-iworm.md) | 555 | 26 | 36 |
| [Ladder Yadder timing, mirrored offsets and contact queues](x1/x1-actor-ladder-yadder.md) | 409 | 28 | 38 |
| [Launch Octopus attack selection and projectile allocation](x1/x1-launch-octopus.md) | 279 | 23 | 27 |
| [Lift Cannon support, firing and linked slots](x1/x1-actor-lift-cannon.md) | 1006 | 44 | 84 |
| [Mad Pecker population scan, attack and retained child](x1/x1-actor-mad-pecker.md) | 299 | 26 | 30 |
| [Metal Wing flight, cart admission and falling impact](x1/x1-actor-metal-wing.md) | 703 | 33 | 49 |
| [Missile receiver hit ordering and strip destruction](x1/x1-actor-missile.md) | 302 | 37 | 21 |
| [Mole Borer drill, terrain cache and vertical shake](x1/x1-actor-mole-borer.md) | 651 | 47 | 58 |
| [Native NMI, IRQ acknowledgements and three frame counters](x1/x1-interrupts.md) | 313 | 26 | 13 |
| [NMI display gates, VRAM clears and three DMA queues](x1/x1-service-8082c8.md) | 158 | 24 | 5 |
| [Object group staging and queued transfers](x1/x1-service-80b087.md) | 299 | 37 | 18 |
| [Palette program loader, destination displacement and status restoration](x1/x1-service-828011.md) | 109 | 12 | 17 |
| [Passenger stun round and rescue actor allocation](x1/x1-actor-scrap-robo.md) | 542 | 36 | 52 |
| [Pause opening, cursor search and selection on close](x1/x1-pause-open.md) | 604 | 25 | 40 |
| [Planty state transitions, Iworm allocation and debris order](x1/x1-actor-planty.md) | 281 | 30 | 25 |
| [Player crossing actions and platform group allocation](x1/x1-event-04.md) | 411 | 31 | 39 |
| [Player phase dispatch, retained floor contact and landing priority](x1/x1-player-states.md) | 247 | 14 | 32 |
| [Player submersion, surface marker edges and bubble allocation](x1/x1-water-surface.md) | 369 | 23 | 31 |
| [Pose requests and the eight-byte OBJ transfer queue](x1/x1-service-848fca.md) | 191 | 21 | 8 |
| [Power plant discharge source and delayed arc](x1/x1-event-1f.md) | 349 | 24 | 26 |
| [Power plant lighting across two corridors](x1/x1-event-21.md) | 551 | 27 | 25 |
| [Power-plant background bands and two-page transition](x1/x1-event-0d.md) | 389 | 37 | 26 |
| [Progression gates and foreground scene substitutions](x1/x1-stage-variant.md) | 212 | 11 | 13 |
| [Rangda Bangda wall travel, player bounds and contact flags](x1/x1-rangda-bangda.md) | 329 | 28 | 16 |
| [Ray Field parent, beam and contact routing](x1/x1-actor-ray-field.md) | 431 | 22 | 49 |
| [Ray Trap arming, failed shots and laser retirement](x1/x1-actor-ray-trap.md) | 369 | 26 | 26 |
| [Reserve ownership, recovery drops and pause transfer](x1/x1-sub-tanks.md) | 359 | 21 | 37 |
| [Reset vector, register stream and first task](x1/x1-boot-scheduler.md) | 114 | 14 | 17 |
| [Respawn marker admission, side test and retirement](x1/x1-event-0b.md) | 98 | 16 | 6 |
| [Ride Armor boarding, rider synchronization and ejection](x1/x1-ride-armor.md) | 447 | 22 | 18 |
| [Rolling Gabyoall patrol and transformation timing](x1/x1-actor-rolling-gabyoall.md) | 455 | 28 | 41 |
| [Rolling Shield terrain transitions and opposing projectile contacts](x1/x1-rolling-shield.md) | 259 | 14 | 33 |
| [RT-55J room and deferred Body capsule](x1/x1-event-1d.md) | 477 | 19 | 43 |
| [Scrap candidate resolves to a passenger and its attached flash](x1/x1-actor-scrap.md) | 252 | 36 | 33 |
| [Sea Attacker groups and the rising preparation effect](x1/x1-event-0f.md) | 401 | 28 | 26 |
| [Sea Attacker movement, hit response and queue selection](x1/x1-actor-sea-attacker.md) | 524 | 37 | 31 |
| [Sigma Fortress II distance thresholds and palette requests](x1/x1-event-22.md) | 94 | 15 | 12 |
| [Sine Faller spawn countdown and camera lifetime](x1/x1-event-05.md) | 196 | 31 | 23 |
| [Six button masks, remapping conflicts and weapon-switch edges](x1/x1-service-80e596.md) | 283 | 21 | 11 |
| [Sky Claw blast scheduling and the previous visibility flag](x1/x1-actor-sky-claw.md) | 357 | 21 | 22 |
| [Slide Cannon owner and independent child allocation](x1/x1-event-1e.md) | 394 | 22 | 17 |
| [Slide Cannon patrol, rider contact and laser retirement](x1/x1-actor-slide-cannon.md) | 474 | 29 | 28 |
| [Small effect 02 from allocation through retirement](x1/x1-service-84a4ab.md) | 157 | 23 | 14 |
| [Spark Mandrill attack decisions and post-action interrupts](x1/x1-spark-mandrill.md) | 273 | 13 | 26 |
| [Spark Mandrill BG3 vertical scroll clamp](x1/x1-event-10.md) | 275 | 16 | 15 |
| [Stage 08 tired idle triggers small effect $31/07](x1/x1-service-819e45.md) | 244 | 24 | 18 |
| [Stage command lookup, map writes and paired transfer records](x1/x1-service-848000.md) | 521 | 28 | 31 |
| [Stage palette selection and restoration after capsule dialogue](x1/x1-service-80b4f3.md) | 149 | 21 | 7 |
| [Stage Select cursor, confirmation and stage handoff](x1/x1-stage-route.md) | 454 | 26 | 48 |
| [Sting Chameleon cloak, reveal gates and scanline transfer](x1/x1-sting-chameleon.md) | 434 | 28 | 40 |
| [Storm Eagle flight, repeat targeting and return](x1/x1-storm-eagle.md) | 233 | 17 | 15 |
| [Storm Eagle room crossing, camera lock and slot retries](x1/x1-event-20.md) | 96 | 19 | 11 |
| [Two-stage activation of the segmented enemy and its camera bounds](x1/x1-event-14.md) | 779 | 41 | 49 |
| [Type 1 effect $33 palette selection, clocks and shared color transfer](x1/x1-map-animation.md) | 222 | 25 | 22 |
| [Type 2 slot dispatch, retirement and camera admission](x1/x1-event-dispatch.md) | 408 | 26 | 52 |
| [Unplaced camera lock and interrupted setup](x1/x1-event-0a.md) | 135 | 15 | 15 |
| [Unplaced camera window event and its six-byte descriptor](x1/x1-event-01.md) | 118 | 21 | 3 |
| [Unplaced proximity spawner for Launch Octopus](x1/x1-event-06.md) | 270 | 24 | 17 |
| [Unplaced proximity trigger for actor $02](x1/x1-event-07.md) | 252 | 25 | 21 |
| [Vertical boss door from contact through scroll equality and release](x1/x1-boss-door.md) | 365 | 29 | 27 |
| [Victory exit request, centering and departure timing](x1/x1-service-8196dc.md) | 257 | 31 | 32 |
| [Wall kick side selection, break flags and effect offsets](x1/x1-service-849a24.md) | 242 | 15 | 20 |
| [Wall slide admission, kick priority, descent and effect timing](x1/x1-wall-contact.md) | 313 | 23 | 20 |

## X2

[Call index](x2-calls.md). 37,574 distinct instruction addresses covering 84,041 bytes, 3,814 pointer locations and 3,561 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [Actor overlap supplies a wall-kick side to the player](x2/x2-service-08d651.md) | 121 | 13 | 20 |
| [Air dash admission, release and the grounded recovery fork](x2/x2-air-dash.md) | 457 | 37 | 38 |
| [Animation selection, countdown and relative loops](x2/x2-service-08c690.md) | 130 | 18 | 18 |
| [Arm upgrade, independent Buster stocks and release routing](x2/x2-buster-storage.md) | 410 | 36 | 67 |
| [Bar Waying linkage, contact and destruction](x2/x2-actor-bar-waying.md) | 701 | 32 | 46 |
| [Barite Laser mounts, firing delays and beam release](x2/x2-actor-barite-laser.md) | 636 | 49 | 77 |
| [Barrier Attacker patrol, field lock and death requests](x2/x2-actor-barrier-attacker.md) | 804 | 43 | 45 |
| [Beetron linked encounter and terrain exits](x2/x2-actor-beetron.md) | 1037 | 39 | 55 |
| [Blecker side contact and delayed projectile targeting](x2/x2-actor-blecker.md) | 396 | 25 | 32 |
| [Blecker spotlight sweep, alarm retention and slot order](x2/x2-actor-blecker-spotlight.md) | 332 | 20 | 16 |
| [Bubble Crab attack selection and linked barrier](x2/x2-bubble-crab.md) | 252 | 22 | 29 |
| [Bubble Crab body palette staging and full CGRAM transfer](x2/x2-service-07d081.md) | 176 | 17 | 8 |
| [Bubble Crab shield edge runs and BG2 transfer](x2/x2-service-07cff4.md) | 234 | 21 | 9 |
| [Bubble Splash orbit, visibility and receiver contacts](x2/x2-bubble-splash-orbit.md) | 120 | 17 | 20 |
| [Camera admission, event indexing and retirement](x2/x2-proximity.md) | 498 | 32 | 32 |
| [Camera admission, six slot queues and restored-list displacement](x2/x2-service-00d834.md) | 296 | 24 | 17 |
| [Camera follow, edge clamps and delayed lock changes](x2/x2-camera-scroll.md) | 301 | 29 | 11 |
| [Camera region selection, ordered limit writes and retirement](x2/x2-event-00.md) | 215 | 28 | 32 |
| [Camera window table and six-byte descriptor](x2/x2-event-01.md) | 118 | 15 | 3 |
| [Cannon Driver firing order and projectile slot reuse](x2/x2-actor-cannon-driver.md) | 756 | 34 | 55 |
| [Capsule acquisition, overlay allocation and part-specific reward writes](x2/x2-capsule.md) | 350 | 34 | 24 |
| [Checkpoint lookup, camera limits and teleport handoff](x2/x2-checkpoint-loader.md) | 209 | 28 | 18 |
| [Checkpoint marker admission, axis tests and retirement](x2/x2-event-0b.md) | 227 | 24 | 14 |
| [Checkpoint-zero burst and child attachment checks](x2/x2-event-09.md) | 198 | 17 | 17 |
| [Chop Register state, room limits and projected contacts](x2/x2-actor-chop-register.md) | 1071 | 59 | 122 |
| [Crash Roader wall kicks, dust and fragment attempts](x2/x2-actor-crash-roader.md) | 480 | 28 | 66 |
| [Croaker Hopper body, companion handoff and volley slots](x2/x2-actor-croaker-hopper.md) | 1164 | 31 | 138 |
| [Crossing direction and resource selection](x2/x2-event-15.md) | 261 | 29 | 51 |
| [Crystal Hunter hit admission, retained enemy and frozen platform](x2/x2-crystal-hunter.md) | 360 | 32 | 20 |
| [Crystal Snail checkpoint 4 and player state $18](x2/x2-additional-checkpoints-06.md) | 361 | 24 | 28 |
| [Crystal Snail ice block initialization and shared state](x2/x2-event-11.md) | 401 | 13 | 21 |
| [Crystal Snail shell recovery, kick dispatch and time gates](x2/x2-crystal-snail.md) | 504 | 27 | 42 |
| [Crystal Snail shell rotation and six-record transfer queue](x2/x2-service-07bdc6.md) | 321 | 20 | 14 |
| [Disk Boy 08, shield handoff and the remaining flight budget](x2/x2-actor-disk-boy08.md) | 1287 | 51 | 146 |
| [Enemy-clear gate and timed map replacement](x2/x2-event-02.md) | 145 | 19 | 18 |
| [Fishern tracking overlap and timed child spawning](x2/x2-actor-fishern.md) | 797 | 27 | 72 |
| [Flame Stag combat dispatch, forced choices and recoil](x2/x2-flame-stag.md) | 299 | 31 | 26 |
| [Garakuta Robot repair links and terminal weapon-energy drops](x2/x2-actor-garakuta-robot.md) | 586 | 25 | 54 |
| [Gas Pipe ignition and first-overlap priority](x2/x2-actor-gas-pipe.md) | 534 | 28 | 42 |
| [Ground dash entry, movement budget and auxiliary slot gates](x2/x2-service-08ba64.md) | 265 | 20 | 19 |
| [Hanged Reploid defeat, drops and fragment scheduling](x2/x2-actor-hanged-reploid.md) | 457 | 20 | 32 |
| [Held direction and horizontal speed in jumps, falls and airborne arm shots](x2/x2-service-08beb3.md) | 290 | 21 | 30 |
| [Helmet sheet selection and the three fixed armor slots](x2/x2-service-08b97c.md) | 222 | 20 | 28 |
| [Inclusive receiver and candidate hitbox overlap](x2/x2-service-08d865.md) | 160 | 26 | 7 |
| [Installer terrain patches, breakable receivers and destruction slots](x2/x2-actor-installer.md) | 454 | 20 | 30 |
| [Intro five-item batches and delayed group activation](x2/x2-event-06.md) | 355 | 23 | 18 |
| [Intro hatch map writes and clipped tile updates](x2/x2-service-01de92.md) | 322 | 24 | 29 |
| [Intro horizontal hatch, item scheduling and player action handoff](x2/x2-intro-door.md) | 322 | 26 | 22 |
| [Item Tracer target scan, camera gate and release](x2/x2-item-tracer.md) | 295 | 33 | 26 |
| [Jelly Seeker companion, alternating visibility and death sequence](x2/x2-actor-jelly-seeker.md) | 537 | 31 | 46 |
| [Jump admission, walking impulses and first displacement](x2/x2-service-08b9c8.md) | 323 | 27 | 41 |
| [Magna Centipede event routing and attack selection](x2/x2-magna-centipede.md) | 413 | 27 | 77 |
| [Magna Centipede facing, launch signs and tail animation requests](x2/x2-service-04b394.md) | 119 | 14 | 24 |
| [Magna Centipede hit response and tail fragment slots](x2/x2-service-04b2eb.md) | 289 | 31 | 29 |
| [Mecha Arm chain construction, target priority and reverse teardown](x2/x2-actor-mecha-arm.md) | 657 | 22 | 51 |
| [Morgun movement, shot slots and flame contact](x2/x2-actor-morgun.md) | 581 | 33 | 44 |
| [Morph Moth transformation and actor slot handoff](x2/x2-morph-moth.md) | 265 | 23 | 12 |
| [NMI fixed fills and three VRAM transfer queues](x2/x2-service-7e219d.md) | 250 | 27 | 8 |
| [NMI frame handshake and two-port joypad latches](x2/x2-interrupts.md) | 207 | 21 | 17 |
| [NMI object and palette DMA with seven HDMA descriptors](x2/x2-service-7e2043.md) | 195 | 22 | 4 |
| [One-shot map commands and display boundaries](x2/x2-event-1b.md) | 570 | 29 | 25 |
| [One-time eligibility check and camera lock past the event X](x2/x2-event-13.md) | 93 | 17 | 6 |
| [Opening marker admission and deferred controller allocation](x2/x2-event-07.md) | 243 | 25 | 13 |
| [Opening sequence checkpoint selection and event handoff](x2/x2-additional-checkpoints-00.md) | 787 | 19 | 78 |
| [Opening-stage controller batch and slot retry](x2/x2-event-05.md) | 114 | 18 | 8 |
| [Opening-stage repeat spawner and linked moving actor](x2/x2-event-03.md) | 320 | 26 | 22 |
| [Ordered sprite packing, C4 submission and conditional OAM staging](x2/x2-service-00d25a.md) | 332 | 32 | 39 |
| [Overdrive Ostrich and the two extra stage 07 checkpoint selectors](x2/x2-additional-checkpoints-07.md) | 471 | 24 | 46 |
| [Overdrive Ostrich blade release, aiming and slot allocation](x2/x2-overdrive-ostrich.md) | 190 | 25 | 25 |
| [Overdrive Ostrich lower-route background switch](x2/x2-event-0e.md) | 305 | 31 | 22 |
| [Palette crossings and ordered partial row updates](x2/x2-dynamic-trigger.md) | 170 | 19 | 20 |
| [Palette descriptor copying and caller status](x2/x2-service-018011.md) | 257 | 21 | 57 |
| [Pararoid R-5 capture, input edges and detached wall recovery](x2/x2-actor-pararoid-r5.md) | 622 | 28 | 37 |
| [Pararoid S-38 magnetic field, chassis jumps and scrap launch](x2/x2-actor-pararoid-s38.md) | 897 | 26 | 66 |
| [Pararoid V-1 flight carry and lethal drop selection](x2/x2-actor-pararoid-v1.md) | 340 | 28 | 39 |
| [Pause close dispatch and the two mapped input samples](x2/x2-pause-return.md) | 258 | 18 | 14 |
| [Pause opening, cursor routing and deferred equipment changes](x2/x2-pause-open.md) | 565 | 31 | 41 |
| [Player contact damage, body armor and Giga Crush charge](x2/x2-body-giga-crush.md) | 103 | 18 | 7 |
| [Player dispatch, walk startup and ground speed selection](x2/x2-player-states.md) | 373 | 24 | 61 |
| [Player release requests and Flame Stag impact ordering](x2/x2-service-08dc3c.md) | 385 | 19 | 31 |
| [Player shot admission, special-weapon charge release and energy debit](x2/x2-weapon-slots.md) | 375 | 37 | 15 |
| [Pose upload requests and the eight-byte VRAM queue](x2/x2-service-08c9b8.md) | 99 | 20 | 8 |
| [Refleczer beam allocation, reflection and trail ownership](x2/x2-actor-refleczer.md) | 338 | 19 | 34 |
| [Request selection, transfer cursor and port acknowledgement](x2/x2-service-008457.md) | 156 | 14 | 10 |
| [Reset, interrupt relocation and task startup](x2/x2-boot-scheduler.md) | 268 | 24 | 22 |
| [Rideroid G armor arbitration and mounted recoil](x2/x2-actor-rideroid-g.md) | 450 | 28 | 22 |
| [Rightod attachment and lightning selection](x2/x2-actor-rightod.md) | 623 | 41 | 50 |
| [Road Rider attachment and bouncing projectile](x2/x2-actor-road-rider.md) | 569 | 35 | 42 |
| [Roaming X-Hunter selection, child allocation and shared room setup](x2/x2-fortress-boss.md) | 280 | 22 | 28 |
| [Sabottein growth, collision and delayed population release](x2/x2-actor-sabottein.md) | 474 | 26 | 31 |
| [Saved firing pose, initial muzzle position and X-only buster tracking](x2/x2-service-01892b.md) | 217 | 19 | 21 |
| [Scrambler admission, rotor release and Crystal Hunter reflection](x2/x2-actor-scrambler.md) | 839 | 46 | 52 |
| [Sea Canthller gate timing and stage 03 foreground writes](x2/x2-sea-canthller.md) | 266 | 31 | 13 |
| [Sea Canthller part allocation, breakage and drifting debris](x2/x2-actor-sea-canthller.md) | 505 | 20 | 20 |
| [Shot admission and fixed firing poses by player state](x2/x2-service-08b79a.md) | 239 | 28 | 19 |
| [Shot-pose expiry, animation phase and ladder movement](x2/x2-service-08b957.md) | 224 | 17 | 20 |
| [Side material dispatch and the nonblocking stop result](x2/x2-service-08ceb5.md) | 107 | 18 | 69 |
| [Six acceleration variants share signed two-axis displacement](x2/x2-service-00d98d.md) | 250 | 12 | 17 |
| [Sky Farmer rotor damage and falling body](x2/x2-actor-sky-farmer.md) | 404 | 23 | 26 |
| [Slidame body ownership and the two attachment paths](x2/x2-actor-slidame.md) | 1191 | 28 | 63 |
| [Sole Solar rider motion, linked slots and attack phases](x2/x2-actor-sole-solar.md) | 1002 | 31 | 54 |
| [Solid actor push, floor squeeze and platform carry](x2/x2-service-08cc7f.md) | 140 | 21 | 3 |
| [Spare lives, heart grants and death recovery](x2/x2-life-cycle.md) | 538 | 27 | 40 |
| [Spatial request entry and signed horizontal displacement](x2/x2-service-00851e.md) | 49 | 7 | 3 |
| [Speed Burner charged displacement and preemption](x2/x2-speed-burner.md) | 228 | 20 | 22 |
| [Spin Wheel ground probes and the reference height at a ledge](x2/x2-spin-wheel.md) | 408 | 27 | 30 |
| [Stage 03 scene loads for checkpoint records 4 and 5](x2/x2-additional-checkpoints-03.md) | 487 | 25 | 50 |
| [Stage 05 scripted checkpoint selection](x2/x2-additional-checkpoints-05.md) | 595 | 28 | 60 |
| [Stage 07 vertical BG2 switch and two-page rise](x2/x2-event-0f.md) | 219 | 26 | 22 |
| [Stage 12 transport pads and rematch checkpoints](x2/x2-additional-checkpoints-12.md) | 574 | 34 | 43 |
| [Stage Select cursor, map movement and stage handoff](x2/x2-stage-select.md) | 406 | 21 | 19 |
| [Stage Select return, confirmation and replay routing](x2/x2-stage-route.md) | 448 | 30 | 31 |
| [Strike Chain extension, pickups and return crossing](x2/x2-strike-chain.md) | 392 | 24 | 27 |
| [Strike Chain facing, gun alignment and release](x2/x2-service-019bcf.md) | 242 | 25 | 27 |
| [Strike Chain rope coordinates and link lifetime](x2/x2-service-019abf.md) | 195 | 19 | 18 |
| [Sub-tank ownership, full-HP drops and pause transfer](x2/x2-sub-tanks.md) | 410 | 27 | 20 |
| [Terrain material probes and the two-pass scene loader](x2/x2-service-08cb60.md) | 272 | 24 | 21 |
| [Tiranos patrol, timed spawns and projectile ownership](x2/x2-actor-tiranos.md) | 1058 | 70 | 68 |
| [Tubamail S release, slot accounting and child retirement](x2/x2-actor-tubamail-s.md) | 614 | 31 | 33 |
| [Two-byte command ring and NMI acknowledgement gate](x2/x2-service-008549.md) | 85 | 12 | 8 |
| [Type 2 camera admission, slot dispatch and retirement](x2/x2-event-dispatch.md) | 377 | 25 | 49 |
| [Type 3 defaults, resource lookup and slot reuse](x2/x2-service-00da22.md) | 391 | 40 | 24 |
| [Unplaced BG2 controller with two rising pages](x2/x2-event-0d.md) | 307 | 28 | 23 |
| [Unplaced camera lock with overlapping call targets](x2/x2-event-0a.md) | 55 | 11 | 11 |
| [Unplaced crossing controller and directional actions](x2/x2-event-04.md) | 416 | 35 | 41 |
| [Unplaced Wire Sponge constructor and enemy pool reset](x2/x2-event-14.md) | 282 | 24 | 24 |
| [Victory admission, player departure and stage routing](x2/x2-boss-victory.md) | 747 | 32 | 64 |
| [Wall slide admission, kick priority and jump release](x2/x2-wall-contact.md) | 435 | 19 | 25 |
| [Weapon collision, resistance lookup and Wire Sponge defeat](x2/x2-boss-damage.md) | 605 | 40 | 43 |
| [WeatherSeed release, failed hatches and debris allocation](x2/x2-actor-weather-seed.md) | 362 | 22 | 37 |
| [Wheel Gator arena, player switch latch and wave timing](x2/x2-wheel-gator.md) | 346 | 25 | 23 |
| [Wheel Gator scenery object and horizontal camera shake](x2/x2-gator-scroll.md) | 191 | 26 | 15 |
| [Wheel Gator sunset timer and duplicate retirement](x2/x2-event-12.md) | 449 | 25 | 11 |
| [Wire Sponge attack choices and storm timing](x2/x2-wire-sponge.md) | 367 | 26 | 30 |
| [Wire Sponge background transitions and re-entry](x2/x2-event-0c.md) | 433 | 27 | 31 |
| [X2 floor sampling, twelve ramp profiles and material-driven horizontal motion](x2/x2-terrain-slopes.md) | 535 | 32 | 31 |

## X3

[Call index](x3-calls.md). 40,257 distinct instruction addresses covering 89,303 bytes, 3,919 pointer locations and 3,468 field descriptions. Descriptions can refer to the same field in different contexts.

| Review | Instructions | Fields | Pointers |
| --- | ---: | ---: | ---: |
| [Atareeter state dispatch, linked weapon response and recovery](x3/x3-actor-atareeter.md) | 765 | 31 | 90 |
| [BG2 half-speed reset at the camera boundary](x3/x3-event-1f.md) | 146 | 18 | 10 |
| [Blady blade latch, dust ownership and bomb capture](x3/x3-actor-blady.md) | 489 | 35 | 62 |
| [Blast Hornet targeting, return and swarm selection](x3/x3-blast-hornet.md) | 741 | 44 | 64 |
| [Blizzard Buffalo defeat and the two stage exit timers](x3/x3-boss-victory.md) | 562 | 48 | 80 |
| [Blizzard Buffalo grab, wall priority and contact damage after a slam](x3/x3-blizzard-buffalo.md) | 256 | 26 | 20 |
| [Blizzard Buffalo snowfall and turbine shutdown](x3/x3-event-03.md) | 625 | 29 | 30 |
| [Body armor damage, chip requests and the barrier effect](x3/x3-armor-shield.md) | 343 | 30 | 21 |
| [Boss and intermediate doors share a deferred player handoff](x3/x3-boss-door.md) | 489 | 25 | 27 |
| [Boss flash countdown, damage response and Blizzard Buffalo receiver changes](x3/x3-boss-damage.md) | 178 | 16 | 15 |
| [Buffalo BG3 transfer and re-entry timing](x3/x3-event-09.md) | 379 | 27 | 29 |
| [Buffalo movement effects and the small-slot allocator](x3/x3-service-03cde0.md) | 159 | 21 | 15 |
| [Camera event directory, slot allocation and three retirement paths](x3/x3-proximity.md) | 394 | 34 | 15 |
| [Camera lock rectangles, edge commands and release order](x3/x3-event-00.md) | 235 | 33 | 43 |
| [Camera window table and channel alignment](x3/x3-event-01.md) | 152 | 16 | 3 |
| [Camera-clipped windows and the Toxic Seahorse door hold](x3/x3-event-07.md) | 535 | 36 | 34 |
| [Capsule admission, chip refusals and reward selection](x3/x3-capsule.md) | 196 | 22 | 30 |
| [Carry Arm arena and scripted player centering](x3/x3-actor-carry-arm.md) | 544 | 33 | 39 |
| [Caterkiller patrol, tread scheduling and bomb capture](x3/x3-actor-caterkiller.md) | 759 | 35 | 55 |
| [Charge release and stored-shot blink preservation](x3/x3-service-04ad76.md) | 298 | 19 | 24 |
| [Charged Tornado Fang attachment, wall probe and collision records](x3/x3-tornado-fang.md) | 171 | 16 | 22 |
| [Checkpoint direction and one-time admission](x3/x3-event-0b.md) | 239 | 23 | 14 |
| [Checkpoint lookup, camera initialization and delayed top limit](x3/x3-checkpoint-loader.md) | 272 | 27 | 22 |
| [Crablaster contact and discharge routing](x3/x3-actor-crablaster.md) | 682 | 33 | 39 |
| [Crush Crawfish detached pincer and owner acknowledgment](x3/x3-crush-crawfish.md) | 300 | 32 | 28 |
| [Dash effect $0B allocation, scheduling and retirement](x3/x3-service-04b497.md) | 186 | 26 | 15 |
| [Deferred object loads and scatter transfers at boss transitions](x3/x3-service-00b1dc.md) | 303 | 31 | 23 |
| [Direction bits and signed word transforms for X3 weapons](x3/x3-service-018ca4.md) | 230 | 26 | 22 |
| [Door panels update the world before queuing visible tile rows](x3/x3-service-01e317.md) | 382 | 26 | 13 |
| [Doppler I corridor changes and queued map updates](x3/x3-event-21.md) | 513 | 31 | 21 |
| [Doppler I corridor patches and Doppler II stage selection](x3/x3-fortress-boss.md) | 292 | 16 | 17 |
| [Doppler II alternate checkpoint selection and reload](x3/x3-additional-checkpoints-14.md) | 483 | 28 | 27 |
| [Doppler III rematch pads and the separate checkpoint 7 route](x3/x3-additional-checkpoints-12.md) | 666 | 34 | 62 |
| [Drill Waying bit retention and hub return](x3/x3-actor-drill-waying.md) | 662 | 28 | 44 |
| [Drimole-W patrol, independent lob effect and projectile retirement](x3/x3-actor-drimole-w.md) | 592 | 24 | 98 |
| [Dynamic background rise and camera ascent](x3/x3-event-20.md) | 941 | 41 | 66 |
| [Earth Commander rotor loss, landing probes and wall reversal](x3/x3-actor-earth-commander.md) | 707 | 18 | 44 |
| [Escanail patrol, shell transitions and platform contacts](x3/x3-actor-escanail.md) | 594 | 24 | 28 |
| [Fixed firing poses, shot limits and deferred actions](x3/x3-service-04a407.md) | 178 | 30 | 17 |
| [Forward air dash, recovery and ordinary jump release](x3/x3-air-dash.md) | 288 | 19 | 22 |
| [Ganseki Carrier links, mine release and hidden replacement movement](x3/x3-actor-ganseki-carrier.md) | 761 | 29 | 61 |
| [Giant Dam current, motor cutoffs and spray allocation](x3/x3-event-0e.md) | 192 | 27 | 18 |
| [Gravity Beetle BG2 transfers and alternating scroll](x3/x3-event-05.md) | 188 | 30 | 21 |
| [Gravity Beetle orb launch, slot reuse and reflection](x3/x3-gravity-beetle.md) | 319 | 22 | 22 |
| [Ground jump speed selection and recovery input windows](x3/x3-service-04a6fe.md) | 148 | 15 | 15 |
| [Hamma Hamma defeat and entrance effects](x3/x3-actor-hamma-hamma.md) | 1930 | 81 | 183 |
| [Hangerter, the Intro scene owner and the suspended Chimera](x3/x3-actor-hangerter.md) | 531 | 23 | 54 |
| [Hanging rock release, terrain replacement and impact queue](x3/x3-actor-hanging-rock.md) | 728 | 22 | 37 |
| [Head Gunner Custom mortar timing, aim and slot reuse](x3/x3-actor-head-gunner-customer.md) | 444 | 19 | 21 |
| [Head Gunner firing, receiver order and Parasitic Bomb links](x3/x3-actor-head-gunner.md) | 545 | 29 | 31 |
| [Heart Tank capacity, extra lives and death recovery](x3/x3-life-cycle.md) | 568 | 35 | 38 |
| [Helit flight, child dispatch and missile impact ordering](x3/x3-actor-helit.md) | 819 | 43 | 57 |
| [Hell Crusher arm links, drill extension and slot pressure](x3/x3-actor-hell-crusher.md) | 758 | 29 | 54 |
| [Hotareeca room gates, helper links and projectile receivers](x3/x3-actor-hotareeca.md) | 1067 | 47 | 78 |
| [Hyper Charge selection, stock latches and conditional energy debit](x3/x3-hyper-charge.md) | 378 | 12 | 16 |
| [Ice De Voux shell release and shard timing](x3/x3-actor-ice-de-voux.md) | 556 | 25 | 35 |
| [Intro fade, transfer waits and background tracking](x3/x3-event-0f.md) | 276 | 33 | 30 |
| [Intro fixed-color pulse and camera signal](x3/x3-event-0d.md) | 100 | 15 | 12 |
| [Iwan de Voux placement, hanging pieces and first fall](x3/x3-actor-iwan-de-voux.md) | 507 | 27 | 32 |
| [Ladder entry, signed climbing motion and the lethal-contact action](x3/x3-service-04a89d.md) | 332 | 12 | 22 |
| [Ladder-body mount probes and signed horizontal alignment](x3/x3-service-04b723.md) | 88 | 12 | 9 |
| [Landing shake resets one camera axis and its phase clock](x3/x3-service-04d5a2.md) | 183 | 13 | 14 |
| [Meta Capsule launch, owner loss and late floor detachment](x3/x3-actor-meta-capsule.md) | 1352 | 60 | 105 |
| [Mine Tortoise return width and failed effect requests](x3/x3-actor-mine-tortoise.md) | 676 | 24 | 29 |
| [Mud Pourer ownership and vehicle contact](x3/x3-actor-mud-pourer.md) | 606 | 46 | 75 |
| [Neon Tiger charge jump, aerial claw and landing](x3/x3-neon-tiger.md) | 205 | 22 | 18 |
| [Neon Tiger flag and one-shot camera limit request](x3/x3-event-13.md) | 46 | 16 | 12 |
| [NMI channel 0 VRAM fills and three transfer queues](x3/x3-service-7e219d.md) | 180 | 14 | 5 |
| [Normal buster slot dispatch, launch and receiver contact](x3/x3-buster-hit.md) | 442 | 21 | 12 |
| [Notor Banger volley interruption and launch offsets](x3/x3-actor-notor-banger.md) | 698 | 20 | 34 |
| [OAM source selection, palette requests and HDMA mask](x3/x3-service-7e2043.md) | 153 | 23 | 2 |
| [One-shot map patch with a selectable origin](x3/x3-event-1b.md) | 366 | 16 | 19 |
| [Ordered headroom probes and jump priority across airborne actions](x3/x3-service-04c988.md) | 330 | 28 | 17 |
| [Ordinary Frost Shield flight, rebound and grounded break](x3/x3-frost-shield.md) | 346 | 35 | 28 |
| [Ordinary player animation family and transfer selection](x3/x3-service-04a63c.md) | 165 | 21 | 31 |
| [Palette convergence and delayed completion in X3 boss polling](x3/x3-service-02e016.md) | 138 | 17 | 10 |
| [Pause equipment opening, cursor and page dispatch](x3/x3-pause-open.md) | 600 | 27 | 26 |
| [Player crossings change the background offsets after the follow pass](x3/x3-event-04.md) | 519 | 21 | 109 |
| [Player dispatch, walk startup and direction-dependent ground speed](x3/x3-player-states.md) | 448 | 26 | 23 |
| [Player entry, stage coordinates and contact descriptor pairs](x3/x3-service-04b645.md) | 289 | 32 | 18 |
| [Player ice carry and half-pixel floor conveyors](x3/x3-terrain-motion.md) | 186 | 16 | 11 |
| [Player palette selection, blink timing and descriptor writes](x3/x3-service-04b6d6.md) | 152 | 25 | 24 |
| [Player palette wrapper, effect reset and restored object lists](x3/x3-service-04b6d0.md) | 230 | 18 | 24 |
| [Pose changes queue VRAM transfers for bosses and claws](x3/x3-service-04bca2.md) | 142 | 24 | 15 |
| [Primary scroll, follow caps and four requested limits](x3/x3-camera-scroll.md) | 400 | 34 | 12 |
| [Relocated NMI and IRQ dispatch, frame gates and controller sampling](x3/x3-interrupts.md) | 164 | 17 | 15 |
| [Reset, hardware setup stream and the first task switch](x3/x3-boot-scheduler.md) | 281 | 16 | 16 |
| [Ride Armor station admission, selection and rearming](x3/x3-ride-dock.md) | 469 | 36 | 28 |
| [Rolling rock motion, carrier links and delayed cleanup](x3/x3-actor-rolling-rock.md) | 690 | 29 | 38 |
| [Saved-contact reconstruction and stationary impact allocation](x3/x3-service-04d757.md) | 339 | 21 | 24 |
| [Selective slot cleanup at doors, Ride Armor stations and capsules](x3/x3-service-04d4c9.md) | 163 | 20 | 7 |
| [Side changes select resources before camera retirement](x3/x3-event-14.md) | 112 | 17 | 49 |
| [Signed actor offset and request admission at weapon contact](x3/x3-service-018000.md) | 82 | 11 | 7 |
| [Signed material probes and mutable scene maps](x3/x3-service-04be4f.md) | 300 | 26 | 14 |
| [Small effect $33 admission, palette clock and banked word copy](x3/x3-map-animation.md) | 208 | 24 | 18 |
| [Snow Rider terrain probes and pilot handoff](x3/x3-actor-snow-rider.md) | 835 | 30 | 100 |
| [Stage $0C boss selection and the zero-HP weapon gate](x3/x3-service-04d8cf.md) | 357 | 25 | 57 |
| [Stage 00 scripted checkpoint selection](x3/x3-additional-checkpoints-00.md) | 668 | 22 | 67 |
| [Stage 03 scrolling BG3 overlay](x3/x3-event-1e.md) | 296 | 23 | 24 |
| [Stage completion, Stage Select confirmation and the next stage](x3/x3-stage-route.md) | 1018 | 33 | 87 |
| [Sub-tank ownership, recovery drops and pause transfer](x3/x3-sub-tanks.md) | 413 | 22 | 25 |
| [Terrain group admission, receiver rows and delayed retirement](x3/x3-event-0c.md) | 256 | 24 | 31 |
| [Terrain probes, position restoration and contact bits](x3/x3-service-04c0f7.md) | 486 | 27 | 45 |
| [Tombort flight, wing slots and volley release](x3/x3-actor-tombort.md) | 753 | 20 | 42 |
| [Toxic Seahorse body dispatch and transitions](x3/x3-toxic-seahorse.md) | 615 | 38 | 67 |
| [Trapper alarm geometry, linked lights and contact selection](x3/x3-actor-trapper.md) | 732 | 33 | 59 |
| [Triad Thunder arc dispatch, link loss and launch](x3/x3-triad-thunder.md) | 314 | 25 | 37 |
| [Tunnel Rhino charge, drill allocation and impact velocity](x3/x3-tunnel-rhino.md) | 548 | 38 | 39 |
| [Tunnel Rhino recovery gate and drill reservation checks](x3/x3-service-3feb94.md) | 227 | 18 | 30 |
| [Two player-X thresholds schedule one transfer](x3/x3-event-11.md) | 143 | 17 | 16 |
| [Two-byte command ring and interrupt handshake](x3/x3-service-01802b.md) | 91 | 10 | 4 |
| [Two-pass layout selection and scene expansion](x3/x3-stage-variant.md) | 214 | 22 | 60 |
| [Type 2 scheduling, slot allocation and release](x3/x3-event-dispatch.md) | 211 | 14 | 51 |
| [Unplaced BG3 scroll bands](x3/x3-event-06.md) | 128 | 17 | 8 |
| [Unplaced three-cell gate and checkpoint changes](x3/x3-event-02.md) | 115 | 17 | 16 |
| [Vertical dash input, movement and stop timing](x3/x3-vertical-dash.md) | 215 | 24 | 19 |
| [Victoroid Customer armor link and grenade cycle](x3/x3-actor-victoroid-customer.md) | 534 | 38 | 43 |
| [Victoroid subtype, evasion and horizontal shot records](x3/x3-actor-victoroid.md) | 555 | 28 | 34 |
| [Vile fortress access, pilot outcomes and Doppler II selection](x3/x3-doppler-route.md) | 274 | 13 | 19 |
| [Volt Catfish charge, pulse groups and wall recovery](x3/x3-volt-catfish.md) | 319 | 29 | 30 |
| [Walk Blaster attack and projectile submission](x3/x3-actor-walk-blaster.md) | 757 | 25 | 67 |
| [Walking shot admission and phase-preserving launch](x3/x3-service-04a32f.md) | 136 | 26 | 9 |
| [Wall Cancer firing gates, linked hits and orb collisions](x3/x3-actor-wall-cancer.md) | 1053 | 37 | 50 |
| [Wall probe priority and kick effect height](x3/x3-service-04ca52.md) | 116 | 25 | 7 |
| [Wall Shock placement, patrol reversals and retirement](x3/x3-actor-wall-shock.md) | 437 | 24 | 23 |
| [Wall slide hold and shared 24-bit velocity integration](x3/x3-service-04b871.md) | 200 | 17 | 15 |
| [Wall slide, kick preparation and airborne pose handoff](x3/x3-wall-contact.md) | 333 | 36 | 18 |
| [Wall spike damage and deferred player actions](x3/x3-service-04d06f.md) | 223 | 24 | 26 |
| [When a flash counter changes damage, motion or capture](x3/x3-service-02df64.md) | 442 | 35 | 29 |
| [Wild Tank charge delay, shell ownership and bomb capture](x3/x3-actor-wild-tank.md) | 784 | 27 | 42 |
| [Wind Turbine and width-dependent gust release](x3/x3-actor-wind-turbine.md) | 588 | 23 | 40 |
| [X3 VRAM request queue and bank boundary handling](x3/x3-service-00872f.md) | 115 | 17 | 11 |
| [Z-Saber stock, action dispatch and marker timing](x3/x3-z-saber.md) | 421 | 31 | 19 |
