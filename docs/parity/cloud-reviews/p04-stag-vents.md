# P04 and B61 • X2 Stag, four ignitions during the final climb

**The nearest pipe at the historical health difference is
still emitting gas.** On 499 the player's HP stays at 18.
In a controlled call, arming just that pipe before entry
first causes damage at the same position. The recording
shows four actual ignitions elsewhere in the climb.

## Which states the probe checks

[Stag Final Climb](../stag-final-climb-source.json) has
3,488 samples. The fifteen enemy slots contain **11,870
occupied Gas Pipe records** and 711 occupied Morgun records.
All sixteen pipe markers appear. Their 57 admissions each
lead to setup and eventual release.

The [isolated CPU test](../../../tools/parity/native_x2_stag_vents.py)
takes each previously occupied pipe, advances the shared
$09CC counter and calls $00:D211 at its original D address.
The other actors remain at the preceding sample. Two initial
table bytes from the verified save supply the reads at
$00:DA38 and $00:DA3E. Every other RAM read comes from the
previous 8 KiB or writes within that call. The probe refuses
any other read of high WRAM.

All **11,816 dispatches** reproduce the next 64 bytes of
their slot, including the 57 releases. The nine repeated
logic counts account for 54 further unchanged slots.
Together these checks cover 759,680 bytes. This compares
individual actor outcomes with measured inputs. It does
not predict the initial placement from the camera or
verify every intermediate comparison in a full actor pass.

The [receipt](p04-stag-vents.json) counts 5,624,294 CPU
instructions, 8,610 entries into $08:D7D5, 7,144 visits
past the caller gate and 38,819 rectangle comparisons.
The last count includes player checks. Five searches
select a Morgun. Four queue ignition.

## Separate prior presentation from the tail position

The [pipe](../native-code/x2/x2-actor-gas-pipe.md) checks
its previous presentation state at $08:D7E3. Geometry then
selects the first overlapping actor. For a Morgun, offset
$3B must be nonzero for $02:CBA3 to queue ignition. On the
queueing visit the pipe keeps the gas descriptor $CDD8.
The next visit installs $CDDD, sets a timer of 90 and calls
the player contact routine.

The table gives marker index and physical slot. The
one-byte changes are **separate controls** applied to
the preceding visit. Each makes that earlier call queue
ignition. With the original state restored, clearing
only the winning actor's $3B on the actual visit preserves
the geometric match and prevents ignition.

| Queued | Pipe | Morgun | Tail | Earlier call | Contact interval (calls) |
|---:|---|---|---|---|---|
| 261 | 75 · $0E98 | 87 · $0F58 | $C850 | $0F78 from $82 to $50 | 262–341 (80) |
| 421 | 72 · $0E58 | 71 · $0E98 | $C87D | $0E66 from $00 to $01 | 422–526 (105) |
| 721 | 74 · $0E58 | 87 · $0DD8 | $C85F | $0E66 from $00 to $01 | 722–778 (55) |
| 1310 | 74 · $0E58 | 87 · $0ED8 | $C887 | $0EF8 from $7D to $87 | 1311–1417 (105) |

* At 260 and 1309 changing just the low byte of the later
  slot's tail pointer suffices. The pointer in the table
  becomes available by the end of that display.
* At 420 and 720 the existing tail already overlaps.
  Setting the pipe's prior gate at $0E66 to 1 admits the
  comparison one visit early. Normally that visit sets
  the field to $81 for the next call.
* Two burns leave the camera interval before closing. On
  342 and 779 they select release with 11 and 36 ticks left.
  The other two finish with 105 player checks each. They
  return to the 120-visit wait on 527 and 1418. The entire
  route accounts for 345 calls at $02:CBFA.

## Why dispatch order matters at 421

The [published tail](../native-code/x2/x2-shared-02cb81.md)
is $C87D. The pipe at $0E58 precedes its source at $0E98.
With the coordinates from 420, vertical center separation
is 20 + 48/256 pixels. The sum of the vertical half-extents
is 21. Both the CPU and XSharp's fixed-point box test
accept this pair.

In a control, give the same pipe call the Morgun's final
coordinates from 421. The CPU compares integer positions
inclusively. The [compiled control](../../../tools/parity/test_x2_stag_vent_control.py)
uses the same centers and sizes in `Box.IsOverlaping` at
XSharp `999a448e`. It checks twelve geometry samples across
the four ignitions, with and without the fractional bytes.

| Position source | Vertical distance | CPU | Box |
|---|---:|---|---|
| Before dispatch | 20 + 48/256 | Hit | Hit |
| Later position | 21 + 80/256 | Hit | Miss |

The CPU also accepts the later position one pixel higher
and rejects it one pixel lower. Even removing the fraction
at exactly 21 leaves the default box comparison disjoint.
This alternate ordering is a boundary test. The four
observed winning pairs all pass both comparisons.

## Inspect the historical first health difference

The December 27 movie metrics at `999a448e` first differ
on health at 499. Image and image timer first become
unavailable there. Native samples 498, 499 and 500 keep
action $08/$02 with image timers 2, 1 and 4. X stays at
2737 while Y advances through 876, 882 and 888.

At 499 the two nearby pipes are at (2730, 903) and
(2746, 839), with gas timers 82 and 113. The burning pipe
at (2646, 743) still has 13 ticks. Only that distant pipe
calls player contact. For a separate test, take each
previous sample and supply the measured player coordinates
at the next contact. In one nearby slot set offsets $33
and $02 to 2 and 0, selecting pending ignition.

| Input | Player Y | Observed HP | Arm $0D98 | Arm $0E18 |
|---:|---:|---:|---:|---:|
| 498 | 876 | 18 | 18 | 18 |
| 499 | 882 | 18 | 16 | 18 |
| 500 | 888 | 18 | 16 | 18 |

Each call starts independently. The raw damage result
$90 marks a hit with 16 HP left. The experiment locates
a possible contact boundary. The historical metrics do
not identify the damaging object in XSharp.

## A fifth comparison on 2056

The earlier synthetic test at marker 76 ignites two pipes.
In this recording the Morgun at $0E58 ends 2055 with
HP byte $80, lifetime 4 and publication zero. Its slot is
free at the end of 2056. Freezing the preceding sample for
the pipe at $0ED8 still lets the scanner choose $0E58
with descriptor $C823. The publication test rejects it.
Setting only $3B to one admits ignition. Clearing the
earlier slot's occupancy removes that winner in both cases.

This fifth match belongs to the isolated control. The
recorded outcome is no ignition. Matching the final bytes
of the pipe alone cannot establish which candidates were
present when its own scan began.

Run `python -m unittest test_x2_stag_vents test_x2_stag_vent_control`
from `tools/parity`. Set `XSHARP_TEST_SCENE_DIR` for the
recorded slots and add `XSHARP_TEST_ROM_X2` for all isolated
dispatches. Set `XSHARP_TEST_CLOCK_BUILD` for the compiled
comparison. The checks do not require rendered output.
