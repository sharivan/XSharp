# Flame Stag rising shaft

The earlier lava shaft is independent of the
[central pillars and pool](x2-stag-lava.md).
The only source placement is stage 04 type three `$2E/$00`, event 21.
It supplies a proximity marker. The moving origin, vertical stop, vent
location, background anchors and X thresholds come from the
[controller](../parity/native-code/x2/x2-actor-2e.md) itself.

* The setup pass loads 33. Subsequent admitted visits decrement it with
  BG2 hidden, then the surface waits for player X of at least 800.
  The first integration follows that transition.
* BG2 uses integer camera top left plus (1920,1280) minus the moving
  origin. BG3 remains independent. Rising motion adds one subpixel of
  upward speed before integration and caps the stored magnitude at 320
  afterwards. An unsigned separation of at least 192 then sets 384 for
  the next integration. The close-range slowdown requires 384 before
  that override and is unreachable after the 320 cap.
* Contact includes equality. Correct Y by one before classifying depth.
  Ordinary contact requests eight damage. At least 256 pixels below the
  surface after correction is fatal, including during recoil protection.
  The engine preserves explicit invulnerability cheats.
* X below 656 during setup begins teardown immediately. Reaching 1168
  while active selects the delayed high exit, including the new left
  camera boundary. Shutdown hides BG2 for 21 further decrements.
* [Two linked actors](../parity/native-code/x2/x2-actor-31.md) use
  independent enemy records. The transfer child consumes commands before
  advancing group `$B3`. An image normally lasts eight visits, two during
  the jet. The mover starts at (920,1648) and spends 309 active visits
  before returning to its lower wait. Later cycles take 468. Six stage
  map programs replace three adjacent BG2 cells per call. The head and
  particles use resource `$32`, assembly `$37` and palette bank six.
* Surface spray consumes three random draws after obtaining its small
  record. [Projectile $0F](../parity/native-code/x2/x2-pool-fa37-0f.md)
  uses three draws during its own setup. Its second roll is consumed even
  though all Y candidates have the same capped result. A successful
  fragment request uses another draw, then the late effect pass makes
  two independent velocity selections.

`X2StagRiseTests` exercises thresholds, the first two displacements,
both exits, contact and depth, the held surface, clock-controlled shake,
linked lifetimes, the first and subsequent vent cycles, map neighbors,
page restart, spray occupancy and launch RNG. `X2StagVentArtTests`
checks four image hashes and pivots from the full 19-image group.
The initial source checks failed because no placement or sheet existed.
The independent projectile and fragment checks also failed before their
corresponding emitters were added.

The input data for these tests is synthetic or read from the packaged
level. Full Windows replay remains pending for inherited slot bytes,
camera transitions, player protection on every path, projectile hit
responses, blast effects and composited pixels. Counts above describe
controller visits, independent of video-frame scheduling.
