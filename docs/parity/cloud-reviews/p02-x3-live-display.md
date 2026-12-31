# P02. Live Frost display calls

The packaged replay now derives all six display call lists from BK2
startup, controller input, the running actors and the US X3 image. It
compares each entry and return against the CPU export and supplies the
generated calls to the same clock as the standalone CPU test.

| Service | Visits on 13–733 | Master clocks on 733 |
| --- | ---: | ---: |
| $04:B94A animation | 4,510 | 6,458 |
| $04:AF13 charge palette | 721 | 6,102 |
| $04:8090 transfer decision | 721 | 230 |
| $04:BCA2 transfer | 178 | 3,126 |
| $01:A7BF flight steering | 209 | 284 |
| $02:FDE1 fragment display | 649 | 1,288 |
| Total | 6,988 | 17,488 |

Together they cover 2,924,740 master clocks. The 678 player ticks
and 3,832 other ticks cost 1,766,792 clocks, including 1,222 timer
expirations. The earlier actor clocks already charged this work from
measured inputs. Replacing those inputs leaves the total unchanged.

## Order and selection

- Start X and the gravity platform at their initial cursors. The other
  actors bind a group and selector on their first eligible dispatch.
  Follow the bank-$3F relative offset when bit 7 of the old flags is set.
- At 105, $04:B8F6 selects $5A then $5C. At 168 it selects $6E then
  $1E. Only the last selection reaches the tick. Installation and the
  discarded intermediate selection stay with the owning controller.
- A new palette pair is visible on the weapon change at 90. The charge
  increase at 683 reaches the palette operator at 684. The
  [repeated rise cell](p02-x3-live-pose.md) retains its request without
  issuing a transfer.
- At 238 and 363 the shield rebinds after advancing its old script.
  At 291 the hit bypasses the ordinary flight tick. At 349 the pickup
  holds the platform and shell pieces. The eight falling pieces split
  into two groups during the hold. Only the ice group keeps ticking.
- At 733 the tick pages are $09D8, $1118, $0B48, $1318, $0D18, $0D98
  then $1858 through $1958 at stride $20. The last eight belong to ice
  and shell pieces. Each of their ticks precedes its own flicker test.

## Reproduction and limit

Run `python -B -m unittest test_x3_live_display` in `tools/parity`
with the private X3 inputs and run `X3FrostSubmissionOrderTests` in
Release with the same BK2 and the Frost task export. Keep output muted.
The first uses the preceding low-WRAM sample for each bounded CPU visit.
The second advances the game continuously from the recording's startup.
It still supplies other measured services to the clock. The independent
engine still advances a task on display 734. Continue with mapped input,
the fragment controller and fixed armor in the same pool order.
