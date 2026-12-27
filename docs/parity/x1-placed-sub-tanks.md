# X1 permanent sub-tank contact

The strict X1 player with original slots uses this path for permanent stage
placements. Items carried by a retrieval weapon keep their own collection
path. The class fields for the heart tank remain on their original declaring
type because named snapshots use that type as part of the field key.

| X1 USA 1.0 | What the engine consumes |
| --- | --- |
| $81:E4CD, $86:D8BD | The center is the anchor. Both terrain and overlap use half extents 6 and 8, as for the heart at $86:DAA3. Slot $1628 and its 15 siblings retain fractional position. |
| $81:E502 | Before a claim, compare integer origin against the camera plus 64 pixels, inclusive at left/top, exclusive at right/bottom. Leaving retires the actor without marking the placement collected. |
| $81:E51A, E52F, E570, E5D0 | Clear retained rates, start the fall with 55 subpixels per update, integrate once after the floor bit, then recheck support without moving. |
| $81:E5C2, E61A | A live player contact selects phase 6 and advances the submitted pose. No inventory or sound yet. |
| $81:E633 | On the following visit, require effective HP and an available reserve, even if the player has already moved away. The first unowned byte among $1F83..86 becomes $80. GameManager owns the placement identity and reserve order. |
| $81:E67A, E685, E68E | After the claim, count down 80 times, restore dispatch and player state on the next visit, then release the slot. A denied claim retires without a freeze. |

The cloud probe in b0ba76e9 separates actor visits from whole gameplay
frames. The local X1/03 test uses the actual Armadillo map with the camera
approaching the placement. The center settles at (2580, 887 + 8/256).
It records a save between touch and claim, walks the player out of contact
and checks a single credit, hold, release, and removal before and after
restoring. Run via `tools/Test-Regressions.ps1` (x1-placed-sub-tank).
The managed cases in `X1PlacedSubTankTests.cs` also exercise slot pressure,
the left edge, HP loss, a full reserve bank and falling contact.

These checks cover the individual item contract. The shared $1F3B marker
on synthetic camera loss and whole-stage slot order are not certified.
