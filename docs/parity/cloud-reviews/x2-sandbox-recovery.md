# X2 sandbox recovery on 29 December 2026

Three independent reports came from the Windows DX11 sandbox at `ca446c28`.
The [field intake](field-reports-2026-12-29.md) records R06, R14, R19, R20
and R21, plus a second Stag report on a later build. The logs and minidumps stay private. Each first failure was reproduced
in an isolated regression. These tests exercise the faulty call paths without
restoring the process or certifying the full stages.

## Stag, checkpoint 1, frame 17610

`Morgun.FireOne` reached the closed level asset cache for `MorgunFlame`.
The dependency walk recognized generic `Create` but missed `TryCreate`, the
operation actually used for this projectile. Explicitly preloading the child
in tests had hidden the omission. With only the encounter prepared and the
cache closed, 8 of 10 focused cases and 13 of 25 expanded cases failed.
The dependency walk now recognizes both spawn operations. The expanded
Morgun suite exercises the first and later volleys, including slot pressure.
The expected result is a working flame with the preload guard still active.

The [second Stag crash](field-reports-2026-12-29.md#r22-x2-stag-end-of-stage-crash-b159)
on `b278f85d` reached the same check from `Morgun.FireOne` at frame 6104.
The later test build still lacked the dependency change. Keep both
incidents under B159. Skipping the projectile would conceal the missing
declaration and change gameplay.

## Morph Moth, checkpoint 3, frame 39425

The event at (4992,1952) in stage 1 selects subtype 24. Its half-open
rectangle spans [4976,5008) by [1920,1984). At the reported (4976,1967)
the original `$02:EB33` writes horizontal targets 4864 and 4608 and vertical
targets 1792 and 1792. The packaged rectangle presents a single viewport.
The two horizontal targets are independent scroll words. A rectangle alone
cannot store them in their native order.

`$00:E166` advances the effective bounds. On three successive visits with
the camera held at 4864, the horizontal words are 4864 and 4862. The upper
check at `$00:E08F` precedes the lower check at `$00:E0B3`, so the scroll
remains 4864. The next subtype 28 at X 5104 updates only the near target
to 5120. With the earlier lock, the first three near values are 4866, 4868
and 4870 and each far word trails by four. Without it, the far word stays
4864. Dropping the request or swapping its endpoints changes the next door.

The controller retains directed native targets, clamps in that order and
publishes a valid viewport. This ordinary transition needs no warning.
Malformed external rectangles and inverted vertical requests still fail.
`tools/parity/test_x2_moth_corridor_bounds.py` executes the original request,
advance and clamp for eight edge controls and both histories at the next
door. Two of 44 managed camera cases previously raised an inverted-limit
exception. The final suite passes 45 cases, including broader bounds, door motion and X3.

## Overdrive Ostrich, checkpoint 2, frame 24306

The Ride Chaser route changes object graphics at runtime. Selection 11
uses the sky page shared with Stag (`$2A:BB24`). Starting on 11 could hide
the defect. Starting on 8, 9, 10 or 12 then selecting 11 tried to open
`Objects/X2/StagScenery.bin` after gameplay began. All four transitions
failed. With the complete stage loader, four out of five starts failed.

The stage loader prepares the shared page when the map offers selection
11. Later graphics transfers only select prepared data. The storm choices
8 and 9 still invalidate the earlier scroll. A missing optional plane leaves
the rest of the scene operational and reports one warning through the log
and console. A warning never authorizes reopening the asset cache in play.
All four missing-page cases and all eight packaged graphics tests pass.
Five starting choices each exercise five transitions with the cache closed.
The other three checks cover scroll lifetime and both storm selectors.

## What can keep running

A failed optional spawn is safe to decline before taking a slot when its
caller already accepts failure. `TryCreate` checks capacity and unprepared
declarations, including inherited ones. A missed preload reports a short
on-screen message as well as the log and console once per requested type
per level. Subsequent attempts can succeed after a proper loading phase.
Required creation, invalid definitions, failed initialization after changing
the object graph and unknown exceptions still follow the normal error
path. Retrying a partly applied frame could duplicate objects or leave
invalid links.

The [developer console guide](../../developer-console.md#engine-diagnostics)
describes local files, rotation and the fallback if the log cannot be opened.
No sound output or crash-dump publication is needed to exercise these paths.

## Relocking the X2 Intro camera

This is a separate sandbox reproduction found while checking B161.
It has no matching user dump. Start X2 Intro at checkpoint 1 and turn
on `camera_unlocked`. At the factory, the first room limit raises the
maximum scroll Y from 512 to 784. A later request changes only the top
and right edges. Turn the limits back on with X at (5915, 911) and the
camera at (5787, 802).

* With both triggers, the new range is 768 through 784. The viewport
  overshoots by 18 pixels. Restoring the old range sent the camera to
  512 and killed X on the next update. The [controller](../../../XSharp/Engine/Entities/NativeCameraBoundsController.cs)
  can now adopt the pending room before the player step when the free
  camera was active and only that room contains X. The same handoff
  initializes follow if the sandbox loaded with the constraints off.
  The two runs from the checkpoint retained 14 HP and continued walking.
* Moving X manually past the first trigger leaves the former world
  bottom at 736, above the requested top at 768. The old code passed
  an empty height to `NativeCameraBoundsControl.Request`. A top-only
  request now keeps the top and expands that stale bottom to 992. The
  warning records all three values. Repeating the request uses the
  corrected edge and emits no duplicate. At scroll Y 768 the viewport
  contains X. A valid range produces no warning.

The [automated cases](../../../XSharp.Tests/CameraConstraintObserverTests.cs)
supply the requests, positions and initial limits directly. They check
both startup states, repeated requests, warnings, ordinary follow and
players outside the destination. The walks and manual relocations were
separate packaged-level checks. The change preserves the independent
horizontal destination, complete rectangle validation and door tests.
The sandbox toggle is a debugging feature. The correction does not
establish an original-game route past the first trigger.

## Windows follow-up

Run the DX11 sandbox with output muted from channel creation. Check the
Stag checkpoint 1 opening volleys, walk through the first Moth lock and the
next door from checkpoint 3, and ride through the late Ostrich sky switch
from checkpoint 2. Confirm continuous control, correct camera and artwork
and no unexpected warning. Separately exercise a deliberately absent
optional declaration in a test fixture. Verify the HUD notice, console and
local file, including with the console closed during delivery. Fatal-error
reporting remains independent of this file.
