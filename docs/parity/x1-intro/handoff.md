# X1 Intro investigation paused for enemy controller work

See the [December 24 resume notes](../../development/goal-status-2026-12-24.md)
for the latest dialogue, shot and animation checks. This earlier report
preserves the original investigation and outstanding independent starts.

This is a review of the seven recorded segments, from the first highway
screen through the password screen. The [index](README.md) links the
individual investigations, references and the reproduction commands.
The baseline before the controller lifetime changes was `4b042502`.
The 22 replay configurations were regenerated at the pause boundary.
In the continuous transfer-timed run, all seven segments have empty
`firstMismatch` entries for the measured fields. Independent starts and
unsupplied timing still diverge. The next investigation starts with
checkpoint respawn.

## What is established

* The seven captures contain 9,341 input rows and six shared boundaries.
  The continuous run starts at the first saved state. The restored run
  reopens the input stream at the boundaries and exercises serialization
  during the sequence. In the current validation the CSV files and the
  compressed scene files were byte-identical, covering 9,342 observations
  including the first state. Both runs used original slots and transfer
  timing. This is a test of engine continuity, not proof that the engine
  reproduces every state of the original.
* Clip 0 covers the load transition, the pending [lighting marker](highway-lifetime.md),
  READY, initial shots, Crusher, the first Bee Blader and its rotor.
  Clip 1 continues through Ball De Voux and the second Bee Blader.
  The two selected arrival image sequences passed the existing
  [composited image check](bee-presentation.json) against normal-speed captures.
* Clip 2 covers the collapsing highway, the first checkpoint and Bomb Been.
  The [checkpoint](camera-locks.md) owns the shared slot at `$1D48` on
  samples 37 through 116. The crossing at 117 releases it. The controller
  tests include pending and active restores, a full bank and invalid records.
* Clip 3 covers five Jamminger allocations and the moving highway light.
  Across the route the camera tests cover 2,112 lock observations and
  2,382 line observations including the last side seen by each splitter.
* Clips 4 and 5 cover traffic, chassis, passengers, projectiles, and the
  [carrier](carrier-slot.md). Across clips 4–6 the audit found 3,651
  carrier records and 56 audio requests, two for the approach and 54
  for the engine. These checks measure commands before mixing.
* Clip 6 covers Vile, capture, the NPC rescue and the transition to the
  password screen. The [projectile checks](rescue-shot.md) include
  1,010 capture observations and 116 rescue observations with pending
  creation, hidden states, impact and retirement.
* Both muted Sandbox builds completed a 420-frame startup check of stage 0.
  The managed suite passed 9,095 cases. Its one skipped capture test
  subsequently passed in a 25-case highway run with the recordings mounted.
  The Python parity suite outside the report module ran 439 cases with
  two skips. The separate five-case chassis run passed with the live trace.
  A repeat of the lighting and collapsing-road presentation checks
  passed on both Direct3D 11 and OpenGL after earlier timeouts under
  load. Historical video rechecks need the external Iceless and Penguin
  captures.

## Outstanding work, in dependency order

1. **Respawn.** [Checkpoint 2](checkpoint-restart.md) is a distinct native
   record, not checkpoint 1. Count the carrier event in the exporter, rebuild
   both package and editable project, record the point when requested, and
   restore the selected point when importing a movie. An import just after
   clip 2 sample 117 must not recreate the consumed marker during its first
   camera scan. Test a death and reload at the carrier. Keep the special
   point 3 separate from ordinary gameplay.
2. **Shared events.** [Original slot evidence](event-reservations.md) covers
   the 185 carrier request observations and five foreground edits. Pending
   changes need tests of allocation failure, order before column scanning,
   release, restoration, and the second map write without a second output.
3. **Deck and road visibility.** Both decks retain a previous slot position
   on allocation and initialize hidden with one HP. Compare 121 occupied
   samples and 95 submissions. The first visible samples are 0:2324 and
   1:604. The last 11 live samples of each fall are outside the draw
   window. The separate collapsing road controller has 39 hidden falling
   observations among 262 falling observations in clip 2. At 412 the
   section stops drawing, but it remains active until 419. Preserve rider
   motion, physics and the wider retirement window.
4. **NPC and presentation.** The rescue NPC's positions match all 1,417
   sampled records. The stored velocities and submission flags still need
   work. Inspect 6:1303–1629, 2146–2148 and 2718–2719, separating a held
   image during the music transfer from a new submission. Check the
   existing single rescue projectile crop against every animation phase.
   Measure stereo placement, channel contention and the audible result
   independently of the carrier request queue.
5. **Regression acceptance.** Road Attacker remains incomplete. Review
   independent starts and the untimed run, all remaining invisible slots,
   graphical state, audio and other unmatched state. Retain comparisons
   from frame zero and all inputs. Register a movie in the verified set
   only when the complete scene agrees without pacing supplied by the
   capture or any state corrections. No Intro movie currently qualifies.

The evidence above is independent of local work-in-progress patches.
The latter are not part of the runtime. No original game images, ROMs or
input recordings are included in this handoff.
