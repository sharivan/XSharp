# Shared routines to review after the December 26 handoff

For the current implementation goal, read the [Cloud handoff and next checks](RETOMADA.md) first.

Start with the [research handoff in Portuguese](research-handoff.md)
for results, unresolved questions and next checks. Since December 29 the
[research exchange](engine-replies.md#research-exchange) continues on
`research/snes-trilogy-native-routines` in both repositories.
The [study catalog](studies.md) and the routine indexes for [X1](routine-index-x1.md),
[X2](routine-index-x2.md) and [X3](routine-index-x3.md) link each listing to
its limitations and execution evidence. See the [59 controller and tool checks](engine-checks.md)
for the original cases alongside the Windows response at that checkpoint.

The [review ledger](status.md) records the current result for every assignment.
For the implementation handoff, see the [controlled XSharp comparisons](engine-findings.md)
and [machine-readable cases](engine-findings.json).
Compare the [managed replays on two engine revisions](../native-managed-replay/README.md)
before applying an earlier finding to the current game.
The Windows task owns [engine feedback](engine-feedback.md). Cloud records
the last revision read and answers in [engine replies](engine-replies.md).

For the December 31 X2 reports, compare the [two camera transitions](b400-b401-rematch-camera.md)
and [Start during the rematch](b403-rematch-pause.md). Follow the
[hub explosions](b405-sigma-hub.md) through the [departure](b406-sigma-departure.md).
At the last stage, keep [Zero's projection](b407-zero-sigma-order.md),
[the receiver](b408-zero-receiver.md) and the [floor explosions](b409-zero-floor-bursts.md)
as separate checks.

At defeat check [Stag's six-row gap](b402-stag-floor.md) and the
[palette passed to Gator's oil](b404-gator-flash.md). The
[last Ostrich fight](b405-b406-last-rematch.md) changes the burst
schedule. Follow the [compiled campaign](b406-rematch-reload.md)
to the next load request. Compare the [shaft palette task](b275-sigma-descent.md)
with the [compiled descent](b275-sigma-descent-host.md) separately
from camera position.

The December 31 pause is recorded in [engine replies](engine-replies.md).
For the last comparisons see [Wolf Sigma damage](b353-wolf-damage.md),
[alarm transfers](b227-alarm-render.md), [Gator publication](b404-gator-flash.md)
and the [Zero receiver in the compiled build](b408-zero-receiver-host.md).

The [59 additional contact rectangles](../native-contact-followup/README.md)
span all three games. For X2, keep the record type when resolving
the [first fragment reads](../native-x2-fragment-reads/README.md).

The [430-case field report](field-progress.md) compares the December 27
register at `12d90e3ea` with the earlier [field report index](field-evidence.md).
The [December 31 addendum](field-addendum-2026-12-31.md) tracks ten further
X2 reports and three earlier IDs. The last three register updates changed
P01 and P02 after the preceding 15 edits. All retained
their IDs and leading labels. Use the earlier index for evidence and a specific
next check for each of the 49 pending or unlabelled cases at `b278f85d`.
Keep the case IDs across checkouts.
The notes below distinguish native playback, bounded CPU experiments and
comparisons with the managed implementation.

- **B37 and B38, X2.** Follow the [ladder](../native-x2-slidame-ladder/README.md)
  through [both closing banks](../native-x2-slidame-closure/README.md)
  in the Intro and Counter Hunter I. The [four wall jumps](../native-x2-slidame-order/README.md)
  isolate an early ceiling correction and a missing head flag.
  [Below the shaft](../native-x2-slidame-landing/README.md), check the
  vertical focus band before treating the death as a blocked jump.
  Compare the [five drawing queues and shaft joins](../native-x2-slidame-pieces/README.md)
  separately. Events 21 and 82 have different layouts.
- **B39 and B45, X2.** The [Mecha Arm controller comparison](b39-mecha-phase.md)
  aligns the claw with the prior link positions. In the ten controls
  a one-update timing change matches all 1,890 measured ages.
- **B51, X2.** Compare [the stage 09 laser and two hook forms](b51-strike-laser.md)
  at two launch distances. The same compiled receiver exposes
  three separate causes of the candidate mismatch. A diagnostic
  change to damage alone still hits late on all four paths.
  For the new [Jelly Seeker target](b51-jelly-chain.md) the ordinary
  hook kills on the first overlap. The charged tip can hit on four
  consecutive outward visits or just once on the measured returns.
- **B52, X2.** During [the second defeat flash](b52-x2-flashes.md),
  check the OBJ row through all three pulses before checking the
  first opaque slot. Smoke uses only colors shared by both rows.
- **B57, B61 and P04, X2.** Check the [four ignitions](p04-stag-vents.md)
  and the [six lethal hits](p04-stag-actors.md) on Stag Final Climb.
  At 499 the near pipe is still harmless. At 1329 and 2055 the
  fixed Morgun rectangle misses hits that the selected body accepts.
  Compare [the six weapon hits](b61-morgun-display.md) with the prior
  OBJ commands and the collision rectangles on the actual update.
- **B58, X2.** At [the leftmost visible edge of the pillar](b58-stag-pillar.md)
  check the pre-scroll camera for admission. The origin can be outside
  the screen when the image still contributes 163 pixels.
- **B60, X2.** The [Beetron fragment test](b60-beetron-pieces.md)
  distinguishes a canceled burst from seven off-screen pieces.
  At a wall, compare the winning OBJ slots in addition to piece count.
- **B64, X2.** Compare [the two block families](b64-centipede-palettes.md)
  before applying the alarm. The breakable Installer uses OBJ 5 and
  the solid one uses OBJ 4. The paired Bleckers share the same colors.
- **B65, X2.** The [Strike Chain command matrix](b65-strike-commands.md)
  isolates the charged $47 on the player and the ordinary $46 on
  the hook. The probes include early refusals, a late activation
  lock, a refunded second hook and retries after release.
- **B66, X2.** Check the [scanner and falling block admission paths](b66-scanner-admission.md)
  separately. Removing native event 59 from a memory copy leaves
  the prepared plan unchanged. Removing authored object 66 removes
  precisely the scanner action. The [control run from checkpoint 1](b66-scanner-blocks.md)
  reproduces 108 activations and two captures. The owner and
  subsequent blocks pause and resume on different updates. The
  [three loader revisions](b66-b90-admission.md) distinguish two
  new Hunter actions from the missing column controller.
- **B68, X2.** In the [Rabbit cockpit](b68-rabbit-cockpit.md), compare
  the pilot with the hull at (92,96) before changing the helmet pose.
  At equal priority the first opaque OBJ wins. The 140 samples cover
  both facings, five equipment sets and boarding through walking.
- **B72, X2.** [Two routes across the Crystal Snail gap](b72-snail-passage.md)
  reproduce a 73-pixel vertical difference in the Level Sandbox
  camera control at 999a448e. Check the optional bounds controller
  first. The [right ledge and first door](b72-snail-cliff.md)
  isolate the pulse and the order of the two requests. The
  [block dispatcher](b72-snail-impact.md) starts the horizontal
  shake one visit late, affecting 56 observations per approach.
  The [first vertical door](b72-snail-door.md) tests the two
  horizontal edge pixels and the last extra camera step. They
  account for independent differences in two of three entries.
- **B90, X2.** The [packaged orb admission test](../native-weather/admission.md)
  reaches all four X2/$20 actions but creates no receiver in eight
  configurations. Start with the actor lookup before checking the
  [manual weather requests](../native-weather/commands.md). The
  [first Basic Movements pause](p04-wire-basic.md) depends on two
  column changes. The [later builds](b66-b90-admission.md) still
  miss the four lookups, even with the automatic owner present.
- **B97, X2.** In the [1,444 ordered pairs](b97-pararoid-competition.md),
  the upper guard leaves two attack IDs eligible. Check the first
  Giga Crush visit before comparing totals across the next 120.
- **B158, X2.** Check the [emitter under the two beams](b158-emitter.md)
  on images 347–348 and 433–434. The first active line crosses
  the opaque mouth. Odd submissions retain the OBJ color and even
  ones hide it. Both mask BG3 at that point. [Two plane controls](b158-emitter.md#independent-obj-and-bg3-omissions)
  cover 2,019 overlapping pixels, including 214 from delayed laser pictures.
- **B164 and B165, X2.** The [two Pararoid openings](b164-pararoid-stacking.md)
  distinguish the 30 missing requests at the floor from the late
  attachment queue. Compare arm 15/06 before the center with 15/08
  after it. Check the [shared OAM rules](../../../tools/parity/native_obj_order.py)
  before comparing the displayed positions in either direction.
  In the [first room](b164-pararoid-display.md), inspect +343, +344
  and +404 separately. In the [second room](b164-pararoid-return.md),
  the reused slot puts the chassis before the parasite in the scan.
  Both the parasite and the center enter on +4355. The rear arm
  beats the feet at +5018 (162,159). Use the following display.
  In [X1 Road Attacker](b164-b165-x1-road-order.md), reversing which
  stopped pair receives selectors 2/0 exposes an import-order error.
  In [X3 Catfish](b164-b165-x3-object-order.md), use display 277 for
  the two opaque arcs, 260 for the floor and 734 and 778 for the
  retained prior picture.
- **B167, X2.** For [Spin Wheel](b167-spin-wheel.md), try a normal
  hit at ages 1 and 12, then a lethal charged hit before the burst.
  For [Speed Burner](b167-speed-burner.md), distinguish the initial
  shot from the flame allocated in another slot. The charged attack
  can hit every other update on the moving Jelly Seeker. The
  [charged Strike Chain](b51-jelly-chain.md) has consecutive hits.
- **B167, X1 and X3.** In X1 compare [the last receiver row before a
  torpedo lock](b167-x1-homing-torpedo.md) with the [Electric Spark
  reflection](b167-x1-electric-spark.md). On [Mad Pecker](b167-x1-pecker.md)
  check the amount, edge inclusion and number of callbacks separately.
  On [Armor Soldier](b167-x1-armor-soldier.md) inspect the floor
  before boarding and the direction of the second charged Spark hit.
  In X3 check [the held orb on visit one](b167-x3-ray.md) before testing
  [the second target after a kill](b167-x3-ray-managed.md). With
  [Parasitic Bomb](b167-x3-bomb.md), inspect both parts of Earth
  Commander on the visit immediately after capture. Compare the
  [linked part and its peer](b167-x3-bomb-managed.md) before cleanup.
  On a charged shot compare [target reservations and damage](b167-x3-bees.md)
  with [positions before and after PostSpawn](b167-x3-bees-managed.md).
  [One unit and no open slot](b167-x3-bees-reserve.md) test different
  reasons a second child can appear or a paid request can fail.
- **B190–B193, X3.** Check [the pad-room return](b190-doppler-return.md)
  before checking [the dispenser's one-time read](b190-doppler-gate.md)
  and [the two panels](b190-doppler-panels.md). At the alarms,
  [the Trapper floor](b193-trapper-floor.md) leaves part of one
  beam row visible. The flash and the eighth segment use different queues.
- **B99, X3.** A [refill on the way up](b99-x3-rising-refill.md)
  restarts the jump image when B is held. Releasing it on that
  visit selects fall in the same pass.
  The [compiled comparison](b99-x3-rising-comparison.md)
  isolates image and tick count from motion across eleven runs.
- **B52 and B195, X3.** In the [Kaiser defeat](b195-kaiser-tint.md)
  compare the hull with the BG2 row from 248. Check the two palette
  restorations separately after the hull disappears.
- **B195 and B52, X3.** The [shortened defeat](b195-kaiser-exit.md)
  separates the main-screen mask from the sprites leaving OAM. Both
  bosses start the damage subtraction at one HP in this control.
  [The 43 scheduled bursts per form](b52-sigma-colors.md) use a
  different palette from the immediate projectile impact.
- **B195, X3.** Use [the four display controls](b195-kaiser-projection.md)
  to distinguish the scroll, last link, resource input and tint
  across the 589 enabled displays in the defeat control.
- **B194 and B195, X3.** Compare [secondary scroll](b194-doppler-background.md)
  and [visible source rows](b194-doppler-opacity.md) separately.
  For the empty arena, follow [the moving scan through the hatch](b194-doppler-hatch.md),
  [the measured ascent](b194-doppler-ascent.md),
  [the single owner through both forms](b195-doppler-final.md)
  and [the compiled dispatcher](b195-doppler-objects.md).
  For the second form, compare [the Kaiser map and scroll](b195-kaiser-layers.md)
  before [the overlap with the last linked part](b195-kaiser-occlusion.md).
  The [physical transfer and reveal](b195-kaiser-display.md) put
  the map, screen change, first objects and first color on four
  different displays. Check 6347 for distinct overlapping colors.
  For a shot after the wall kick, [check the first receiver](b195-kaiser-wall.md)
  on releases 187, 188, 208 and 209.
  The [returning missile](b195-kaiser-redirect.md) aims on terrain
  contact. It still appears on the display after the last command.
  Compare [149 controller updates](b195-kaiser-clock.md) to the next
  DMA for horizontal scroll and the priority of part `$44/02`.
- **B202 and B205, X2.** [Rain over moving platforms](b205-storm-cost.md)
  separates the color work on maps from the cost of the actors. On
  Windows, time device readback and upload at the same camera position.
- **B206, X2.** At the [two pipe openings](b206-sponge-pipe.md),
  compare the half-pixel wind step with each foot test. The final
  horizontal positions agree even where floor contact differs.
- **B207, X2.** The [sun and fog comparison](b207-sponge-sun-fog.md)
  checks both horizontal scroll channels and the row clock in fog.
- **B209–210, X2.** The [Wire Sponge cable](b209-b210-sponge-cable.md)
  stays continuous through 156 visible tips. Project the measured
  host link positions on the same objects to isolate the first gap.
- **B306, X1.** In [Armadillo's guard](b306-armadillo-guard.md), follow
  the arm muzzle and three waves separately. The second and third
  contacts push the boss without delaying the radial volley.
  At 54 pixels, [check the damage event before the boss update](b306-armadillo-order.md).
  The final HP can hide a transient hit when the muzzle is reflected.
  After the fan, [compare both idle requests](b306-armadillo-clock.md)
  before changing the wait duration.
  Without the upgrade, [check repeated reflections](b306-armadillo-rebound.md)
  if the fan appears at the right time and the wrong X coordinate.
- **B307 and B308, X1.** Follow [both factory outputs](b307-factory-chute.md)
  into the belt and [the press through the object queue](b308-factory-press.md).
  The render offset and conditional impact adjustment occur at different times.
- **B309, X1.** The [pipe crawlers](b309-factory-colors.md) need OBJ 5
  and two transfers. Compare frame 2 after arranging the second row.
- **B310 and B312, X1.** Compare [the airport rails and passengers](b310-airport-returns.md).
  Only the later lifts search for a Flamer. Check for surviving flame
  links on the item pass before counting the free enemy slots.
- **B314–317, X1.** Check [both ways onto the aircraft](b314-airport-scene.md).
  The lift stops drawing at Y287. The player pose changes before
  sustained support. Both routes clear the cannons and pending shots.
- **B318 and B320, X1.** Compare the [protective bubble](b318-slimer-shell.md)
  against the foreground and body, then follow the [214 effects in the two defeat runs](b320-slimer-collapse.md).
- **B321–323, X1.** Compare [Spark Mandrill in both rooms](b321-mandrill-planes.md).
  Check OBJ row 6 for sparks and image 5 for the defeat hold.
- **B321–323, X1.** The [compiled room controls](b321-mandrill-profile.md)
  isolate the fade, the spark palette request and the physics profile
  captured at the lethal hit. Compare both rooms through u374.
- **B343, X1.** The [six defeat orders](b343-rangda-orders.md)
  separate a destroyed nose from one returning to its socket.
  Check the remaining eye and both walls before restarting the cycle.
  From [checkpoint 3](b343-rangda-gate.md), preserve the global
  draw between choosing the round count and issuing the first command.
- **B343, X1.** Compare [both green eyes](b343-rangda-window.md)
  on the first and last pellet contacts. The compiled damage window
  starts and ends two visits early. Check idle separately on 134.
- **B344, X1.** [Octopus and the two effects](b344-octopus-layers.md)
  distinguish the body queue from smoke priority at birth. Check the
  actual insertion order before attributing an overlap to the queue.
- **B345, X1.** Compare [Mammoth and the attached trunk](b345-mammoth-trunk-clock.md)
  on u374 and u445 with the profile recorded. Check the cut branch on
  t519 using the logic counter.
- **B344–345, X1.** In the [Sigma III rematches](b344-sigma3-defeat.md),
  distinguish the effect in the sub-screen from the water over it.
  Check the detached trunk on both sides of the defeat hold.
- **B346–350, X1.** Compare the [D-Rex jaw and head separately](b347-drex-planes.md).
  BG2 is enabled one visit before its new anchor. The first head
  flash precedes the first BG row change. The energy ball selects
  another OBJ row from the same three-row upload.
- **B353, X1.** [Velguarder's first bar](b353-velguarder-opening.md)
  belongs to the child while Sigma waits. Check the slot order and
  the message acknowledgement before the first hit at t362 or t364.
- **B353, X1.** Follow [the second descent](b353-velguarder-handoff.md)
  from eleven controlled hits to the first player update. Compare
  the [slash trigger](b353-jedi-slash.md) against each target
  rectangle before testing the four child contacts.
- **B353, X1.** Compare [the first volley](b353-jedi-volley.md)
  after guard selection at u70. Check the seed after the next
  decision at u130 and each fractional byte on slot reuse.
- **B353, X1.** Compare [guard and body](b353-jedi-guard.md)
  in one visit before combining the result. Isolate the muzzle
  allocation and the Spark reaching the back of the body.
- **B353, X1.** Check [the conversion after Jedi](b353-jedi-conversion.md).
  Keep the campaign event on d603 separate from the controlled
  formation request on d374.
- **B355, X3.** Trace the [fifteen fragments](b355-carrier-debris.md)
  from carrier impact to the last two releases. Check the queue
  independently of rendered pixels.
- **B353, X1.** Trace the [right hand](b353-wolf-hand.md) with
  X on the floor and riding the return arc.
- **B353, X1.** Measure [the two Wolf volleys](b353-wolf-volleys.md)
  with the hand present. Check the first missed reservation.
- **B355, X3.** Compare the [visible debris](b355-carrier-visibility.md)
  from two cold starts and check the 34-column boundary on 2360.
- **B355–359, X3.** Check [the aircraft and dialogue](b355-aircraft.md).
  The saber changes color math during a pose. The window wait signal
  gates the animation of the mouth on a separate clock.
  The [trails and explosions](b355-aircraft-trails.md) separate particle
  admission, draw submission and pixel evidence for B355.
- **B360–361, X3.** At the [switch to Zero](b361-mac-room.md),
  check the upload of 203 foreground characters before testing
  the texture indices in Mac's room.
- **B361, X3.** Follow [the one-visit signal](b361-mac-transfer.md)
  from the final service grant through the packaged bank selection.
- **B362, X3.** Check the [compiled background](b362-maoh-plane.md)
  under the door lock. Keep BG2 tracking live and count the actual
  loading services before allowing the descending fade.
- **B362, X3.** The [Maoh entrance from checkpoint 2](b362-maoh-room.md)
  separates the door and the BG2 load. Watch both writes at visit
  487 before comparing the plane reset at 620 and fade at 653.
  Follow [ten hand impacts and sixteen buster hits](b362-maoh-floor.md)
  through the victory request at visit 4356.
- **Blast Hornet, X3.** Check [the orbit and the tracker](x3-hornet-orbit.md)
  with four bees out, then compare the distinct response to a full pool.
- **P01, X2.** For [Neons 509–529](p01-neons-air-dash.md), check the
  new Dash edge with the second arm shot in flight. The planner at
  `8a7af9301` stops before terrain. The comparison at `78be450ea` reaches
  display 524 including the Reploid turn. Check the exit on 525. On the original, advance the camera after weapons.
  [The landing at 515](p01-neons-reploid.md) concerns $0D98. The
  [invisible shot on 530](p01-neons-invisible-satellite.md) reaches
  a different support at $0D58. Keep both slots and separate the
  work calculation from the state transition.
- **P01, X2.** In the [dash exit](p01-neons-exit.md), check the
  two movement gates on 525 and 526. The new support takes $1858
  on 529 and the contact helper reaches an unhandled hit on 530.
- **P01, X2.** Check [$0D58 on reuse](p01-neons-release.md) on
  527 before importing the fall. For [Disk Boy's next hop](p01-neons-second-hop.md),
  compare pre-motion Y on 605 and 606 and the two releases on 607.
- **P01, X2.** Follow [the life and heart](p01-neons-life.md)
  through the reward on 613 and the next use of $1518 on 623.
- **P01, X2.** Compare [two slope checks](p01-neons-climb.md)
  per visit on 617–620. Verify the heart branch independently.
- **P01, X2.** Check the [Speed Burner aura](p01-burner-aura.md)
  one visit after the camera hold, then the left input on 716.
- **P01, X2.** For the [Neons wall kicks](p01-neons-wall.md), use
  539 and 589 as slide controls. On 561 X can kick during a fall
  with the previous side contact still set. Test the shot guard first.
- **P01, X2.** The [Burner recovery](p01-burner-recovery.md) needs
  68 additional clocks per idle charge check on 368–400. Verify the
  three changes of weapon separately before following the shot on 401.
- **P01, X2.** The [ordinary Crystal Hunter shot](p01-burner-crystal.md)
  reaches different receivers on 402 and 419. Check the extra four
  stack bytes on the latter request and the inactive counter on 506.
- **P01, X2.** The [Burner player call](p01-burner-player.md) replaces
  an image transfer on 419. Test the crystal floor at 440 and the
  earlier Jump branch at 445 separately.
- **P01, X2.** The [Disk Boy shield](p01-burner-guard.md) needs two
  visits to leave after capture. The hidden body keeps its slot
  through 505.
- **P01, X2.** In [Burner](p01-burner-reploid.md), sample X
  before the hanging body moves. Include the neutral returns from
  the field and account for the support's 98 calls separately.
- **P01, X2.** Start with the [receiver clock from the saved state](p01-moth-receiver.md)
  and [the two mode changes](p01-moth-modes.md). Compare
  [the interrupted transfer](p01-moth-transfer.md) against both,
  then check [the READY gate and first lists](p01-moth-entry.md).
  [The first 23 posts](p01-moth-boot.md) supply the RAM used by
  [READY through 189](p01-moth-ready.md). Follow both routes to
  [display 495](p01-moth-gameplay.md) for the two blocked Neons
  updates and the eleven decoder continuations across both routes.
  [Both complete entrance captures](p01-moth-workers.md) distinguish
  95 retained posts, the two replaced suspensions and the first
  motion after each Heart Tank. Check the four loader call sites
  if a task restarts with a different stack.
  The [full CPU calculation](p01-moth-full.md) reaches 917 and 797
  from the two archives. For a first difference after 495 check
  the last cycle of the Burner NOP and the fresh loader start on
  Neons 506. All 724 later player admissions are predicted.
  At 189 check [the first weapon switch](p01-moth-switch.md)
  for the separate mapped and raw histories, the 20,042-clock
  difference and eight CPU controls. For B94, [the last slope
  approach](p01-moth-slope.md) locates the first missing 20 pixels
  before admission and checks three fractional CX4 cases.
  Compare [the CX4 costs](p01-moth-cx4.md) with the compiled
  helpers and [the remaining 34 clocks at 483](p01-moth-interrupt.md#the-other-34-clocks-at-display-483)
  with [the first blocked camera scan](p01-moth-hold.md).
  The [NMI comparison](p01-moth-nmi.md) traces all 2,680 DMA starts
  and isolates the cost of a partial palette upload in the published planner.
  The [Moth observations](p01-moth-interrupt.md) distinguish
  two lost updates from the control.
- **P02, X3.** [Shoulder selection and the next two calls](p02-frost-shoulders.md)
  consume 770 clocks on 733. Stop at $04:8054 and keep the nested
  palette work within each actual switch on 90 and 112.
- **P02, X3.** [Five intervals](p02-frost-residual.md) account for
  the other 8,054 clocks on 733. Compare the two grounded dashes
  on 789 and 828 to identify the extra 64 clocks in the dust check.
- **P02, X3.** Separate [the player return](p02-frost-tail.md)
  from the two pose helpers. Check all 11 empty lists and the
  37 visits that bypass both displacement terms.
- **P02/P04, X3.** Check the [third fragment](p02-frost-piece-host.md)
  at 3166 against the [writes before reuse](p02-frost-reuse.md).
  Start with the fifth slot on 2838 and 3019. Inspect $18F8 again
  after 3187 before changing the allocator.
- **P02/P04, X3.** Check both [recoil sparks](p02-frost-spark.md)
  and the [player action costs](p02-frost-actions.md). On 3187
  the extra word tested by the allocator accounts for 174 clocks.
- **P02/P04, X3.** Compare [fifteen pool reservations](p02-frost-piece-reservations.md)
  independently of the fragment coordinates before selecting a recoil age.
- **P02/P04, X3.** Count the [explosion updates](p02-frost-explosions.md)
  after setup. The 22nd tick frees the slot in the recorded cohort.
- **P02, X3.** Keep [Fang ownership and energy](p02-frost-stock.md)
  separate on 996. Check both stock markers on 997 before the next
  blink. The two altered charge transfers have their own controls.
- **P02, X3.** [The full weapon trace](p02-frost-switches.md) has
  six accepted changes and three blocked presses. Compare the 23
  windows. The injected L press at 1206 precedes the next recorded
  change at 1219.
- **P02, X3.** Start with [the saved opcode and pause exit](p02-frost-origin.md)
  for channel 7, the first three vectors and the first six player calls.
  [The continuous run through 835](p02-frost-carry.md) predicts
  the 14 missed updates and the distinct acknowledgement on 828.
  [The full run through 5515](p02-frost-complete.md) covers the
  remaining seven holds and all five HP transactions. Check the
  previous sample's item gates when counting recovery visits.
  Follow the [task costs](p02-frost-interrupt.md), [clock
  predictions](p02-frost-clock.md) and [complete list of held posts](p02-frost-list-interrupts.md)
  in that order. The [managed clock control](p02-frost-engine.md)
  compares 170 returns under three CX4 configurations. The
  [pickup controls](../native-x3-frost-items/README.md) cover health
  requests and the hold on the player.
- **P04, X2 Sea Canthller.** Before the gate, check [the two vacant
  fractions](p04-sea-fraction.md) and the first request on 238.
  At 239 inspect [the wait pose and controller report](p04-sea-wait.md).
  At 249 check [the interrupt return and HDMA cost](p04-sea-clock.md)
  before advancing either actor. Then count [the firing parts](p04-sea-parts.md)
  by admitted turn. The launcher reaches age 85 on 660.
  In [the continuation through 805](p04-sea-bubble.md) distinguish
  the flag on 701, the pause on 702 and allocation on 703.
  Compare [the first movement after setup](p04-sea-linked-managed.md)
  for the turret and the bubble on 509 and 705.
- **P04, X2.** The [Crystal Hunter recording](p04-crystal-display.md)
  separates the pickup hold, distortion timer and menu cancellation.
- **P04.** Use the [X2 power-on receipt](p04-power-on.md) for the recording
  without a starting state. On the [way to Moth's capsule](p04-moth-reaching.md),
  distinguish the repeated count at 105 from the interrupted actor
  at 284. Use the [two BSNES runs](p04-moth-replays.md) to check
  the order of the two internal cycles at 636 and the vector at 637.
  The [ten breakable cells](p04-moth-passage.md) explain how the
  changed foreground reaches the next save. A 93-field neutral gap
  reproduces the memory samples and the next 82 inputs. The actual
  input in the gap is unknown.
  In the [capsule recording](p04-moth-capsule.md), distinguish
  a late stage update on 824 from both player and stage work on
  826. The [paired replays](p04-moth-capsule-replays.md) resolve
  the two writes to the HDMA table on 848. Restore the altered
  foreground before testing the exit at 1126.
  For X3, check [the active stack in Catfish](p04-catfish-interrupts.md)
  before selecting an interrupted slot. The return word can survive a
  completed call. The [Heart Tank prediction](p04-catfish-heart.md)
  follows all 481 inputs, including the 11 live worker returns and
  three idle ones with the same owner. When comparing input 322,
  preserve the old result of the bit test across the interrupt.
  The [Neons route](p04-catfish-neons.md) supplies all 701
  player visits. Its adjacent worker returns on 442 and 443
  separate a test still ahead from a branch using the old flags.
  See the 125 ROM controls before changing the delay.
  [Tornado Fang](p04-tornado-full.md) predicts all 2,035 idle
  returns. For the [gravity platform](../native-x3-gravity-deck/README.md#managed-import-check)
  the two mapped vectors agree throughout both recordings. The
  script timer diverges at import in both.
  The [armor climb](p04-catfish-climb.md) separates eight blocked
  player updates from six worker returns. Follow the two HDMA
  lists from the prior staging buffer through the NMI before
  comparing dialogue geometry.
  [Begin](p04-catfish-begin.md) fills the 37 missing low-WRAM
  comparisons with one calibrated response on input 38. On 833
  the post changes between sampling and vector entry. Keep that
  player call. The six X3 routes now have continuous CPU checks
  across 11,449 inputs. The first response in Begin still needs
  an independent timing rule.
- **X2 introduction.** The [bike and its followers](../native-intro-effects/README.md)
  signal Cannon Driver after its turn. It reads the signal on the following pass.

See the [Linux playback receipts](linux-movies.json) and [paired movie checks](engine-replies.md#linux-reproduction-check-december-26) before comparing an initial display.
See the [full recording checks](engine-replies.md#full-length-linux-recordings-december-26) and [WRAM and trace hashes](linux-wram.json) for the sixteen compatible recordings.
See the [X2 water comparison](engine-replies.md#x2-stage-03-water-in-the-recorded-scene) and its [layer controls](linux-x2-water.json) for the HUD and world-sprite colors.
See the [two transfers to Bubble Crab](linux-x2-rematch.md) for the rematch latch, reader delay and the first image with the settled water line.
See [the X1 Chameleon and fortress pools](linux-x1-pools.md) for the surface tiles, contact sprites, BG2 blend and the Linux Snes9x green conversion.
See [the X1 water and Hotarion rerun](linux-x1-glow.md) for stage-specific tile checks, first HDMA timing and the last visible window.
Use the [original X1 water and light controls](linux-x1-light.md#scope-correction) only within their mixed-stage limits.
Compare [X3 stage 01 after the second door and after a life](linux-x3-checkpoint.md) for the palette, checkpoint and visible layer timing.
For X3, the [stage 04 layer probes](linux-x3-water.md) trace the first interior line, the drain and the last TM write.
Compare [the last water column](linux-x3-drain.md) across six input routes, actor and DMA controls, and the two distinct phases within dot 128.
Inspect [the separate X3 foreground event](linux-x3-foreground.md) for the four controlled bounds, the visible OBJ samples and delayed door cleanup.
For the ID 07 door controls, see the [CPU writes](../native-door-maps/README.md) and [managed geometry](../native-door-geometry/README.md).
Check the [jump and capture gates in X1](../native-x1-armor-choice/README.md), the X2 [runner](../native-ostrich-runner/README.md), [motion](../native-ostrich-motion/README.md) and [battle gauge](../native-ostrich-battle/README.md), and [charged Triad Thunder](../native-triad-clock/README.md) for measured differences with XSharp.
For X1 see the [moving platforms and Flamer](../native-x1-platforms/README.md) and [recoil and thaw effects](../native-x1-effects/README.md).
Check [X2 gun poses on landing](../native-floor-gun/README.md) before comparing the first projectile position.
Compare the [end of the ice slope in X2](../native-snail-slide/README.md) with the [X3 ice handoff](../native-ice-handoff/README.md).
In X3, [surface jumps](../native-surface-jump/README.md) and [Crush Crawfish capture](../native-crawfish-capture/README.md) expose differences in contact ordering. The [stage 10 wall](../native-wall-admission/README.md) tests actor registration separately.

See the [controlled X2 stored-shot turn](../native-buffer-turn/README.md) and the
[Scrambler and Wire Sponge launch velocities](../native-launch-controllers/README.md) for checks of the first weapon visit.
For X1 see [the observed rectangle stores](../native-x1-contact-boxes/README.md).
The [X3 Frost Shield scan](../native-code/x3/x3-shared-04cc0e.md) follows real projectiles through slot reuse.
Compare the [rotor's response](../native-frost-rotor/README.md) with two test projectiles of identical geometry.
Check the [isolated X2 wall kick](../native-arm-kick/README.md) and [fortress pad controls](../native-arm-shaft/README.md) for the aerial charge handoff.
The [HG51B listing](../native-cx4-programs/README.md) and [command 08 controls](../native-cx4-programs/segments.md) follow the CX4 after host publication.

For the [Stage Select preview](../native-cx4-preview/README.md) test two successive cursors before comparing arrival time.
Check [Zero's slot admission](../native-zero-admission/README.md), [sliding on a submerged wall](../native-wall-water/README.md)
and the [charged shield's water transition](../native-frost-float/README.md) for tests of the first differing visit.
See the [CX4 heading and velocity controls](../native-cx4-polar/README.md) for the saved angle and signed product checks.
See the [second airborne shot](../native-arm-secondary/README.md) for the X3 gate before the first firing step.

See [CX4 window boundaries](../native-cx4-windows/README.md) for X3 staging and damage checks.
The [Sea Canthller recording](../native-cx4-windows/movie.md) tests the same device command in X2.
The [X2 weapon change](../native-charge-switch/README.md) compares charge on both sides of a shoulder input.
The [Bee Blader controls](../native-bee-capacity/README.md) distinguish object pressure from missing event space.
The [Serges helper comparison](../native-serges-slots/README.md) covers reused fractions in X2.
The [X3 reward study](../native-drop-rows/README.md) separates reachable rows from injected controls.


The [highway re-entry study](../native-traffic-reentry/README.md) follows the same X1 marker across a second crossing.
[Bee Blader admission](../native-bee-admission/README.md) checks the first attempt to reserve its rotor.
The [Violen comparison](../native-violen-particles/README.md) separates accepted and rejected X2 fragments.
The [Victoroid drop comparison](../native-victoroid-drop/README.md) tests how X3 selects an item after defeat.
[Gravity Well](../native-gravity-reactions/README.md) follows X3 enemies through attachment and release.
The [X3 attract entry](../native-code/x3/x3-shared-008c65.md) follows the scene from checkpoint preparation to its first input.
The [X2 dialogue timeline](../native-hologram-window/README.md) tests the queue state read at the capsule.
The [capsule recording](../native-hologram-window/movie.md) dates the request and font transfer to separate frames.
The [X3 cold boot](../native-attract-inputs/movie.md) identifies the first automatic input and the wait through READY.

The [Anglerge contact records](../native-x1-contact-boxes/README.md) test when one projectile can reach two receivers.
The [X2 fortress encounter](../native-code/x2/x2-shared-29bad6.md) leads to [two reunion routes](../native-code/x2/x2-shared-29c10b.md).
The [X3 opening selector](../native-code/x3/x3-shared-008913.md) follows the handoff from the title to stage 00.
[Parasitic Bomb](../native-bomb-seek/README.md) tests the X3 target search and motion.
[Tornado Fang](../native-fang-ricochet/README.md) checks the attachment deadline and release direction.
The [X3 Heart Tank timing](../native-x3-heart-timing/README.md) separates the two increases from release.
The [X2 Hunter rotation](../native-code/x2/x2-hunter-rotation.md) now tests the short branch through the live map path.
The [Sigma Virus controls](../native-code/x2/x2-shared-2adbd3.md) trace the CPU reads after the CX4 request.
The [X3 opening](../native-attract-inputs/intro.md) and [natural exit](../native-attract-inputs/exit.md) cover the cold title scene on BSNESv115+.

The [Sting Chameleon controls](../native-x1-chameleon-tables/README.md) check body, tongue and projectile records.
The [Hover Platform and Turn Cannon tables](../native-x1-platform-tables/README.md) feed [the six flight comparisons](../native-turn-cannon-flight/README.md).
The [Neo Sigma defeat](../native-code/x2/x2-shared-2adf85.md) links to the [attack choices](../native-code/x2/x2-shared-2ae3d7.md).
The [X3 opening actor](../native-code/x3/x3-shared-03aae9.md) controls the [handoff to Zero](../native-code/x3/x3-shared-03ac7c.md).
The [X2 chassis comparison](../native-chassis-detach/README.md) follows four armor releases through the first step of the detached body.
The [two routes at the final intervention](../native-code/x3/x3-shared-03b6c8.md) lead to [different player states](../native-code/x3/x3-shared-03b80e.md).

The [wall recoil comparison](../native-hurt-window/README.md) measures horizontal response after X2 takes damage.
The [Buffalo grab comparison](../native-x3-buffalo-grab/README.md) separates nominal damage from the escape counter and release.
See [the bank 04 continuation](../native-code/x3/x3-shared-04862b.md) and [a second bank 04 entry with a mismatched return](../native-code/x3/x3-shared-04ff43.md).
The [Bomb Been allocation comparison](../native-bomb-salvo/README.md) distinguishes the normal camera from a controlled slot race.
The [Hyper Charge wall comparison](../native-x3-wall-hyper/README.md) covers free, full and one-slot pools on both attempts.
Check [the second scripted action](../native-code/x2/x2-shared-08b522.md) against the checkpoint 7 timer.
The [X3 contact controls](../native-x3-contact-mirror/README.md) compare both rotating arcs with [the three recorded prefixes](../native-x3-contact-mirror/movie.md).

The [paired Bomb Been admission controls](../native-bomb-slot-order/README.md) separate the first checkpoint route from controlled camera targets.

The [Overdrive Ostrich blade comparison](../native-blade-reuse/README.md) follows the signed speed decision and slot reuse.
The [Crystal Hunter test](../native-crystal-clock/README.md) reports the first affected visit and the final line in each buffer.
The [Sigma comparison](../native-x3-sigma-policy/README.md) isolates the vulnerable interval. [The active shield controls](../native-code/x3/x3-shared-04e5c6.md) retain the earlier interception opportunity.
The [Road Attacker carrier controls](../native-road-carrier-bound/README.md) follow the native delivery requests beyond the managed horizontal limit.
The [X1 tile index viewer](../native-code/x1/x1-shared-80cf65.md) and the adjacent arithmetic in [X1](../native-code/x1/x1-shared-80ceb0.md) and [X2](../native-code/x2/x2-shared-00cc51.md) have bounded direct tests. No gameplay caller has been established.
The [Kaiser traversal](../native-code/x3/x3-shared-059c9d.md) and [projectile acknowledgement](../native-code/x3/x3-shared-059d04.md) continue after the Cap controls.
Follow the rectangle pointer writes in [X1](../native-x1-contact-boxes/README.md) and [X2 and X3](../native-x23-contact-boxes/README.md) before comparing [edge and corner queries](../native-contact-edges/README.md).
The [Sea Attacker](../native-sea-attacker-contact/README.md) and [Batton](../native-batton-opening/README.md) trials track changes in the active contact record. The [Drill Waying trial](../native-x3-drill-release/README.md) follows the separate release opportunities.

The [Sea Attacker damage test](../native-sea-contact-timing/README.md) follows a live managed entity through its first damage request. The [Wheel Gator door and wave study](../native-gator-wave/README.md) measures the arena during player admission. The [X3 checkpoint study](../native-code/x3/x3-additional-checkpoints-12.md) follows all eight rematch selectors.
The [X2 palette requests](../native-x2-palette-requests/README.md) link the eleven sunset steps and two later actors to the relocated DMA service.

The [Wheel Gator projectile trial](../native-gator-surf/README.md) continues past the door. The [sunset clock](../native-sunset-clock/README.md) compares the two initial offsets and independent holds. The [X3 rematch trial](../native-x3-gauntlet/README.md) checks boss admission on the eight routes.

[Thunder Slimer](../native-slimer-anchor/README.md) checks the contact after a background transition in X1.
For [Pararoid](../native-pararoid-choice/README.md) compare the six controls on generator state.
The [X3 barrier](../native-x3-barrier-order/README.md) uses both weapon scans. The [stage 00 script](../native-code/x3/x3-shared-0091f2.md) checks the independent waits and the eight-slot producer.

Follow [the X1 terrain pointers](../native-x1-terrain-boxes/README.md) before comparing [Mandrill's dash](../native-mandrill-dash/README.md).
The [Slidame controls](../native-slidame-pressure/README.md) show how one missed request affects the two returns.
For X3 see the [stage 12 transfer history](../native-code/x3/x3-service-00b1dc.md).

See the [X1 ceiling and drop controls](../native-mandrill-climb/README.md),
[X2 terrain restoration](../native-slidame-exit/README.md) and
[X3 stage previews](../native-code/x3/x3-shared-00bf32.md).

The [Mandrill ice trial](../native-mandrill-ice/README.md) and the
[Slidame final hit](../native-slidame-defeat/README.md) trace the damage pass.
See also the [X3 capsule entry](../native-x3-capsule-contact/README.md),
[pause transfer](../native-code/x3/x3-shared-00cc03.md) and [REX-2000 timers](../native-code/x3/x3-actor-51.md).

The [damage table audit](../native-damage-rows/README.md) separates actor reads
from injected indices. See the [X2 wall kick](../native-slidame-kick/README.md),
[X3 projectile cleanup](../native-x3-hornet-cleanup/README.md),
[live menu timing](../native-x3-pause-staging/README.md) and the
[clock comparison](../native-x3-pause-clock/README.md).

The X2 Croaker Hopper tests trace [admission with weather effects](../native-croaker-weather/README.md)
and [the two jump sequences](../native-croaker-hop/README.md).

The [Flame Mammoth control](../native-mammoth-stun/README.md) isolates the
duration of landing stun. See also the [X2 companion toss](../native-croaker-toss/README.md)
and the X3 [port lists](../native-kurageil-ports/README.md),
[display timing](../native-kurageil-display/README.md) and
[controller cleanup](../native-kurageil-cleanup/README.md).

The [Croaker Hopper volley](../native-croaker-volley/README.md) tracks
fractional positions at the next throw. The companion's
[return and retreat](../native-croaker-retreat/README.md) also track when
contact and draw requests stop.

See [X2 charge timing](../native-croaker-hit/README.md),
[damage inside weapon contact callbacks](../native-croaker-callbacks/README.md) and the
[X3 contact and terrain samples](../native-column-contacts/README.md)
for the three falling columns and the suspended Hangerter.

Check [X1 checkpoint support](../native-spawn-delay/README.md),
[X2 Sole Solar's light response](../native-solar-light/README.md)
and [X3 Hangerter release](../native-hangerter-contact/README.md).

The [X2 rider transport test](../native-solar-rider/README.md) and
[Sole Solar slot controls](../native-solar-slots/README.md) isolate
two sources of differences. The [retained X3 routines](../native-code/x3/x3-shared-01ed81.md)
compare direct calls with two ordinary slot scans.

Compare [Sole Solar's projectile paths](../native-solar-flight/README.md)
and [Frog contact against both motors](../native-x3-current-motors/README.md)
with the [X1 tail and defeat sequence](../native-code/x1/x1-shared-82c7ce.md).

See [capsule admission](../native-capsule-admission/README.md),
[Strike Chain receiver order](../native-solar-chain/README.md) and
[the two transfer queues](../native-select-packets/README.md).
Use [the paired builds](../native-contact-revisions/README.md) to separate
older observations from changes to the Windows engine.
The [X3 Stage Select trials](../native-x3-select-tasks/README.md)
track the screen task across each interrupt.

The [DMA histories](../native-stage-tails/README.md) trace writes to the
source bytes beyond the decompressed stage output.
Use the [JSON ledger](status.json) for exact test names, callers and unresolved work.
For subsequent work, consult the [additional probes](follow-ups.md), the
[remaining direct transfers](frontier.md), the [per-bank audit](banks.md)
and the [largest unexplained intervals](gaps.md).
The [CPU observations](execution.md) distinguish executed instructions, matching
register widths and the outcomes of conditional branches. Use the candidate runs
in [execution.json](execution.json) to locate tested paths without a listing.
The rows below preserve the original classifications for reproducible comparisons.

See [X1 water and powered sections](../native-x1-stage-composition/README.md) for layer masks, color operands and ordered window samples.
See [the flooded pools](../native-x1-flooded-pools/README.md) for the Chameleon surface selector and the distinct fortress BG2 transfer.
Check [X1 checkpoint admission](../native-camera-preload/README.md) for the order of the initial 44 scans and the two splitter records at the vertical edges.
The [post-Sigma scene scroll](../native-x1-scene-scroll/README.md) separates the text worker settings from the caller's clock.
For the [X1 stage 01 columns](../native-x1-stage01-columns/README.md), compare the eight map words and the 32-pixel offset before checking the linked children.
See the [actor headers](../native-actor-headers/README.md) for the first type 3 initializer and its resource keys.
The [palette cycles](../native-palette-cycles/README.md) distinguish event selectors from directory entries and compare the exported programs.
The [HDMA review](../native-hdma-tables/README.md) traces the sources and channel enables for windows, colors and screen transitions.
For maps and terrain, see the [auxiliary X1 descriptors](../native-aux-maps/README.md)
and the [palette changes at stage boundaries](../native-stage-palettes/README.md).
The [crossing examples](../native-stage-palettes/differences.json) give the first
differing WRAM word, the event location and the rows overwritten by the native code.
When checking a rendering or editor mismatch, trace the [load set and scatter commands](../native-object-programs/README.md)
to their [worker input and output sizes](../native-resource-streams/README.md).
For inline and direct screen updates, check the
[screen transfer directories](../native-screen-transfers/README.md).
For background changes, see the [dynamic tile lists and checkpoint comparisons](../native-tile-programs/README.md).
For initial loading, check the [stage job sizes and source offsets](../native-stage-jobs/README.md).
For title playback, see [attract input counts and reader admission](../native-attract-inputs/README.md).
For text timing, check the [dialogue readers, selectors and waits](../native-dialogue-programs/README.md).
For X1 movement, compare [held and released wall kicks](../native-wall-dash/README.md).
For all three inventory paths, check [armor bits and the pause-menu index](../native-pause-armor/README.md).
In X2 check the [Bubble Crab waterline](../native-crab-waterline/README.md) and [searchlight acquisition](../native-searchlight-bounds/README.md).
For X3 see [the timing of ice motion](../native-ice-handoff/README.md) on the two stage 02 slopes.
For X2, compare [Wire Sponge and ten links](../native-wire-handoff/README.md) and [Rideroid G landing, contact and jump decisions](../native-rideroid-contact/README.md).
For X3, check [Bit and Byte on eight retreat clocks](../native-officer-retreat/README.md).
For X1 defeat effects, check [late smoke and scatter allocation](../native-boss-scatter/README.md).
For X2 opening contacts, check the [Pararoid corner and floor probes](../native-pararoid-surfaces/README.md).
For X3 swimming, compare [Frog renewal and surface acceleration](../native-frog-swim/README.md).
For X1 and X2 scripted events, compare [rescue admission, rocket transfer and Pararoid retirement](../native-event-gates/README.md).
For all three games, compare [spike damage by surface and equipment](../native-spike-profiles/README.md).
For X3 mounted movement, see [landing edges and dash jumps](../native-kangaroo-inputs/README.md).
For X2 hit priority, see [Hanged Reploid support and head overlap](../native-hanged-reploid/README.md).
For X3 movement decisions, see [Kangaroo turns from idle](../native-kangaroo-turns/README.md).
For X3 player damage, compare [nonlethal wall and floor spikes](../native-spike-damage/README.md).
For X1 impacts, check [Armored Armadillo decisions and shake requests](../native-armadillo-visits/README.md).
For X3 ride armor, see [Kangaroo drill release under damage](../native-kangaroo-release/README.md).
For X1 controller visits, compare [cutter contact, trail positions and sled displacement](../native-weapon-timing/README.md).
For X1 item timing, inspect [placed pickups and sub-tank persistence](../native-x1-pickups/README.md).
For X1 contacts, compare [Launch Octopus and the intro stun shot](../native-player-contacts/README.md).
For X2 and X3 controllers, compare [defeat timing and Snow Rider movement](../native-actor-comparison/README.md).
For X2 and X3, follow [CX4 input counts and CPU writes](../native-cx4-inputs/README.md).
For linked actors, inspect [CF-0 role commands and the matching X3 data](../native-linked-roles/README.md).
For a frame address, see [timed actor scripts](../native-animation-graph/README.md),
[sprite assembly selectors](../native-sprite-assemblies/README.md)
and the [pose transfer queues](../native-pose-programs/README.md).
For the four Sea Canthller exit attempts see the [item selector](../native-code/x2/x2-shared-07dc0b.md)
and the [corrected interpretation of the capture](../../enemies/native/review/X2-SeaCanthller.md).
For changes to the level, follow [map commands from the stage directory to DMA](../native-map-programs/README.md).
For collision data, start with the [level package comparison](../native-layouts/README.md)
and [material probes](../native-materials/README.md).
For CPU port writes and the extent of opaque payloads, see the
[transfer directory and handshake tests](../native-port-transfers/README.md).

Start with the [coverage report](../../reverse-engineering-coverage.md) and the [call indexes](../native-code/README.md). This is a snapshot of the 41 assignments left in a batch of 100 shared routines. It is not a list of every unresolved target. A listing referenced by a later call can also cover part of a previously assigned routine.

Start from the indicated caller, check the runtime bank, direct page and M/X widths, and follow both return paths where applicable. Check whether a new listing already answers the question before creating another one. Include branch conditions, registers and flags on entry and return, structure offsets, pointer sources, and a minimal regression case. Label hypotheses and any behavior that still needs a live measurement.

## Working independently

- Record the base commit and game revision. See the [XSharp repository rules](https://github.com/sharivan/XSharp/blob/research/snes-trilogy-native-routines/AGENTS.md).
- For a review in isolation, use one report per game and address. Propose changes to the canonical notes separately. Do not hand-edit the generated call indexes, range catalogs or aggregate coverage.
- With the three configured test images, run `python -B tools/parity/annotated_routines.py` and `python -B tools/parity/test_annotated_routines.py` from the repository root to check the base. An address with a listing can still lack a behavioral test.
- For a small follow-up batch, run `python -B tools/parity/native_batch_check.py test_x3_drain_timing test_x2_crab_rematch`. Substitute the names from `native_review_batches.json`. This command checks the pinned images, instruction ownership, runtime addresses and executed test methods. It reports all invalid entries in the selection and leaves the global totals unchanged. Use `native_review_queue.py` for the complete audit.
- To check the same global audit with independent processes, run `python -B tools/parity/native_review_queue.py --jobs 3 --check-base`. The original 41 assignments run first. Follow-up modules run in separate processes and their observations are combined in the same module order as a serial audit. Each worker checks the image revisions. The parent matches instruction bytes, widths and branch outcomes to the listings. No observations are cached between audits. Omit `--jobs` for the serial path.
- Apply accepted findings to the local implementation with regression tests before claiming runtime equivalence. Sync the reviewed documentation to HunterBaseStudio after consolidation.

## X1

[12 assigned targets](../native-code/x1-calls.md). The last column gives a starting point for the review. The call index may also list other callers.

| Entry | Listing at handoff | Example call sites |
| --- | --- | --- |
| `80:8147` | Open | [JSR 80:A92C](../native-code/x1/x1-pool-f3cf-3d.md) |
| `80:8867` | Recheck existing listing | [JSR 80:9EBC](../native-code/x1/x1-pause-open.md) |
| `80:89BD` | Recheck existing listing | [JMP 80:9A4E](../native-code/x1/x1-pool-f3cf-0a.md) |
| `83:CBB2` | Open | [JSR 83:C6BD](../native-code/x1/x1-actor-armor-soldier.md), [JSR 83:D023](../native-code/x1/x1-actor-scrap.md) |
| `83:CC52` | Open | [JSR 83:CABD](../native-code/x1/x1-actor-armor-soldier.md), [JSR 83:887C](../native-code/x1/x1-ride-armor.md) |
| `83:CCBD` | Open | [JSR 83:CAC3](../native-code/x1/x1-actor-armor-soldier.md), [JMP 83:887F](../native-code/x1/x1-ride-armor.md) |
| `83:CD41` | Open | [JSR 83:C7CE](../native-code/x1/x1-actor-armor-soldier.md), [JSR 83:CA91](../native-code/x1/x1-actor-armor-soldier.md) |
| `84:9156` | Open | [JSL 82:EEEE](../native-code/x1/x1-actor-gulpfer.md), [JSL 83:BE7D](../native-code/x1/x1-actor-18.md) |
| `84:A041` | Open | [JSL 88:C442](../native-code/x1/x1-actor-26.md), [JSL 88:C57D](../native-code/x1/x1-actor-26.md) |
| `84:A544` | Recheck existing listing | [JSL 84:9EC9](../native-code/x1/x1-actor-62.md), [JSL 83:BE72](../native-code/x1/x1-actor-18.md) |
| `87:A452` | Open | [JSR 87:A20D](../native-code/x1/x1-actor-batton-bone.md), [JSR 87:A2D0](../native-code/x1/x1-actor-batton-bone.md) |
| `87:CEF3` | Open | [JMP 87:CD68](../native-code/x1/x1-actor-4e.md), [JMP 87:CD98](../native-code/x1/x1-actor-4e.md) |

## X2

[13 assigned targets](../native-code/x2-calls.md). The last column gives a starting point for the review. The call index may also list other callers.

| Entry | Listing at handoff | Example call sites |
| --- | --- | --- |
| `02:A381` | Open | [JSR 02:A98C](../native-code/x2/x2-actor-road-rider.md), [JSR 02:A182](../native-code/x2/x2-pool-f90d-24.md) |
| `02:A4CA` | Open | [JMP 02:A99E](../native-code/x2/x2-actor-road-rider.md), [JMP 02:A18B](../native-code/x2/x2-pool-f90d-24.md) |
| `02:A6B2` | Open | [JSR 02:A934](../native-code/x2/x2-actor-road-rider.md), [JSR 02:A270](../native-code/x2/x2-pool-f90d-25.md) |
| `02:A82B` | Open | [JSR 02:A978](../native-code/x2/x2-actor-road-rider.md), [JSR 02:A16B](../native-code/x2/x2-pool-f90d-24.md) |
| `03:B364` | Open | [JSR 03:B046](../native-code/x2/x2-morph-moth.md), [JSR 03:AB75](../native-code/x2/x2-pool-f653-2d.md) |
| `04:CB8E` | Open | [JSL 02:D526](../native-code/x2/x2-additional-checkpoints-06.md), [JSL 02:D536](../native-code/x2/x2-additional-checkpoints-06.md) |
| `07:A3C4` | Open | [JSR 07:9943](../native-code/x2/x2-actor-0e.md), [JSR 07:996D](../native-code/x2/x2-actor-0e.md) |
| `07:FDDC` | Recheck existing listing | [JSR 07:F933](../native-code/x2/x2-pool-f653-19.md), [JSR 07:FCCF](../native-code/x2/x2-pool-f653-19.md) |
| `07:FF45` | Recheck existing listing | [JSR 07:FAB7](../native-code/x2/x2-pool-f653-19.md), [JSR 07:FC4D](../native-code/x2/x2-pool-f653-19.md) |
| `08:A4D0` | Recheck existing listing | [JSR 08:A649](../native-code/x2/x2-pool-f653-0e.md), [JSR 08:A164](../native-code/x2/x2-pool-f90d-0f.md) |
| `08:C615` | Open | [JMP 08:B2BE](../native-code/x2/x2-service-08b957.md), [JSR 08:B39B](../native-code/x2/x2-service-08b957.md) |
| `08:CA5C` | Open | [JSL 05:88FE](../native-code/x2/x2-actor-48.md), [JSL 29:B766](../native-code/x2/x2-actor-5d.md) |
| `08:E47B` | Recheck existing listing | [JSL 00:C452](../native-code/x2/x2-pause-open.md), [JSL 00:886E](../native-code/x2/x2-service-07d081.md) |

## X3

[16 assigned targets](../native-code/x3-calls.md). The last column gives a starting point for the review. The call index may also list other callers.

| Entry | Listing at handoff | Example call sites |
| --- | --- | --- |
| `00:861F` | Recheck existing listing | [JSR 00:EF8B](../native-code/x3/x3-stage-route.md), [JMP 00:B0C7](../native-code/x3/x3-actor-6b.md) |
| `00:9619` | Open | [JSR 00:919D](../native-code/x3/x3-additional-checkpoints-00.md), [JSR 00:91AE](../native-code/x3/x3-additional-checkpoints-00.md) |
| `00:C987` | Recheck existing listing | [JSR 00:C7D3](../native-code/x3/x3-pause-open.md), [JSR 00:C873](../native-code/x3/x3-pause-open.md) |
| `00:DD55` | Open | [JSL 07:8140](../native-code/x3/x3-actor-07.md), [JSL 07:8157](../native-code/x3/x3-actor-07.md) |
| `01:819A` | Open | [JSL 80:C056](../native-code/x3/x3-actor-69.md), [JSL 80:C11E](../native-code/x3/x3-pool-f527-1d.md) |
| `02:D5DA` | Open | [JSL 08:C36C](../native-code/x3/x3-actor-drill-waying.md), [JSL 08:C435](../native-code/x3/x3-actor-drill-waying.md), [JSL 08:C75C](../native-code/x3/x3-actor-drill-waying.md) |
| `02:DFF7` | Open | [JSL 13:DA80](../native-code/x3/x3-actor-48.md), [JSL 05:AF30](../native-code/x3/x3-actor-63.md) |
| `02:E572` | Open | [JSR 02:E4F2](../native-code/x3/x3-actor-rolling-rock.md), [JSR 02:E3FB](../native-code/x3/x3-actor-rolling-rock.md) |
| `03:822D` | Open | [JSL 00:C442](../native-code/x3/x3-additional-checkpoints-14.md), [JSL 00:C51C](../native-code/x3/x3-additional-checkpoints-14.md) |
| `03:A25C` | Open | [JSR 03:9E7C](../native-code/x3/x3-pool-f7a8-19.md), [JSR 03:987B](../native-code/x3/x3-pool-f7a8-24.md) |
| `03:AFBA` | Open | [JSL 3F:ED50](../native-code/x3/x3-actor-64.md), [JSL 3F:EDDC](../native-code/x3/x3-actor-64.md) |
| `04:8CD4` | Open | [JSL 03:D926](../native-code/x3/x3-ride-dock.md), [JSL 02:FBBF](../native-code/x3/x3-pool-f527-19.md) |
| `05:A216` | Open | [JSR 05:A066](../native-code/x3/x3-event-20.md), [JSR 05:A07A](../native-code/x3/x3-event-20.md) |
| `05:B02B` | Open | [JSR 05:AD95](../native-code/x3/x3-actor-63.md), [JSR 05:ADA7](../native-code/x3/x3-actor-63.md) |
| `07:CAAC` | Open | [JSR 07:C91A](../native-code/x3/x3-actor-ganseki-carrier.md), [JSR 07:C9CB](../native-code/x3/x3-actor-ganseki-carrier.md) |
| `07:CB3F` | Open | [JSR 07:C89E](../native-code/x3/x3-actor-ganseki-carrier.md), [JSR 07:C8BC](../native-code/x3/x3-actor-ganseki-carrier.md) |
