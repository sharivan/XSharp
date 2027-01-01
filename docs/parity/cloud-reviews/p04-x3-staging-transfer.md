# Catfish object transfer and release

The [camera-to-worker clock](p04-x3-camera-staging.md) covered 42
grants. Nineteen other scans had a live loader at $40 and no worker
to run. All nineteen stopped at the grant interface. The new
[transfer path](../../../XSharpShared/Engine/Parity/X3CameraStagingClock.cs)
runs from $9C54 through both task returns, the admitted post and
the next $9987. It shares the event scan, sprite submission, CX4
command and scheduler with the grant and ordinary return paths.

## The two waits

At $B239 the worker has released $F5. The [loader](../../../XSharpShared/Engine/Parity/X3StagingTransfer.cs)
takes the destination from the active six-byte record. Its resource
selects the script at $08:D7C9. A row adds a complete eight-byte
transfer to the existing queue and increases $1F38 by half its
sixteen-byte unit count. The high destination byte wraps separately.

$B315 checks the budget before $B327 reads a possible $FF marker.
The returns to $B31F and $B331 restore the same word indexes, but
only the second skips the marker on a successful retry. Both use the
new queue cursor. On the final row the task publishes the resource
attributes and requests the palette before yielding to the next
record. A later visit consumes the group terminator, releases the
descriptor at $815A and continues scanning from $50.

| Heart Tank display | Budget in | Bytes appended | Budget out | Boundary |
| ---: | ---: | ---: | ---: | --- |
| 312 | $00 | 1,024 | $20 | Script marker |
| 313 | $22 | 1,024 | $42 | Upload budget |
| 314 | $00 | 0 | $00 | Script marker |
| 315 | $00 | 512 | $10 | Next resource |

In Neons the second visit starts with a free budget, so the same
three rows take three visits. The climb has two contiguous rows of
288 and 256 bytes on display 530. On 539 the final row crosses the
budget threshold but completes without another budget wait.

## Measurements

| Route | Visits | New records | New bytes | CPU from $998C to $8131 | All DMA operations | All DMA bytes | Elapsed from $9C54 to $9987 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 7 | 5 | 4,608 | 45,370 | 30 | 12,704 | 1,618,480 |
| Neons to Heart Tank | 8 | 6 | 4,992 | 55,836 | 34 | 13,984 | 1,840,550 |
| Climb to body armor | 4 | 4 | 2,592 | 36,018 | 15 | 8,064 | 1,059,826 |
| Total | 19 | 15 | 12,192 | 137,224 | 79 | 34,752 | 4,518,856 |

Time is in master cycles. The 86 sprite records use 67,103 device
cycles. The full interval includes 3,924,980 task clocks, 181,216
handler clocks, 280,100 DMA clocks and 3,314 DRAM refresh stalls.
The two task returns alone cross 103 refresh stalls.

Use the [private exporter](../../../tools/parity/x3_staging_work.py)
with the US image, verified captures and a work directory outside Git.

```sh
python tools/parity/x3_staging_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK" --scatter
```

The new `scatter.jsonl` is separate from the existing `staging.jsonl`.
The [test](../../../XSharp.Tests/X3StagingTransferTests.cs) checks the
inputs by digest and starts each visit at the observed camera phase.
It compares the queue bytes, script and record cursors, attributes,
budget and palette against the saved display. The next BK2 input
drives controller polling. The following display checks both pads,
the counters and the stacked PC. The CPU replay supplies the three
elapsed boundaries. Negative cases include an intervening task,
a stale continuation, an invalid palette or script, a full queue
and an early VBlank. This isolated measurement still receives the
earlier loader state at each scan. It does not test rendered pixels.
