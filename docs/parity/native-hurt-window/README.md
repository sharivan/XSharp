# X2 damage and the first update out of recoil

[CPU steps](../native-code/x2/x2-shared-089a1a.md) ·
[Trajectory controls](../../../tools/parity/test_x2_late_actor_steps.py) ·
[Managed replay](../../../tools/parity/native_hurt_window.py)

With the same two-point request, the X2 USA CPU starts at an upward
speed of 512 subpixels per update without Body and 256 with Body.
The historical [player](../../../XSharp/Engine/Entities/PlayerX3HyperCharge.cs)
uses 512 in both cases. CPU and managed recoil states differ on **112
of 320** paired visits. HP differs on **0** visits. The accepted hit
leaves 14 HP without Body and 15 with it.

**Exit** is the first observation outside action $0E on the CPU or
outside TakingDamage in C#. Visit one captures the initial impulse in
each run. The CPU contact column gives the first visit with the left
contact available to the action. The C# event records the first
BlockedLeft callback and its TakingDamageFrameCounter. A dash means
the condition was absent through the 32 samples. Position refers to the
player origin after terrain resolution.

| Body | X | Wall | Left held from | CPU contact | C# event | Event age | CPU exit | C# exit | Recoil mismatches | First position difference |
| ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 136 | no | — | — | — | — | 31 | 29 | 2 | 18 |
| 1 | 136 | no | — | — | — | — | 22 | 29 | 7 | 2 |
| 0 | 136 | yes | — | 6 | 3 | 2 | 31 | 29 | 2 | 7 |
| 1 | 136 | yes | — | 6 | 3 | 2 | 22 | 29 | 7 | 2 |
| 0 | 136 | yes | 2 | 6 | 3 | 2 | 6 | 29 | 23 | 7 |
| 1 | 136 | yes | 2 | 6 | 3 | 2 | 6 | 29 | 23 | 2 |
| 0 | 137 | yes | 2 | 8 | 5 | 4 | 8 | 5 | 3 | 6 |
| 1 | 137 | yes | 2 | 8 | 5 | 4 | 8 | 5 | 3 | 2 |
| 0 | 137 | yes | 6 | 8 | 5 | 4 | 8 | 29 | 21 | 7 |
| 1 | 137 | yes | 6 | 8 | 5 | 4 | 8 | 29 | 21 | 2 |

## Why moving the start one pixel matters

- At X=136, the C# wall event occurs once at age two.
  [Player.OnBlockedLeft](../../../XSharp/Engine/Entities/Player.cs)
  requires age four. Continuous contact generates no further callback.
  The CPU reads the combined contact every visit. With left held, it
  sees the matching direction on visit six, starts 60 in +$6B, selects
  $12/00 and integrates once more before the terrain pass.
- At X=137, the first C# event occurs at age four. Left held from two
  ends recoil on five. Starting left one visit later than the event,
  on six, leaves C# in recoil through 28. Both inputs trigger the CPU
  exit on eight. The no-input wall control at X=136 confirms that
  contact without held direction is insufficient in both systems.
- Without a wall request, the CPU observes the old script sign before
  advancing the script. Its first idle update is 31 without Body or
  22 with Body. In the neutral X=136 runs the first ground reset
  occurs on 18 or 10. An additional CPU control at Y=96 yields the
  same release times into falling $08/02. The timer expires 60
  visits after the exit but the combined inhibit saved earlier in
  that update remains set through the decrement to zero.

## Reproduce the control

1. Set a fixed camera and face right, at rest and at 16 HP. Use a
   synthetic solid floor at Y=192, starting Y=175. For wall cases,
   add the solid column X=112..127, Y=128..191. Supply the listed
   horizontal held state directly, with no new directional edge
   required by the CPU wall branch.
2. The CPU test calls $08:DBE4 before the first $00:CE73. The player
   consumes $8E on visit one. Later passes combine the previous +$2B
   and +$2C at $08:943A. The CPU rows also sample requested position
   when $00:CF12 runs before terrain correction. With Body, X=136
   and left from two, the correction on six adds two integer Y pixels.
3. The managed fixture equips X2 Body when selected, uses the X2
   physics profile and calls `player.Hurt(player, 2)`. Visit one is
   the state immediately after that call. Later visits run
   [Probe.Tick](../../../XSharp.Tests/LadderGapPhysicsTests.cs)
   with animation enabled. Each invokes input, OnThink, OnPostRender
   and physics in that order. The test adds an empty TakingDamage
   sequence to the device-free sheet, using only the durations read
   from [Player.cs](../../../XSharp/Engine/Entities/Player.cs). The
   historical sequence totals 28 advances. Collision callbacks and
   OnAnimationEnd are live. No sheet image or sound is required.
4. Preserve the separate clocks when comparing an engine change.
   Verify the body-specific impulse before movement, the marker seen
   on entry, and continuous wall eligibility versus the single event.
   This test isolates those transitions. It cannot establish the
   scheduler alignment of a real hit between actor and render passes,
   the duration of managed protection after release, or whole-room
   parity. Probe.Tick omits the Sprite.OnPostThink countdown.

Run `python -B tools/parity/native_hurt_window.py` with
`XSHARP_TEST_ROM_X2` set to the pinned image for the CPU replay.
Add `--compare-managed` to repeat the .NET measurement. The
[receipt](comparison.json) records the input hashes and per-case
observations. [CPU columns](native.csv) include the current and next
contact flags. [Managed rows](managed.csv) contain
`case t x y vx vy hurt invincible landed elapsed state blocked events firstEventAge left locked hp` with no header.
Positions and velocities use 1/256 pixel units, positive downward.
Cases are `hurt2-body-mode` with modes 0 through 4 in table order.
See [X1 recoil](../native-x1-effects/README.md) for its separate
free-fall setup. The CPU test also compares X3 action dispatch with
supplied contacts and both body settings.
