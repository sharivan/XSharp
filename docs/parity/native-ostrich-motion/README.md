# X2 Overdrive Ostrich on the stage-seven floor

[Speed changes](../native-code/x2/x2-shared-08eb87.md) ·
[Run and brake](../native-code/x2/x2-shared-08ebfd.md) ·
[Hop](../native-code/x2/x2-shared-08ecd7.md) ·
[Comparison](comparison.json) · [Probe](../../../tools/parity/native_ostrich_motion.py)

The isolated .NET 9 controller and the CPU agree on position, rates, ground
contact, action, step, timer and animation across 1,118 paired visits.
The running collision descriptor changes earlier in the ROM. Four visits
also expose a command ordering difference.

| Case | Player X | Brake | Sign change | Decide | Shape differences | Command count differences |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| run-right | 6280 | 84 | 107 | 149 | 42 | 0 |
| run-left | 6088 | 83 | 106 | 148 | 42 | 0 |
| hop-right | 6280 | 86 | 109 | 151 | 0 | 1 |
| hop-left | 6088 | 90 | 114 | 156 | 0 | 1 |
| marker-right | 6209 | 61 | 84 | 126 | 42 | 1 |
| marker-left | 6158 | 61 | 84 | 126 | 42 | 1 |
| after-right | 6210 | 62 | 85 | 127 | 42 | 0 |
| after-left | 6157 | 62 | 85 | 127 | 42 | 0 |

## What changes

- On each Run, the ROM installs the running descriptor at t1. The
  [controller](../../../XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs)
  keeps the standing posture through t42 and changes on t43. These are
  42 differences in each of six runs, all before the first movement.
- On Hop, the child step reads the preceding ground flag at t86 on the
  right and t90 on the left. The landing request at `$08:EDC4` precedes
  movement. The pass of 32 or more pixels then permits braking at
  `$08:ED2D`. Both calls reach the CPU queue in order, `$70` then `$72`.
  The controller returns only `$72` in its single Sound field.
- The marker cases put the post-movement body exactly 32 pixels past the
  player at t61. The running marker at `$08:F4A7` and the brake at
  `$08:EC53` give the same ordered pair. In the two controls one pixel
  farther ahead, the requests occur on t61 and t62 respectively and agree.
  These observations concern numeric CPU commands only.

## Reproduction and limits

Stage 7 event 99 supplies (6184,908). Visit zero starts Run or Hop at
step zero, HP 24, with the actor already facing the player. The camera is
(6056,812). Hold player Y at 768 to isolate the motion. The real CPU body
and terrain run from `$00:D211` with the stage foreground expanded in
memory. The .NET fixture initializes the selected action, health and
direction before the first visit. It calls the real controller and
[terrain resolver](../../../XSharp.Bosses.X2/OverdriveTerrain.cs) with
the same static material cells. The material lookup replaces the scene
host. Only the enum declaration is needed from CollisionData.cs.

The probe excludes player motion, combat response, other actors, rendering
and device output. The command comparison ends at the ring and at the
controller return. Queue consumption and playback are outside this test.

The [CPU table](native.csv) names the columns shared by the [controller
table](managed.csv). Both start with a case key. The CPU table includes
the header. Positions and rates are in 1/256 pixels, positive right and
up for rates. The shape column uses the decimal bank-relative pointer
for both sides. Grounded is the last terrain result. Commands use zero
for an empty field.

Run `python -B tools/parity/native_ostrich_motion.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` to rebuild the fixture.
Adding `--write` to that command replaces the recorded comparison.
