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

### Body defeat and departure effects

The negative-hit path at $07:A6CD requests the common explosion and
calls $08:DFF5 with A zero. The selector shares the row-zero implementation
with Hanged Reploid. The RNG advances before item allocation. At Basic
Movements update 1723 the stage draw produces $1C84, the roll produces
$55D9 and the weather draw produces $01DA. The low byte $D9 selects small
health at (432,948) in the original item bank. Ordinary retirement skips
both defeat services.

During departure $07:AB20–AB2F skips the initial and terminal visits.
$07:AB75 checks the low three bits of $09CC and reserves a small slot
before drawing either random offset. An allocation failure spends no
draws. At update 1965 the two results $EBCD and $C390 place the particle
five pixels right of (432,948), with no vertical offset. Effect $10 on
sheet $17 uses the existing dust script and rises one pixel per moving
update. The isolated test covers all 25 observations from initialization
to the terminal marker using a digest of integer X and Y, timer, flags,
masked image and script pointer from slot $1818.

### Camera and projectile slot checks

Basic Movements records placement $17 in $0D18 at update 1041. The
initialization at 1042 returns before the link request. At 1043 the
higher slot $0D58 already contains an initialized $18. When the left
camera coordinate reaches 112, the body at X=432 is exactly 320 pixels
to the right. The unsigned $00:D813 lifetime check sends the body into
removal at 1105. It frees its slot at 1106. The companion enters removal
at 1106 and frees its own slot at 1107.

At update 1934 the weather actor occupies $1318 and the three projectile
requests occupy $1358, $1398 and $13D8. Each stays at (656,874) during
initialization at 1935. Movement starts at 1936. The
`CroakerCameraProjectilesWaitOnInitializationThenMoveAndBlinkOnTheLogicClock`
test checks a digest of 216 position and velocity records through 2005.
Separate headless checks exercise zero through three available records,
inherited subpixels, the final blink against $09CC and retirement after
96 movements. These checks do not imply whole-movie equivalence.

The focused CroakerHopperReview tests cover activation, placement conversion,
proximity boundaries, body and animation timing, both spread directions,
projectile expiry and companion release. Collision uses engine sweeps and
a local rejoin check. Other culling paths, detached companion damage,
damage tables, simultaneous departures and global RNG ordering remain
open.
