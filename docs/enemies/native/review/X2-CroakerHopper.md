# X2 Croaker Hopper

Reviewed the supplied event 17 packet identity and the X2 USA program
(637079014421563283CDED6AEAA0604597B2E33C). The supplied level 02
events include mobile placements at (432, 948) and (656, 884).

- $07:A653–A744 initializes 12 HP and 3 contact damage and retries linked
  event 18 allocation. $07:A745–A7CB sends a zero placement byte straight
  to the volley. Mobile placements read the scene condition, strict 64 by
  48 proximity limits, a 128-pixel home limit and the high nibble of the
  low RNG byte. $06:C4BB/C4CB hold the normal and post-rest choices.
- $07:A7CC–A949 and $07:AA12–AAFE coordinate idle repeats, the vertical
  toss and two hop patterns. The [two dispatch tables](../../../parity/native-code/x2/x2-actor-croaker-hopper.md)
  put a four-update delay before pose 6 on the first double hop. Single
  hops and both parts of the double hop prepare velocity before waiting
  at $07:AAF4 for the pose-6 marker. The following update applies gravity
  and displacement. The second hop retains zero horizontal speed after
  a wall contact.
  With activation at visit zero, [the CPU tests](../../../parity/native-croaker-hop/README.md)
  first move the single-hop body on 10 and start the two arcs on 14 and 45.
  The earlier managed fixture used visits 4, 14 and 40. These are controlled
  actions on stage 02 terrain, with the entrance timing supplied by the test.
  $07:ABD8–AE23 governs the companion and independent fall after release.
- $07:A94A–AA11 reads $06:C4DB backwards one update after consuming the
  volley marker and requests sound 2E. $01:CE56 handles projectile 05,
  its constant speed, 96 updates of movement and final blink. Frame 19
  is the existing assembly's projectile. $2F:B1D1 supplies the controller
  timings and pose selections for assembly 1C, including the separate
  mounted volley and retreat sequences. No media or ROM dependency added.
- $07:AAFF–AB42 implements a timed 180-update departure. The semantic
  condition defaults to active. A host can explicitly provide all four
  conditions. The opening weather bands now supply a default through the
  [low-band transitions](../../../parity/x2-sponge-weather.md).

The focused CroakerHopperReview tests cover activation, placement conversion,
proximity boundaries, body and animation timing, both spread directions,
projectile expiry and companion release. They are headless regressions.
The recorded volley window covers selected states. Collision uses engine sweeps and a local
rejoin check. Projectile pool arbitration, exact culling and blink phase,
detached companion damage responses, damage tables, native drops, departure
particles and global RNG order remain unverified. Full native parity is open.
