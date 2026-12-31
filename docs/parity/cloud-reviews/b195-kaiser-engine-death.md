# B195. X3 lethal contact and the held player speed

The periodic missile kills X at t149 of the opening route. In both
BizHawk runs the previous vertical speed is −19 and the new one is +45
(in downward-positive 8.8 units). X stops moving at (468269, 672868).
The speed registers keep (0, 45) throughout the 45 following visits.
Health reaches zero immediately. The native action is still $0206 on
contact, switches to $020C with pose 51 on t150, drops display bit 1
on t179 and enters $040C on t180. These are low-memory observations,
independent of how the host names the animation.

The two CPU alternatives reuse the same initial room. Holding onto the
wall through t174 yields (−256, 0). Advancing the jump by 20 visits
avoids the missile and reaches t190 with (0, 768). The
[three trajectory signatures](b195-kaiser-engine-death.json) include
all 513 post-scheduler visits. Each entry is four little-endian signed
32-bit integers for X, Y, horizontal and vertical speed in 8.8 units.
The CPU fixture stops before the HUD clears the health update bit.

Two other X3 contacts provide independent controls. Start at the
preceding Frost Shield sample and change only initial health. These are
experiments on the private P04 capture. The original recording survives
both hits.

| Contact | Damage | Lethal starting HP | Retained speed | Survives at |
| --- | --- | --- | --- | --- |
| Crablaster body, 3182 | 2 | 1 or 2 | (0, −595) | 3 |
| Crablaster shot, 3560 | 3 | 1 or 3 | (0, 192) | 4 |

The CPU selects request $8C on death. Through the next 45 visits both
branches keep their impact position and speed. A surviving contact
queues $8E and loads recoil on the next player dispatch. The host tests
inject the two actors at the same speeds and HP thresholds in the packed
X3 room. This isolates the damage receiver from the Frost Shield input
sequence and enemy placement.

Before the repair, six Release checks read zero for the four P04
thresholds and the air and wall hits. The engine now records the speed
that preceded the hurt initializer for an unmounted X3 player on the
native actor pass. The body still has zero physical velocity during the
death hold. The existing spawn code clears the saved controller value.
Direct death, earlier games, an incompatible source, ordinary contact
and late player physics retain their existing behavior.

The packaged final room checks the entire trajectory, the stationary
hold, the death animation, retirement and the return to checkpoint zero
with a new player at 16 HP. The engine enters its dying state at contact.
This does not guarantee the native last visible pose, particle timing,
full respawn timing or identical playback.

Use the private opening pair in `XSHARP_TEST_KAISER_LIVE`, the X3 image
in `XSHARP_TEST_ROM_X3` and the Frost Shield run in
`XSHARP_TEST_X3_CAPTURES`. From `tools/parity` run

```sh
python -B -m unittest test_x3_kaiser_engine_death test_x3_frost_player_recoil
```

Only regenerate the signatures with
`python -B test_x3_kaiser_engine_death.py --write` after validating the
opening pair. Run `DopplerSigmaLayerTests.LethalContact` in Release
with the three games' private stage packages.
