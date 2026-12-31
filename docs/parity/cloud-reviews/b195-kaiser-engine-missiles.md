# B195. Kaiser Sigma's missiles and the first impact

The [wall route](b195-kaiser-redirect.md) identified the turn and the
first player hit. Its original capture ended the per-display VRAM dumps
too early to compare the impact with the packaged game. This follow-up
keeps that route and its four setup writes. The additional readers record
eight projectile slots from $1318 and extend VRAM through display 6922.

## Original CPU and display evidence

For the opening, t1 is the first player update after the hold. Producer
6398 + t reaches the screen one display later. This association is
checked against the physical OAM upload. The comparison uses the full
256 by 224 buffer at native 8:7. Both muted BizHawk 2.11 BSNESv115+
runs completed 7,501 displays at 100%, one continuous and one advanced
and paused before each read. The inputs, complete RGBA sequence, existing
domain receipts and the 3,413 new projectile records agree. The two X11
startup warnings per run match the previous captures. No Waterbox hash
warning occurred.

* At t94, $05:9F29 reads (1945,2623) after movement. The free $1358
  record still has queue 4 from Cap's $2C/02. Neither the caller nor the
  $2C/06 initializer writes +$04, +$07 or +$12. Controlled CPU trials
  vary the fractions, queue and all four launch indices. At t95 index 1
  starts at (1889,2583). Pose 29 first appears at t96.
* At t134 the wall redirects the shot at (1812,2583). The early jump
  gives velocity (124,496)/256. At t149 X takes 8 damage, capped at
  his remaining 3 HP. The shot enters state 4 at
  (1819 + 68/256, 2612 + 16/256). The $02/05 effect starts at the
  integer position. Both stay visible through t179. The shot releases
  at t180, when the effect changes to pose 6. The final pose ends at
  t200. The two player HP controls and the later jump also run directly
  on the CPU. With 16 HP the shot releases on the next visit. The later
  jump gives a vertical velocity of 2 and a hit at t174 at (1812,2663).
* At display 6548, the effect from queue 0 precedes the missile from
  queue 4. Earlier opaque objects win before Mode 1 compares each winner
  with the backgrounds. The two-object projection retains 208 effect
  pixels and 112 missile pixels. Its 105 consecutive displays cover
  29,950 opaque positions. Across the complete physical scene, 12,418
  show the missile, 14,196 the effect, 2,729 earlier objects and 607
  high BG1. The original test checks the row limits and RGB5 at each
  position using OAM, VRAM, CGRAM and the captured image.
* The four $2C/08 shots use a separate, isolated CPU control with X
  fixed at (1856,2743) and the player pass omitted. $02:E11F takes the
  positive step at a half turn. $04:E94C advances the pose before
  submission. Contacts with the floor on t305, t306, t310 and t311
  invoke $04:E9A0. Each leaves state 4 for one visit. These visit
  numbers use the isolated clock from `test_x3_kaiser_attacks`.

## Packaged Release

Before the change the previous body position placed the periodic shot
one pixel late. Hits occurred on t150 and t175, the t190 Buster control
missed and no impact appeared. The four steering shots also diverged at
the turn and the first pose change. The room tests now cross the marker
and hatch, shorten Cap's fight and initialize the combat boundary once.
They import X's subpixels, RNG, both clocks and the previous projectile
queue where applicable. X and the shot advance through ordinary updates
after that boundary.

The [reference](b195-kaiser-engine-missiles.json) stores grouped SHA-256
digests of 105 ordered, indexed two-object planes and both 15-color rows.
The tests reconstruct the planes from actual Release render submissions
with and without native slots. They also check the absence of either draw
at t201. A shortened lethal Buster control sets Kaiser to 1 HP before
the hit. It checks the separate missile effect on the ordinary layer,
the absence of the missile draw and the subsequent foreground bursts.
A full small-effect pool must still allow retirement.

The comparison excludes the other actors' rendered pixels on the host.
The shortened Cap path assigned $1858 to the effect in the slot-enabled
control, compared with $1898 in the original. In the synthetic 20-visit
advance, X reaches integer x=1814 at t134 where the CPU reads 1813.
The angle and t190 damage still agree. The difference remains open.
The later jump controls and the four steering shots have CPU evidence
only. This does not certify full playback, a display backend or audio.

## Reproduction

Use the existing private X3 USA image in `XSHARP_TEST_ROM_X3`, opening
pair in `XSHARP_TEST_KAISER_LIVE`, defeat pairs in
`XSHARP_TEST_KAISER_CONTROLS` and extended pair in
`XSHARP_TEST_KAISER_MISSILES`. From `tools/parity` run

```sh
python -B -m unittest test_x3_kaiser_engine_shots test_x3_kaiser_redirect test_x3_sigma_colors
```

Only when a replacement pair is needed, set a fresh private directory
outside the checkout and use the original isolated capture wrapper.

```sh
python -B test_x3_kaiser_engine_shots.py --capture --base "$XSHARP_TEST_KAISER_MISSILES" \
    --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B test_x3_kaiser_engine_shots.py --write
```

Run `DopplerSigmaLayerTests` in Release with the packed final room,
effect tables and actor banks installed. No emulator files are needed
for that step.
