# The seven missing stage weapon families

The first packaged launch check failed for all seven selections. The profiles
and charge dispatch now instantiate real player weapons, including the children
that own a hitbox or continue after the leading shot ends. The private build
derives graphics from the matching local reference. Generated banks stay in
the build directory.

## Contracts checked against the reference routines

| Game and weapon | Ordinary and charged behavior exercised | CPU regression under `tools/parity` |
| --- | --- | --- |
| X1 Electric Spark | Probe before movement, split on the terminal contact, respect limited slots and grow the charged pair with a single debit. | `test_x1_selected_launch.py` |
| X1 Fire Wave | Predecrement the repeat counter only when eligible. Water and solid probes differ. Seed ground fire before movement and let children outlive the wall contact. | `test_x1_fire_wave.py` |
| X1 Homing Torpedo | Scan fifteen slots, keep the first integer tie and reacquire one visit after loss. Stop the charged spread at a failed allocation. Emit exhaust before travel. | `test_x1_homing_torpedo.py` |
| X1 Storm Tornado | Grow in place, then travel even after hits. Use separate drawing and hit regions for the halves and preserve one owner. Derive boxes from the animation flags. | `test_x1_storm_tornado.py` |
| X2 Magnet Mine | Release the shot count on attachment, redirect attached peers, preserve the explosion tail and grow the charged field with its own meter gate. | `test_x2_magnet_mine.py` |
| X2 Silk Shot | Split with partial allocation, retain motion material, form a group across 31 moves and debit it separately. Cover the release edge, refills and failure to obtain a slot. | `test_x2_silk_shot.py` |
| X2 Sonic Slicer | Split before motion, consume side then vertical contacts on the following visit, use independent effect histories and allow the charged fan above the camera. | `test_x2_sonic_slicer.py` |

### Two failures after launch

* The charge controller could lose a Silk Shot group on release. The mapped
  press tested at `$08:C475` precedes the held word at `$08:BBD1`.
  A partially allocated formation already owns the charge lock. The owner,
  remaining slots and new shot request are separate checks.
* Moving only the displayed sprite of an attracted shot left its controller
  at the old point on the next update. The native scan at `$08:E67A`
  displaces eligible slots before the first overlap at `$08:D81F`. Use the
  sign of the 16-bit coordinate difference and preserve the fraction in both
  positions. An inert first overlap can prevent absorption even when another
  shot also intersects. The two projectile-owner cases first failed and then
  passed with the displacement hook.

## Evidence and limits

On 29 December 2026 the seven CPU suites passed 36 tests in total. The managed
X1 and X2 control runs passed 89 tests each, including 22 shared art checks
in both runs. The packaged set passed the seven launch cases and four Silk
Shot formation cases. These totals overlap. The tests cover selected states,
resource metadata and transitions. They leave other targets, collision
histories, final compositing and frame-by-frame movie certification open.
See the individual controls and tests for pool limits and failure branches.
