# X2 dash-stop transitions

`UseOriginalDashStopTiming` retains stored horizontal speed while a grounded dash stops. Releasing Dash enters post-dash without displacement, even if a horizontal direction remains held. The post-dash controller accepts a direction on its current input frame, changes to walking without displacement, then initializes walking speed on the following update. With no direction it waits eight controller updates, changes to standing while retaining the old stored speed, and clears that speed on the next update.

The source `Gap Jumps.bk2` observations at frames 292–306 and 2768–2778 cover both outcomes. Fresh read-only CPU callbacks show `$08:9D97..9D99` initializing an eight-update timer and `$08:9DB2` consuming it. `$08:9DC4..9DCA` tests current horizontal controls and branches to the walking transition before any motion. The original X2 USA ROM, BizHawk core and source hashes remain those documented in [movie calibration](physics-movies.md). `parity/gap-dash-stop-source.json` and its write CSV retain provenance.

The engine uses the existing serialized dash counter for the post-dash phase. The controller owns this duration independently of the visual animation. The X2 preset enables the policy; other profiles retain their previous path. Two device-free regressions compare the source X/Y/VX/VY sequences, including a release with a direction still held, a reversal into walking, and a fully idle stop.

`parity/gap-jumps-dash-stop.json` preserves a complete diagnostic after the initial dash-stop correction: the continuous prefix matches through frame **406**, with first position difference **407**, and a passing 20-update state replay from stop frame 293. The idle-stop regression additionally validates the later held-direction release case. Subsequent reports supersede this milestone; it does not establish full-movie parity.


## Natural expiry and adjacent ground contact

The original grounded dash initializes a 32-count byte, moves, then decrements it through negative at `$08:9CEF..9CF4`. In `Gap Jumps`, the 33rd movement update (3693) selects post-dash but still displaces at `0375`. The next update (3694) selects walking without motion and retains dash VX; 3695 initializes ordinary walking at `0178`. Natural expiry now uses that same original post-dash path, rather than directly moving at walking speed on 3694. The final dash displacement is a frame-local request consumed before a completed-update snapshot.

The following ground approach also exposed premature idle selection from one-pixel adjacency. X2 walking now consumes the preceding resolved contact, and adjacency callbacks leave that controller in charge of its transition. A stationary update deliberately requested by a controller does not clear stored horizontal speed merely because a wall is adjacent. The source's original 3707 walking release retains `-0178` without movement.

A controlled private BizHawk movie copy additionally holds Left on 3707..3710. Native 3707 still moves to its wall pushout and retains walking/VX; 3708 selects idle without displacement while retaining VX; 3709 clears VX. The original ROM/movie remain unchanged. `gap-dash-expiry.json` includes both the unchanged movie sequence (3688..3707) and every observed controlled state (3704..3712), the modified copy/capture hashes and the intervention description. The production player/world regression compares X/Y/VX/VY and the walking/idle/post-dash controller families for both sequences.
