# X1 stationary pose at movie start

The two late Intro movies both begin with low HP and neutral image
`$00`. The next image depends on the active script. In X1 USA Rev 1,
the player at `$7E:0BA8` has the remaining time at `+$13`, a script
pointer at `+$14..15`, and the current image at `+$17`. The animation
triplets in bank `$AF` contain duration, flags, and image.

| Sample | Controller | Cursor | Remaining | Observation |
|---|---|---|---:|---|
| 4/1170 and 5/0 | `00/02` | `A3F5` | 10 | Neutral cell within the tired script |
| 5/10 | `00/02` | `A3F8` | 10 | Image `1F`, the first tired atlas cell |
| 5/23 | `00/02` | `A3E7` | 2 | Firing image `31` |
| 5/39 | `00/02` | `A3EF` | 1 | Firing ends, tired image `1E` |
| 5/479 | `1E/04` | `A378` | 80 | Grounded encounter hold |
| 5/489 and 6/0 | `1E/04` | `A378` | 70 | Same normal idle cell, ten updates later |

The grounded encounter path at `$81:8B79` selects normal idle even at
two HP. The controller advances the script on subsequent updates. The
movie can include repeated samples without an update. The first blink
in clip 6 changes to images `01`, `02`, `01`, `00` at samples 80, 84, 92,
and 96. The hold also suspends the pose timer at `+$50 = 3`. After
release at 637, tired idle advances at 639 and the timer expires at
642. The restart at `$81:9572` leaves the first entry unconsumed.
The first two tired entries have identical images but different timers.

The strict X1 presenter reads the script independently of the shared
animation clock. It validates the restored cursor, duration and image,
and leaves motion, hitboxes and buster state untouched. Normal-speed
reference captures at both sample zeros match the standing silhouette.
Spot checks also confirm the blink order and the reversed tired atlas
order. The best neutral cell fits matched about 96.6% and 95.0% of
its opaque RGB555 pixels respectively. This supports the cell choice
while leaving differences in artwork or placement open.

`tools/parity/test_x1_intro_stand.py` checks the ROM and capture evidence
when `XSHARP_TEST_ROM_X1_REV1` and `XSHARP_TEST_X1_INTRO_CAPTURES` are set.
The seven captures have 136, 114, 0, 6, 332, 224 and 755 applicable samples
including both ends of each shared boundary. The `X1StandPresentation`
tests cover restoration, accepted updates, the hold and profile isolation.
The trace audit compares image, timer, cursor, sequence and atlas index.
Request-only updates use the separate [request check](player-request.md).

Continuous playback consumes each shared boundary once. All 1,565
applicable samples in the continuous transfer run matched those fields.
During capture and the rescue conversation the separate pose controller
owns X. Those samples must not emit an additional stationary pose. This
check covers the stationary controller only.
