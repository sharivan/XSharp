# X2 · Which pieces of Garakuta can hurt X

The temporary actors released when Garakuta loses a layer differ from
the last four pieces of debris. At the ordinary stage 01 placement 112,
type $04 uses a moving receiver and can take one point from X on a
home step. The final $2B effects have no contact scan. This distinction
does not identify the loose green pieces in the field report as
Garakuta. Keep the magnetic scrap and S-38 shots as separate cases.

## Position at contact

The descriptors below give a left-facing local center and radii. At
$08:D752 the X2 USA routine tests the inclusive edges of the translated
boxes. Turn the sign of the horizontal center once for right. The
previous implementation adjusted it in the actor and then mirrored
that result in the sprite. In particular, at the X = 3980 anchor the
left edge of the $DE26 piece moved from 3974 to 3978. Its center
is two pixels to the right of the anchor.

| Bank 06 | Receiver | Center X, Y | Radii X, Y |
|---|---|---|---|
| $C491 | High body | 3, −12 | 11, 22 |
| $C487 | Low body | 1, −5 | 12, 14 |
| $DE26 | First pair | 2, −33 | 4, 4 |
| $DE30 | First pair | 8, −14 | 6, 7 |
| $DE3A | Second pair | 2, −29 | 6, 6 |
| $DE44 | Second pair | 5, −13 | 6, 6 |

The receiver belongs to the returning shot. Run it **after movement**
and **before requesting the next drawing**. The distance test at
$07:E5AD affects the width of the status check. An X gap of at least
two leaves a word read, so a nonzero animation flag in the high byte
can admit the first step. An aligned piece uses the low byte and needs
the preceding submission. Neither condition turns a late effect into
an enemy. After a successful debit, the player's normal protection
suppresses another one.

## Reproduction

With the locally authorized X2 USA image, run
`python tools/parity/test_x2_garakuta_contact.py -v`. The six receivers,
two facings, four edges and three adjacent offsets give 144 HP checks
against the original CPU routine. These checks supply the actor records
directly. The separate [stage 01 controls](https://github.com/sharivan/XSharp/blob/4ff9b195/docs/parity/cloud-reviews/b162-moth-scraps.md)
cover allocation, return, reassembly, protection and the four effects.

The engine tests in `X2GarakutaBodyTests.cs` and
`X2GarakutaContactTests.cs` cover the layer switch, both facings, the
standing and dash boxes, the first visible request and the following
visit, with and without original slot limits. A real player facing a
returning piece loses one HP with or without body armor. These are
contact checks. The complete room, simultaneous interception by a
weapon, the Windows image and the user's exact approach remain separate.
