# X3 Catfish · Two dialogue HDMA channels

The [continuous camera return](p04-x3-camera-sequence.md) previously
rejected the first display request for WH0 and WH1. The new
[window clock](../../../XSharpShared/Engine/Parity/X3DialogueWindowClock.cs)
uses the two direct channel programs prepared by the preceding visit.
A changed pointer or count while drawing the next rectangle cannot
change the active scan.

## From a shadow to two active lists

On the ordinary NMI path, enabling one direct descriptor adds 392
master clocks at $7E:2166, before fills and general DMA. Both together
add 784. The path through $231B also adds 110 around the 80-byte MVN
at $2326, which costs 52 per byte. With the same inputs and queues,
disabling only those two descriptors gives 7,822 CPU clocks instead
of 12,876 for OAM and a full palette. With only OAM the corresponding
figures are 7,538 and 12,592. The copy and setup are CPU work.

The window clock reads the staged counts at $0952. A zero in the
middle closes both streams early. The right list can start seven
or nine bytes after the left. The active lists share the 24-clock
initialization at line zero and one 8-clock setup per active line.
Each live channel costs eight more clocks, plus eight on a run's
first line. After a request, one bus cycle runs before stopping the
next one. Both the alignment and the width of that halted cycle
matter, including during masked CX4 retries and the empty wait loop.

## Independent checks

The first request is on climb input 967. The first active display
is 968. Its 80 lines and setup cause 81 halts. The other 87 displays
through input 1,055 have 225 requests each. On these 88 displays
the checks cover 19,656 requests and 649,466 stall clocks, including
148,228 before the camera scan. The two CX4 polling loops perform
1,047 page reads and 8,314 command reads on those visits.

From the pending load to the acknowledgement at 5,348,796,574 the
climb now covers 1,047 player visits, eight discarded posts, 7,674
sprite records and 3,816 ordinary DMAs totaling 1,040,256 bytes.
The next dispatch at 5,349,021,900 encounters the message task at
$60. This is an explicit stop with the last good state preserved.
Heart Tank and Neons retain all 481 and 701 visits.

Re-use the three private camera exports. Add one private file using
the same accepted US image, authenticated state and input log.

```sh
python tools/parity/x3_camera_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK" AC --dialogue
```

The added control contains actor CPU bus widths on 307 active
displays. The tests compare its total stalls after the visit and
the earlier producer's stalls before the camera. Neither measured
stall count drives the clock. The return still consumes observed
actor work and scene output. This is a diagnostic test of stationary
camera timing, without a new gameplay dependency or a visual claim.
