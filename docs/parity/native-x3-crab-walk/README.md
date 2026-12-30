# P04 • Crablaster patrol direction in Catfish

In the Frost Shield recording, Crablaster at $0D58 turns a two-pixel
animation shift into a move from X 2128 to 2126 at 1120. Its attribute
at +$11 is $6D. The display direction remains unchanged. The XSharp
control from `999a448e` keeps the same direction but moves to 2130.
Both preserve X fraction 206/256. This difference is separate from the
[earlier spark Y difference](../native-x3-frost-arc-return/README.md).

## Sign, latch and terrain

The [ROM test](../../../tools/parity/test_x3_crablaster_stride.py)
enters the [Crablaster routines](../native-code/x3/x3-actor-crablaster.md)
directly, with D at $0D58, DB $06 and eight-bit A and index registers.

- $07:B8C4 checks the latch +$35. When zero, the low nibble of
  animation flags +$0F supplies the magnitude. Zero returns immediately.
- $07:B8D3 tests bit 6 of +$11. REP at $07:B8D5 widens A while
  preserving Z. When the bit is clear, $07:B8E3 zero-extends X. A set
  bit selects a negative displacement at $07:B8DA. CLC before the
  16-bit addition ignores the incoming carry. The word store at
  $07:B8EA leaves the fraction at +$04 untouched.
- A latched step does not repeat. $07:B8EE clears +$35 only when
  remaining duration +$13 equals one. A nonzero shift on a one-tick
  entry applies and rearms in that visit. The test also covers zero
  duration, zero shift and 16-bit wrap in both directions.
- $07:B8F6 and $07:B913 call $04:BE4F using the same sign for the
  horizontal offset +$29. Bit 6 clear means +24 and set means −24.
  Bit 7 controls the sign of the 9 and 17 pixel vertical offsets.
  A completed seventh stride turns before either map call. The turn
  copies the reflected attribute to +$10, preserves the mount bit,
  resets +$39 and selects +$02 = 04 or 06 according to the shell.

`Crablaster.ThinkOriginalControl` uses `Direction.GetHorizontalSignal()`
for the walk displacement and the forward terrain offset. The first
Frost shift requires the opposite sign at both sites. Changing the
display direction itself would also change checks outside the walk.
The ROM test covers the two directions and both mounts. It supplies
no evidence about spark launch orientation or the effect of modifying
the production player or enemy code.

With `XSHARP_TEST_ROM_X3` pointing to the pinned X3 USA image, run
`python3 -B -m unittest test_x3_crablaster_stride` in `tools/parity`.
