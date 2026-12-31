# P02. The repeated rise image at the first falling cell

This is a raw request-bit check. X3 US $04:8090 masks bit 7 when
comparing against the cached image. The error changes the state handed
to fixed armor slots without changing the displayed image or the
decision to upload it.

## CPU and BizHawk

Run `python -B -m unittest test_x3_live_pose` under `tools/parity` with
the existing X3 US image and hashed Catfish captures. The CPU starts
from the preceding low-WRAM observation and consumes the recorded input.
The test records writes and their PCs before comparing the result with
the next observation. It covers fifteen visits across six captures.

| Frost sample | Row in bank $3F | Countdown | $09EF, $0AFF, $0B3F | Transfer |
| --- | --- | --- | --- | --- |
| 88 | $CF09 | 4 | $19 | yes |
| 89 | $CF24 | 3 | $99 | no |
| 90, 91 | $CF24 | 2, 1 | $99 | no |
| 92 | $CF27 | 4 | $1A | yes |
| 499 | $CF03 | 1 | $17 | no |
| 500 | $CF24 | 3 | $19 | yes |

At 89 the row selection at $04:B8F6 calls $04:B967. $04:B9A9
writes $19 and $04:B9AD requests $99. Since $0A7C already holds
$19 the transfer through $04:BCA2 is skipped. $04:80AA caches $19
and $01:8387 copies $99 into each active follower. A new image instead
clears the pending bit at $04:BCB1 before the follower pass. The
ceiling hold and the following visit at 499 and 500 exercise that path.
Neons 106 advances the falling cell before requesting $12/00. The
first active slide at 107 transfers $27. Tornado Fang 1682 uses the firing variant $CFD9 → $CFEC, with $22 → $A2.

## Managed package

The unassisted Frost package on `424dfce3c` first failed at 89 with
$19 instead of $99. The earlier actor trace also shows the clear bit
on arms and legs through 91. Comparing only masked image numbers
hid the discrepancy. The first pass of the fix handled an ordinary
fall and still returned $19 in Neons at 106 because the wall request
was active by the end of that update.

The X3 follower now recognizes the first fall visit including its
outgoing slide request. It reuses the existing cache check. The six
focused windows in `X3AirPoseRequestTests` use only startup and BK2
inputs. `X3FrostSubmissionOrderTests` checks the raw X and active
follower requests on every task from 13 to 733 before the CX4 list
check. The scheduling portion still consumes measured actor inputs.
The [extra display at 734](p02-x3-phase-margin.md) remains open in
the independent engine.

One later window still fails independently. In [the climb](p04-catfish-climb.md)
the CPU has $19 at sample 359 and selects $99 at 360. The package
already shows $2B at 359. Its first timing divergence is at 155.
The live regression checks the distinct-image release at 59, before
that interruption. The CPU test retains the later $CF09 → $CF24 pair.
Recheck 359–363 on the original input after restoring climb interruptions.
