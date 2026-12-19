# X1 Compressor contact and activation

The supplied X1 image matches the SHA-1 in [the source review](../compressor-source.json).
The body and player contact spans also match its SHA-256 receipts.

* At `$83:E2A4` the carry after subtracting the two world X coordinates
  selects the magnitude. A player at 65535 is outside the 32-pixel gate of
  a compressor at 0. The old sign-bit check treated this as one pixel.
* The two passes at `$83:E3E1` call `$82:D7D0` for the column and plate.
  The overlap helper at `$84:9C0E` counts the coincident edge pixel.
  Seven pixels of geometric penetration therefore select the horizontal
  branch at a reported depth of eight. The old check selected it one pixel late.
* On entry through `$83:E2F9`, a shallow underside contact with the plate
  has its bounded downward displacement subtracted before the crush check.
  Mode 4 still uses the ordinary pass on the update that sets mode 6.
  The prior implementation retained the displacement in both cases.

`X1CompressorReviewTests.cs` covers the unsigned coordinate boundary,
pressure override, column push limit, last tremor and first descent contact,
including the change of axis. These are model and host-engine regressions.
Exact native player descriptors, carry and crush flags, object 2A support,
screen shake, exceptional weapons and stage playback remain unverified.
