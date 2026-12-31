# P04 · Sea Canthller before the first projectile visit

In the current Release control before the fix, the positions of the
two firing parts and all 477 projectile records matched the private
reference. Four pending records exposed zero velocity. The
[CPU allocation control](p04-sea-linked-managed.md#motion-words-during-allocation)
confirmed that the launcher leaves both speed words undisturbed.
The dispatcher now exposes those words immediately on a reused slot.
[Setup](x2-sea-initialization.md) still copies the linked velocity for
a bubble and keeps the old velocity for a turret shot. Cancellation
before the first visit leaves the retained bytes intact.

| Displays | Slot | Pending velocity before | Pending velocity after | Velocity after setup |
| --- | --- | --- | --- | --- |
| 703, 704 | 1318 | (0, 0) | (−173, −479) | (123, −31) |
| 802, 803 | 1358 | (0, 0) | (166, −482) | (166, −482) |

These are 1/256 pixel units, positive Y down. The four affected
[slot and cancellation checks](../../../XSharp.Tests/X2SeaCanthllerAdmissionTests.cs)
failed before the change. All six cases pass with the new dispatcher.

## Reproduction

Build the Release tests with portable symbols. Set
`XSHARP_TEST_SEA_ENGINE` to the resulting assembly directory,
`XSHARP_TEST_SEA_TIMING` to the [prefix](p04-sea-wait.md#reproduce-privately)
and `XSHARP_TEST_SEA_BUBBLE` to the
[extension](p04-sea-bubble.md). Run from `tools/parity` with Python 3.14.

```sh
python -B -m unittest -v test_x2_sea_linked_managed.SeaCurrentLinked \
    test_x2_sea_fraction.SeaFraction.test_full_and_vacant_imports_through_the_current_route \
    test_x2_sea_wait_managed.SeaCurrentWait
```

The current controls match the selected files against the compiled
symbols and verify the stage package against the historical revision.
The older comparison remains available with `XSHARP_TEST_B2_BUILD`.

* All 588 observations from 218 to 805 use the normal projectile pass.
  There are 449 admissions. The test compares both part positions,
  animation flags, durations, HP, the order, latch and count. It checks
  every active projectile slot, ID, subtype, phase, position and
  velocity, including nine pending, 464 flying and four retiring
  records. No new projectile is held out of dispatch.
* Both import modes cover 256 initial fractions each.
* The controlled wait compares the 231 observations from 238 to 468,
  including the counterexample that incorrectly advances on every display.

Player, body, camera and attack inputs are supplied to the linked-part
control. This leaves independent scheduling, complete actor simulation
and final video composition open. The separate [B220 checkpoint
capture](b220-crab-scanout.md) has different starting conditions.
