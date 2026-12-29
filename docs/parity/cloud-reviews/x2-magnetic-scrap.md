# X2 Morph Moth magnetic scrap and player contact

B162 concerns loose scrap during a magnetic cycle. The small green
piece can also appear as part of the larger pile. The [three original
images](../x23-movies/README.md) share graphics $3A, palette $9A and
group $3B. All three independently decoded poses match the hashes in
[StageEffectArtTests](../../../XSharp.Tests/StageEffectArtTests.cs).

| Pose | Original handler | OAM parts | Image extent | Selector |
| --- | --- | ---: | --- | ---: |
| 0 | $02:D92B, projectile $0A | 1 | 16 × 16 | 2 |
| 1 | $04:D859, small slot $1A | 7 | 30 × 28 | 4 |
| 2 | $04:D859, small slot $1A | 1 | 8 × 8 | 4 |

Four copies of the isolated 16 × 16 piece in pose 1 use the first
four graphic tiles. Object flags flip the left and upper copies.
The slot names describe allocation. The largest picture uses a small
slot. The [field](../../levels/native-level-animation.md#moth-magnetic-field)
chooses between them at $29:D0CE and $29:D173. The approved capsule
and burner recordings distinguish the slots and poses. They do not
identify a particular update in the reported screenshot.

## What changes X's health

$02:D951 selects the $06:DED4 rectangle. The three fields +$26, +$27
and +$28 are 1, 1 and 3. The last is a weapon response row. On a
movement visit $02:D989 reverses the target when applicable,
accelerates, moves and checks vertical bounds. $02:D99B then calls
$08:D79A, scanning X's weapon slots $10D8 through $1317. A hit can
retire the scrap. The smaller effects return from $04:D8B0 directly
to submission or retirement. Neither branch calls $08:D752, the player
scan. XSharp previously issued a three-point hurt request from the
projectile image's rectangle after movement.

The arena projectile $06 is a separate attack. $04:CD9D calls the
player scan before checking weapons. Its +$28 is also 3. Its contact
continues to use +$26 = 2.

## Controls and limits

* [Original CPU controls](../../../tools/parity/test_x2_magnetic_scrap.py)
  run the two directions across area 2 from $06:E9EB, including both
  endpoints and the first exit. X stands in the path with and without
  body armor. A forced player scan on a copy establishes that the
  positions overlap. A separate buster probe checks the actual weapon
  branch, with clear neighbors on both sides.
* [Managed controls](../../../XSharp.Tests/X2MagneticScrapTests.cs)
  move all three pieces through X's column and its neighbors with
  ordinary and limited slots, checking health through retirement.
  Channels use a silent stand-in from construction.

This check concerns damage to X. It does not certify weapon removal
of magnetic scrap in XSharp, complete room playback, background
coverage, or a particular camera position in the user's picture.
