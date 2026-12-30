# X2 active camera event slot words

The [type 2 handler](../native-code/x2/x2-event-00.md) replaces the
marker's coordinates in an ID 0 slot. After initialization, +4 holds
the rectangle pointer, +6 the far limit and +8 the near limit. The
horizontal test writes the two limits first. A horizontal retirement
keeps these values until release. Otherwise the vertical test replaces
both with camera Y plus 320 and camera Y minus 64, even if it retires
the actor. The arithmetic wraps at 16 bits.

The live marker view reads bytes +5 and +6 as one word and +8 and +9
as another. Its first word therefore combines the pointer's high byte
with the far limit's low byte. These words are working storage. The
membership test still uses the rectangle selected by the stage and
parameter. The palette and object splitters retain their coordinates
and update their side byte.

## Checks

* Removing the ID 0 exclusion in the continuous Gap Jumps stage test
  exposed 22257 expected against 22769 retained. The clock now checks
  both reused words alongside the ID, side, link, routine and slot.
* The independent per-visit Gap Jumps test checks all three words of
  every retained camera lock. Across the run it visits 10,098 locks
  and 4,587 splitters, with four graphics requests, six palette requests
  and two measured CPU intervals.
* The synthetic bank checks admission, the vertical rewrite, negative
  near-limit wrap, horizontal and vertical retirement, and a splitter
  using both nibbles. It rejects a second visit after retirement.
* In the separate CF-0 control, the first disagreement was on the
  second falling visit of both entries. The retained scratch view was
  16367,703 when the original read 16623,704. The camera itself already
  agreed. No clock or camera movement correction follows from this
  observation.

The controls cover a logical slot. They make no whole-movie or
framebuffer claim.
