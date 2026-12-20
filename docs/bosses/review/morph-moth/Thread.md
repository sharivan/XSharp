# Morph Moth cocoon suspension and ceiling thread

The reviewed X2 image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Addresses below are SNES CPU addresses. A tick is one eligible actor dispatch.

## Swing and release

* During the 96-tick descent, the body calls `$03:B330` every eighth tick after
  moving. The twelve small actors have ID `$2D` and subtype `2 * index`.
  The pointer table starts at `$7F:BE00`. The clear loop at `$03:B463` starts
  at offset `$3A`, covering thirty words.
* `$03:B497` searches the first twelve words backwards. `$03:B309` reads the
  selected link's old position, including both fractional bytes. The body
  computes the next step before the small actors update. Integrating the
  entire chain before sampling the body would advance its motion one tick.
* `$03:B3FF` and `$03:B432` pass the high byte of `$1F53` to CX4 command
  `$13` in a 512-unit turn. Length `$0800` gives the Q8 link displacement
  stored at `$1F57/$1F59`. Length `$0400` gives the release velocity.
  At angle `$8000` these produce 2047 subpixels down per link and 1023
  subpixels up on release. Rounding them to 8 and 4 pixels loses precision.
* `$03:E83C/E8BA` leaves the first link fixed and projects subsequent links
  from their predecessor. The high nibble of `$1F54` selects one of sixteen
  entries at `$06:E6CE`. Group `$4F` uses scripts 8 through 1, then mirrored
  scripts 1 through 8.

## Catch, pull and transformation

* `$03:AE33` and `$03:B0DF` request actor `$13` from the 16-slot pool at
  `$1518` (stride 48). Its dispatch at `$03:E768` initializes script 0,
  upward speed `$0400` and the five-pixel half extents at `$06:E6C4`.
  The initial dispatch has no movement. `$03:E7BD` then moves vertically
  and probes the ceiling before adding a strand.
* On alternate unobstructed updates, starting four pixels above launch,
  the head adds one `$2E` strand and increments `$1F56`. `$03:E86F`
  uses script 9 and changes the mirror bit with frame bit 1. At contact,
  `$03:E7CD` sets `$1F55` to `$FF`, switching strands to script 10.
  The head remains for ten more updates and retires at `$03:E82F`.
  The body can still read the latched length.
* `$03:AE94` removes one strand every eight updates until twelve remain.
  `$03:AECA` rebuilds the swing from 88 pixels above the body. During
  transformation, `$03:B125` removes one every four updates until the byte
  count wraps. `$03:ABEE` clears links and cancels the head on interruption.

## Runtime and evidence limits

`MorphMothThread` owns the serializable Q8 coordinates, link types and clocks.
`MorphMothLink` uses an entity reference and part index to rediscover pending
and live sprites after restoration. Each visible chain member shares the
40-slot `$1818` pool with other X2 effects. The head has a separate reservation
even during its invisible initialization. Death releases each reservation.

`X2MorphMothThreadTests` covers the two velocity scales, link ordering,
release, a synthetic ceiling, save restoration during extension and a missing
ceiling. With `XSHARP_TEST_ROM_X2` it checks hashes of the dispatch, table
and motion ranges. A missing ceiling stops extension at thirty slots without
signalling contact. The renderer retries unavailable slots independently
of the geometry. Exhausted native pools and frame-by-frame rendered parity
still require comparison in the original encounter.
