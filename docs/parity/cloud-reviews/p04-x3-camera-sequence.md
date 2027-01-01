# Catfish camera and scheduler continuity

The [initial player load](p04-x3-saved-player-return.md) and four
[object groups](p04-x3-staging-sequence.md) now share a running
[clock](../../../XSharpShared/Engine/Parity/X3CameraSequence.cs).
The earlier isolated entry lost both counters at the first visit
when their observations were removed. With the descriptors also
removed, its next player fetch at Heart Tank 306 was 3,668 master
cycles early.

## Boundary

The sequence starts once at the saved VBlank. Its first post reads
the first controller row. The producer supplies intrinsic CPU work
from $9987 through the call to $9C54, the live event links and the
scene at that call. An object marker supplies a request only on
installation. The scheduler carries its own phase, both pads, task
and video counters, worker and loader. The clock advances through
the event scan, sprite commands, scheduler, DMA and controller polling.
A discarded post consumes two inputs for one player dispatch. The
last task ends at the acknowledgement without inventing another input.

| Recording | Player visits | Discarded posts | Sprite records | Normal DMAs | DMA bytes | Final checked $8131 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 481 | 0 | 2,298 | 1,359 | 440,224 | 4,971,756,286 |
| Neons to Heart Tank | 701 | 0 | 3,922 | 2,365 | 690,912 | 4,762,683,510 |
| Climb through display 966 | 958 | 8 | 7,251 | 3,694 | 972,800 | 5,317,001,842 |

The [managed comparison](../../../XSharp.Tests/X3CameraSequenceTests.cs)
checks every dispatch, camera call, CX4 cycle count and both polling
counts, post clear, pad history and counter pair. It predicts all
eight discarded posts in the climb. Six commands finish on the
following display. The first unsupported call is display 967. Its
two window descriptors request HDMA. Rejection preserves the last
player boundary for retry.

## Reproduction

Use the authenticated US image and captures. The [exporter](../../../tools/parity/x3_camera_work.py)
writes three new private compressed files outside Git.

```sh
python tools/parity/x3_camera_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK" HC NC AC
```

The export verifies all 2,545 input observations against the full
low WRAM. It removes the loader and worker descriptors, both private
stacks, transfer variables and stored request. It also removes the
input histories and task and video counters from the producer.
The tests authenticate the uncompressed data. The absolute times
are comparison fields only. Both clocks assume the receiver is ready
where a command is pending, as in the independent CPU probe.

The actor producer and its work still come from that probe. This
experiment covers the return clock, with no timing exports used during
gameplay. It does not establish whole-scene or image parity.
