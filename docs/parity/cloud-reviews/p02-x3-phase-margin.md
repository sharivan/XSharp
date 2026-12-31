# P02. Sensitivity of the first discarded post

## Inputs

Use the [fragment clock export](p02-x3-fragment-launch.md) and
`X3TaskClockCaptureTests` with the private US image. The normal
trajectory begins at master counter 6,691,283,446 after the pause.
The last unpriced actor work before the first discard occurs at 663.
All 70 ordinary actor sweeps from 664 through 733 reconstruct their
intrinsic CPU cost from service inputs. Those inputs still come from
the CPU projection.

## Earlier work

The sensitivity test replays the 721 visits four times. It keeps
the camera walk, DMA, sprite lists, command program, controller and
interrupt timing. It changes only the unpriced actor work, after
the measured inputs have passed their individual assertions.

| Scale of unpriced work | Total change | Entry at 664 | Entry at 721 | Entry at 733 |
| ---: | ---: | ---: | ---: | ---: |
| 0 | −870,718 | −14 | 0 | 0 |
| 1 | 0 | 0 | 0 | 0 |
| 2 | +870,718 | −48 | 0 | 0 |
| 4 | +2,612,154 | −12 | 0 | 0 |

All differences are master cycles relative to the ordinary trajectory.
Each run first discards the post associated with display 734 after
135 command reads at 733. The interrupted PC is `$03:8DF0`. The
handler retries 20 times and the next task enters at 6,949,318,244.

## Final task

The second test changes only the start of task 733, which originally
entered at 6,948,586,944. The altered starts are deliberate controls.
No change is applied to a recorded BK2 or to ordinary gameplay.

| Offset in master cycles | Discard |
| ---: | :--- |
| −4,046 | No |
| −4,044 | Yes |
| −3,688 | No |
| −3,686 | Yes |

A cutoff on aggregate CPU work would miss the alignment of individual
polls. Scaling earlier residuals left this particular first discard in
place. That observation does not establish the same result for later
interrupts or for different actor inputs. Independent playback still
executes a player update at 734.
