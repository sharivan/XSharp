# X3 Frost Shield and the air-dash recovery pose

[Managed controls](../../XSharp.Tests/X3FrostRecoveryPoseTests.cs) ·
[Player presentation](../../XSharp/Engine/Entities/PlayerBusterCharge.cs)

The steering and expiry exits from horizontal air-dash recovery both
set bit two of the player's +`$87` before requesting a fall. At
`$04:84F7` the set bit takes the direct selector `$57` at `$04:84FB`.
This skips both the velocity initializer and the normal firing selector.
The image is 27 for the whole fall, even with a special weapon selected
and a positive firing timer.

The private Frost Shield measurements in research revision `60ddf7b9`
distinguish the two entries. Each sample denotes a display observation.

| Exit | Request | Observations with image 27 | Landing | First vertical speed in native 8.8 units |
| --- | ---: | --- | ---: | ---: |
| Steering | 4116 | 4117–4129 | 4130 | −64 |
| Expiry | 5384 | 5385–5398 | 5399 | −512 |

In both cases the original routine advances the four-tick pose cell
on entry. Forcing the usual firing selector `$07` produces image 36.
The socket lookup at `$01:8C42` then returns a displacement of 23
pixels toward the facing side and seven up. The shield remains
attached. Image 27 has no socket. The weapon instead enters removal
after decrementing its timer. The ROM controls compare every low-WRAM
byte over 16 and 17 observations before changing only the selector or
the recovery marker for the neighboring cases.

The managed arm already loses its socket at this boundary. The displayed
fall row still required an empty weapon selection, so it chose image 36.
The regression holds the firing timer across each interval and also
checks an ordinary fall without preceding recovery. The normal shooting
row remains available there. These controls cover the presentation and
the first socket test. They do not establish the full motion, weapon
lifetime, landing handoff or scene order.
