# Overdrive Ostrich. The shaft behind the rocket

Object set 11 in stage seven selects `$2A:BB24`. Its last three records
load bank `$82` once, then bank `$83` twice. The graphics worker writes
896 tile bytes at byte offset zero and two consecutive 2048-byte map
pages starting at `$1000`. The first page and its tiles match the existing
local stage-four resource byte for byte. Both maps are identical and all
their cells use low priority. The repeats sit behind both BG1 and BG2.
The first visible line starts one pixel after BG3 VOFS.

`test_x2_ostrich_sky.py` executes the original selectors and resource
workers. Object sets 8 and 9 overwrite those ranges for the storm. None
of the eleven other selectors writes there. Loading a
palette or replacing the rocket graphics after the arena transfer does
not evict the sky.

At boarding, `$01:CB7B` enables BG3 without changing its scroll. The
countdown retains the previous words for 120 visits. The next visit
subtracts eight from `$BF`, including wraparound. The actor continues
supplying the vertical delta through the camera transfer and the fall.
The last value remains available after the rocket is removed. The named
snapshot of the current player retains this latch. The movement tests
start with zero, one, eight and `$FFF8` in the vertical word and a
nonzero horizontal control.

A retry is different from an in-place transfer. Running the spare-life
path at `$00:99AA` with both words nonzero clears them during teardown.
On the next admission the main screen mask changes from `$17` to `$13`.
All four same-stage checkpoints share this behavior. A fresh player has
no boarding latch, even at the checkpoint that enters the arena directly.

`X2OstrichSkyTests.cs` covers admission, boarding, the first moving visit,
the arena transfer and checkpoint selection, light recovery, retirement,
another object set and both storm sets. The sky uses the existing local
compressed resource and the level palette. Its position does not depend
on the input source.

The evidence is specific to the background route. A full comparison of
all actors, palette updates, occlusion and the exact draw order of the
complete stage remains open.
