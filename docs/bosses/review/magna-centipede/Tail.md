# Magna Centipede tail and returning volley

X2 USA (SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`). Addresses below are hexadecimal.
The automated source check in `X2MagnaCentipedeTailTests` uses `XSHARP_TEST_ROM_X2`.

* $04:B2F2 allocates the tail from $0D18. $04:B352 writes the body selector
  with the high bit set. $04:B364 consumes it once, adds $1C and otherwise
  advances independently. $04:B379 copies the body position and orientation.
  $04:B42C and $04:B43F toggle visibility during the volley.
* $04:B452 allocates $16 in descending roles 3 through 0 from $1318.
  $06:E082 contains the 2×2 half extents. The signed offsets at $06:E086 are
  (2,-16), (7,-18), (11,-24), (13,-30), mirrored on both axes.
  $06:E08E selects scripts $18/$19 in group $3F. $06:E092 assigns angles
  in quarter turns regardless of facing.
* $04:D018 initializes HP 6. $04:D0B2 disables hits during departure.
  $00:D859 supplies the previous update's visibility in the half-open rectangle
  [-32,288) × [-16,240) relative to the camera. Crossing it enables HP 1.
  The weapon scan precedes contact damage 3. Row $00 at $06:F456 reflects
  all 38 columns.
* $04:D103 sets the four departure bits. Roles 0 and 1 loop back from the
  sides, joined by 2 from above below 16 boss HP. The compare at $04:D121
  leaves carry set for the horizontal offset addition. Each active part
  compensates for player movement while turning and closing to within
  12 pixels of its orbit position. $04:D1E9 waits for mask 3 or 7, then
  shares a delay of 60 plus the low six bits of the frame counter.
* $04:D21D plays $52 on positive multiples of 16. $04:D40C accelerates the
  orbit every fourth update. $04:D245 snapshots the player, waits 30 ticks,
  then takes seven steps toward that snapshot, requesting $53 on the last.
  After 30 more ticks $04:D286 writes $FF. Standby roles also return.
  $04:D2A1 tests **after** moving, snaps to the corresponding tail joint and
  requests $53. $04:D4A6 clears one bit. Only $F0 releases the body.
* On allocation failure XSharp treats missing roles as departed and excludes
  them from both remaining masks. This prevents a permanent lock. The ROM's
  fixed-mask wait does not include this recovery path.
* $04:B4B1 uses $06:CED2 for effects $2B/E8,E7,E7,E7. $01:F068 masks the
  high bit before indexing $06:ECD4 for scripts $19/$18. The two independent
  draws use $06:EE38/$06:EE48. Gravity is $30 and alternating slots flicker
  on opposite updates. Detached projectiles instead use the $04:D301 random
  horizontal kick and $40 gravity.

The controller tests cover source ranges, both HP regimes, missing parts,
visibility, mirrored launch and the break path. Full fight timing, exact Cx4
rounding during normalized pursuit, slot reuse and rendered alignment still
require live comparison. These tests do not certify movie parity.
