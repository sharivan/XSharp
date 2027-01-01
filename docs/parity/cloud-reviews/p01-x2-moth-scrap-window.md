# P01 · X2 magnetic scrap in the small effect pool

The [small scrap controller](../native-code/x2/x2-pool-f653-1a.md)
installs a script and samples the target speed at $04:D859. It returns
at $04:D8AF before its first draw. Later slots run this setup in the
emitting pass. Earlier slots wait until the next pass. In motion,
$04:D8C2 calls the tight camera window at $00:D859 after checking the
field bounds. A piece outside that window continues moving.

The new trace exposes the existing controller and only identifies
small effects as $1A. Heavy pieces use another pool. The comparison
reads +$1A as the lower boundary, +$1C as signed upward speed and +$1E
as signed target speed. The target and speed are unknown before setup.
The draw bit is checked on every visit including setup.

The focused probe initially failed six cases and passed four boundary
controls. All ten passed with the correction. The full selection
of 288 xUnit tests passed. Two new comparisons
failed and the heavy-projectile control passed before the adapter.
The resulting scene comparison suite passed 384 tests.

In Burner, $18B8 has 266 observations and $18D8 has 111. Both retain
their own fractions. The two sampled targets are 269 and 569 subpixels.
All 377 observations agree on routine, subtype, position, upper and lower
bounds, speed, target and draw. This includes 369 hidden visits and
eight draws. The effect pool now links all 2,094 observations. The
remaining 225 unmapped observations belong to the weapon pool.

The same run agrees on 797 transitions and 2,071 direct plus 731
supplemental order pairs. The hidden visits leave priority unavailable.
Neither Neons nor Slope Jumps had a small scrap actor in the preceding
control runs.
