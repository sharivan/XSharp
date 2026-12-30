# P04 • The first idle visit after X2's capsule celebration

The first historical image and timer differences in **Moth Stage
(capsule)** occur together at sample **604**. The native CPU has
already finished the celebration. It selects idle image 0, loads
80 ticks and spends the first tick on that same visit. The expected
timer at the end of 604 is **79**.

This recording starts with an open body. Its inner contact is
separate from the [outer wait in reaching the capsule](p04-moth-wait.md).
All sample numbers include the saved state at zero.

## Reproduce three intervals on the CPU

The [controls](../../../tools/parity/test_x2_capsule_exit.py)
load the stage 01 foreground and the low-WRAM state immediately
before each interval. They run the ordinary $00:CE73 object pass
successively, supplying mapped buttons and clearing queue cursors.
No later observation supplies actor or player state. All 24 visits
match 192 player bytes at $09D8 and 64 body bytes at $0D18.

| Samples | What the CPU changes |
|---|---|
| 80–91 | Inner contact arms $08/00, then the body requests $9E at 81. The wait begins at 82 and switches to ground step $04 at 90. |
| 544–547 | $29:962F requests the exit action. $0A7B holds $B8 at 544. The player consumes it at 545 as $38/01. |
| 601–608 | The celebration selects its terminal record, exits and gives the next player visit to idle. |

For the first two player visits the input log still holds $4100
(Right and Shot). The body at 81 clears the port and player masks
after X has moved. A control that feeds the cleared value to X
too early gets the wrong X fraction (110 versus 227), X velocity
(0 versus 885 in 1/256 pixel) and charge clock (3 versus 4).
The remaining controlled visits use a zero mapped mask.

## Keep the terminal record for the release visit

| Sample | Player action/step | Raw image | Ticks | Body step and counter |
|---|---|---|---:|---|
| 601 | $38/01 | $D0 | 1 | $0C, 3 |
| 602 | $38/01 | $D0 | 32 | $0C, 2 |
| 603 | $00/00 | $D0 | 32 | $0C, 1 |
| 604 | $00/02 | $00 | 79 | $0E, 0 |
| 605 | $00/02 | $00 | 78 | $0E, 0 |

At 603, $08:B9BA and $08:B9BC clear action and step. Neither the
image nor its timer is rewritten. The body still has one release
tick left. At 604 the CPU writes the following fields in order.

| PC | Field | Value |
|---|---|---|
| $08:96A5 | Step $09DB | 2 |
| $08:C6C7 | Ticks $09EB | 80 |
| $08:C6D2, $08:C6D6 | Image $09EF | $00, then $80 |
| $08:C677 | Ticks $09EB | 79 |
| $08:C9C1 | Image $09EF | $00 |
| $29:9634, $29:963D | Body counter $0D4B and step $0D1B | 0 and $0E |

The [body script](../native-code/x2/x2-actor-4d.md) can first
load a walkout record on its next call at 605. The script writes
Left at 621, Up and Down together at 685, and Shot at 702. The
player's mapped mask sees those changes one visit later at 622,
686 and 703.

## Isolate the managed controllers

The test runs the compiled XSharp `999a448e` world, wait and
celebration controls without constructing the full scene. It
restores the open body for stage 01, supplies inner contact once
and makes particle allocations fail. The wait begins from the
observed capture Y of 297743 in 1/256 pixel. For this local floor
the fixture snaps integer Y to 1169 when it reaches 1170, keeping
the fraction. Ground contact at the end of 89 affects the pose
on visit 90.

* All 522 wait and celebration visits from 82 through 603 match
  the action, step, image without bit 7, timer, Y and vertical
  velocity. The recording keeps X at 409827 in 1/256 pixel.
* The control checks the body phase on 656 visits and the
  acquisition counter from 81. It also checks the walkout cursor,
  duration, held word and edge from 604. The input interval
  735–847 is supplied as a suspension of the body. During those
  [Giga Crush](../native-code/x2/x2-pool-f9ea-00.md) displays
  the last record stays at cursor 21 with one tick left. The next
  body visit consumes the sentinel at 848.
* The selector $1F63 is nonzero on 81–847. This spans 767
  observations with seven repeats of $09CB. The CPU timer at
  $0A43 stays zero across all 1,469 samples. The historical
  comparison reports 760 unavailable invincibility timers from
  the first gap at 81. Its reader excludes an invincible player
  with a zero finite timer. The count alone cannot establish the
  managed release sample.

`X2CapsulePlayerScene` can still present the final record when
the celebration reports completion. `BeginWalkout` clears that
override and releases input. For a full managed comparison at 604,
inspect the selected presentation and the underlying stand clock
after both the player and body have run. These isolated controls
end their player comparison at 603. The exact managed image and
timer that caused the historical difference, desktop rendering
and the complete world scheduler are outside this control.

Run `python -m unittest test_x2_capsule_exit` in `tools/parity`
with `XSHARP_TEST_ROM_X2`, `XSHARP_TEST_SCENE_DIR` and
`XSHARP_TEST_CLOCK_BUILD` set to the local ROM, pinned recording
root and .NET 9 test build.
