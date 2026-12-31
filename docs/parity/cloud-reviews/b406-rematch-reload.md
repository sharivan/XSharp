# B406 · The compiled X2 campaign reloads the rematch room

**The stage-12 callback selects stage 12 again and clears the rematch
mask.** In the hub control the requested checkpoint is one. The campaign
keeps variant four, the completed level ID, the eight weapon entries and
the eight recorded Maverick defeats. Enabling the short departure changes
the timing alone. Registering a map destination alone also leaves this
load request unchanged.

This follows [the native exit and selector comparison](b406-sigma-departure.md).
That study ended its host run at the campaign callback. Here the
production `X2StageCampaign` receives the callback and the observer stops
at the **next level-load request**. Hooking `LevelLoading` gives the stage,
checkpoint and progression before camera, player or room creation. The
test makes no claim about the visible scene after installation.

## Measurement on the December 31 build

The [tested build `12d90e3ea`](https://github.com/sharivan/XSharp/tree/12d90e3ea87b48a14846a9298e24379a6834dbf2) has all ten checkpoint
entries, including the hub. Its portable symbols identify
36 source documents used for the probe. The check also pins the existing
stage-12 package. The 461 player, callback and selector records of the
[earlier build](b406-sigma-departure.md#compiled-host-comparison) replay
identically on this binary, including the extra celebration, the long wait
and the short-path control. This addresses that comparison's pending
binary check. It does not establish general equality of the two builds.

The grounded test player enters `FinishX2Rematches` with a full room mask
and variant three. The campaign gets credit and variant four immediately.
The stock path uses neutral player ticks. The short control sets only
`X2VictoryBypass` after that call. From the initial request through the
last call before load, the probe checks that mask $FF, the credit and
variant four remain in place. The player clock stops on the first visit
in `Fade`, then an independent loop advances `FadingControl.DoFrame`.

- `no` and `yes` are campaigns constructed with the existing package.
  Only `yes` registers an explicit stage-selection destination. Neither
  preloads the eight acquired weapons. An attempted map open would stop
  these controls at its own marker.
- `selected` starts with the real stage selector. A 45-byte progression
  fixture supplies variant three, an open map, cursor 63, prior stage 12,
  three lives, 16 HP and eight acquired weapon words of $DC00. One Start
  edge chooses stage 12, checkpoint zero. The test uses
  [`PrepareStage`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2StageProgress.Handoff.cs#L18) and
  [`CreateCampaign`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2SelectedStage.cs) to bind the package.
  The resulting context starts with all eight weapons and defeats. The
  last column checks the eight weapon entries and exact set of cleared
  stage numbers again at load.
- The current checkpoint in the exit room comes from a test reference.
  The fallback is `customCheckpoint`. Opposing values expose precedence.
  The battle, arrival at the hub, message and selector presentation are
  outside these host controls. [B405](b405-sigma-hub.md) covers the
  native message.

| path | map or entry | current | fallback | player ticks | fade calls | requested stage | requested point | mask | variant | all eight retained |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| normal | no | none | 0 | 388 | 61 | 12 | 0 | 0 | 4 | False |
| normal | yes | none | 0 | 388 | 61 | 12 | 0 | 0 | 4 | False |
| normal | yes | none | 1 | 388 | 61 | 12 | 1 | 0 | 4 | False |
| normal | yes | 0 | 1 | 388 | 61 | 12 | 0 | 0 | 4 | False |
| normal | yes | 1 | 0 | 388 | 61 | 12 | 1 | 0 | 4 | False |
| normal | no | 1 | 0 | 388 | 61 | 12 | 1 | 0 | 4 | False |
| short | yes | 0 | 1 | 66 | 61 | 12 | 0 | 0 | 4 | False |
| short | yes | 1 | 0 | 66 | 61 | 12 | 1 | 0 | 4 | False |
| normal | selected | 1 | 0 | 388 | 61 | 12 | 1 | 0 | 4 | True |
| short | selected | 1 | 0 | 66 | 61 | 12 | 1 | 0 | 4 | True |

In every row the level definition is still the original stage package
and the completion flag remains recorded. A present checkpoint wins over
the fallback, including a current zero. The controls with neither weapons
nor defeat credits start and end without a full inventory.

## Where the two decisions diverge

1. [`FinishX2Rematches`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/X2RematchProgress.cs#L52) marks the
   level complete and records variant four. The long player path is a
   separate issue at [`SkipX2VictoryPose`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/StageProgress.cs#L159).
2. The [fade callback](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/BaseEngine.cs#L7509) delegates to the
   installed manager. In this ordinary rematch the
   [campaign handler](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Games/GameManager.cs#L601) falls through to
   [`ReloadLevel`](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/Games/GameManager.cs#L382). The registered map
   does not receive this callback in the tested context.
3. The [package reload](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/BaseEngine.cs#L3062) forwards the current
   stage and checkpoint or its fallback. The
   [rematch preparation](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/X2RematchProgress.cs#L31) clears the
   mask for a fresh load. The [load event](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp/Engine/BaseEngine.cs#L3164)
   then exposes stage 12 with zero bits set.
4. The [selector branch](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2StageSelectControl.cs#L249) can
   resolve stage five on a **new** confirmation with variant four. The
   separate native and managed confirmation controls in B406 demonstrate
   this. None of these ten callback paths invokes that selection before
   requesting the original package.

For the engine, test these as two separate changes. After correcting the
celebration, inspect the post-fade destination and preserve the selected
campaign context. Determine the native transition immediately following
the final stage scan before prescribing a particular map or direct-load
policy. The independent stage-five confirmation does not prove that
transition is automatic. The next useful host endpoint is the first
controllable player visit in the newly installed level.

## Reproduction

Provide a trusted .NET 9 test build of `12d90e3ea87b48a14846a9298e24379a6834dbf2` with
portable symbols and the X2 rematch metadata enabled. The standard
stage-12 package must match the original file in this repository. No
package is modified, rendered, copied to a report or installed as a new
level. Use an external temporary directory. The default page and
offline tests use the checked records. The live option compares all ten
load requests and all 461 earlier records again.

```sh
python tools/parity/managed_x2_rematch_reload.py --write
python tools/parity/managed_x2_rematch_reload.py --build "$XSHARP_TEST_X2_RELOAD_BUILD"
python -m unittest tools/parity/test_x2_rematch_reload.py -v
```

| observation | SHA-256 |
|---|---|
| stage input file | `b82a9cfb0b0467106cd5954a6325913513d07a21c1ec53d6970e969aa9debdd1` |
| ten load records, ASCII with LF | `c002153285373b4dea4a4434a7ebadc91198fe633a718f99c1f3bb0df87942be` |
| 461 replay records, ASCII with LF | `b92fdf0768b2bc86bcd8e0aedf312f3e1e190178c72272ebe83216e8653871ab` |
