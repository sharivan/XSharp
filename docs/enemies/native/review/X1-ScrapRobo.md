# X1 ScrapRobo source identity

Keep this placeholder in generic idle. Its art points to `x1/32-object-32`. On the X1 revision pinned by `RomImage`, the event table at `$80:F8F3` sends object `$32` through `$80:FAC1` to `$83:CF70`. The sprite record at `$86:A646` selects group `$52`. The existing `tools/parity/x1_vile_poses.py` and `test_x1_vile_poses.py` identify this object and sprite group as the Road Attacker passenger (Vile).

The encounter logic requests projectile `$16` at `$83:D725`. The separate allocation at `$83:D78A` requests object `$33`, which dispatches to `$88:A382`. Neither call establishes an independent ScrapRobo patrol, beam, or Scrap pile spawn. A verified placement and controller for a distinct enemy are still missing. The dormant profile and existing encounter remain unchanged.

`X1ScrapRoboReviewTests` guards the idle policy and child bindings. With `XSHARP_TEST_ROM_X1` it also checks the dispatch, sprite group and allocation IDs against the source. These checks establish identity only. They do not verify gameplay timing or rendering.
