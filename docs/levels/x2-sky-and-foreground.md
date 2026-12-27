# X2 sky, backdrop and foreground priority

A blank BG2 texel can expose CGRAM entry zero, a lower plane or an object.
The three paths need separate tests. Map tile index zero remains transparent.

## Stage backdrop

The palette commands in the stage package preserve a transparent first
pixel for rendering. The stage's CGRAM entry zero must also be retained
when a request actually writes the first color. `tools/levels/x2_stage_backdrops.py`
checks the selectors and emits the small color table. A partial request
which leaves that address untouched also leaves the visible backdrop
unchanged. The packaged X2 levels have 13 stage rows. The controls include
unverified custom data and other games.

In Flame Stag, selector 0, 3 or 4 sets color `$1C88`, while 1 or 2 sets
black. In Magna Centipede the stage color is `$1400`. Neither fill can
replace an independently drawn sky.

## Flame Stag

The stage setup at `$00:9DF6..9E11` enables mode 1. The transfers in
[the X2 stage jobs](../parity/native-stage-jobs/x2.md) resolve to 56
two-bit tiles and a 32 by 32 cell page. Both map transfers to `$0800`
and `$0C00` use the direct service with the same source `$7F:0000`. The
build reads the verified resources from the existing local input. No
source images, maps or binary resources are written into the asset tree.

BG3 repeats the 256 by 256 page behind BG2. The page uses indices 9 to
11 and 13 to 15 in the live background palette. Index 9 covers 54,311
pixels. At the entrance all six indices have the sky color (112, 152,
208). With selectors 1 or 2, index 14 becomes (128, 184, 240), revealing
the mountain detail. The test covers all five selectors and an
independent digest of the complete decoded index page.

Stage events 27 and 36 are family 1, selector `$3E`. The first resident
controller to initialize survives until an explicit removal. On a single
scan admitting both, the earlier record sees its peer at `$08:DEB4` and
retires. The remaining one writes unsigned half-camera scroll at
`$01:8AA0` even after it leaves the scan region. An imported controller
retains the two saved scroll registers until the next active update.
Pause, freeze and dialogue printing implement the corresponding write
holds. Other possible writers of the native inhibit bits still need
trace coverage. This BG3 operation does not replace the volcano's BG2
controller.

## Magna Centipede

At `$08:9577` the player loads the stage attribute from `$06:AF78`.
The update at `$08:94BD` applies it to the object flags. The placed extra
life uses the same table at `$01:E369`. The priority bits survive object
packing at `$00:D443`. The archived [source span](../parity/x2-strike-chain/source.json)
at `$06:AF22` supplies the table used to check stages 0 through 9.
Stage 5 requests OBJ priority 3 above high BG1. The other nine request 2.

The center of the first covered section at (896, 384) contains four
high-priority tiles and collision material `$0F`. The player draws above
that foreground, while the spotlight still tests the material at the
player point. Neither the collision map nor the priority of the tiles
changes. The test uses the shipped layout, scene, block and map records.

## Checks and remaining validation

Run the `X1StageBackdrop`, `X2StageBackdrop`, `X2StagScenery` and
`X2StagePriority` filters with `XSHARP_MUTE_AUDIO=1`. Before the changes,
14 backdrop cases, three BG3 checks and two priority cases failed.
The tests cover colors, pixel indices, admission with both slot policies,
saved scroll and the player and extra-life layers. Windows replay is
still required for final composited scanlines through camera transitions,
including pauses and capsule text, and for per-frame state of all visible
and invisible entities.
