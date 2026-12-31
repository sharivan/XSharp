# B413 and B414 · Rangda Bangda

## Evidence and limits

In `42079e206`, the added [packaged-stage test](../../../XSharp.Tests/X1RangdaOrderTests.cs)
failed with both slot settings. The closed eye had no queue selector instead of
6. All 26 other Rangda tests passed, including the six retirement orders and
the live return with original slots.

The [X1 USA CPU test](../../../tools/parity/test_x1_rangda_priority.py)
runs the room and projectile sweeps and cross-checks the resulting OAM.
X's fixed slot receives a controlled pose on a display copy. This isolates the
drawing order from player input. Visit numbers start at the room fixture,
independent of any movie clock.

* With seed `$1210`, both eyes and the nose start on list 6. The left
  eye moves to 4, stays there for the last closing visit (265) and
  returns to 6 on 266. The live nose follows the same rule at 709–710.
* In front-to-back order, X precedes list 4, which precedes list 6.
  The closed sockets use right eye, left eye, nose order. The east and
  west walls stay on list 4. Their map priorities rise separately to 3
  on 284–285 and drop separately to 2 on 761–762.
* With seed `$1239`, the shot uses list 0, ahead of X. The volley on
  291 and the reused projectile slots on 378 follow ascending addresses.

## Engine checks

After assigning the queues, two tie cases still failed. Without native slots,
the nose covered the left socket during closing. With native slots, reinserting
the east wall placed it behind the west wall. The room now retains admission
order without slot limits. With original slots, the walls, sockets and shots
register their addresses for the shared sorter. A controlled CPU run also
checks that wall admission preserves the previous occupant's subpixels.

The packaged X1 stage 10, checkpoint 3, drives its own room commands.
The test sets the RNG before each eye request, moves an invulnerable X
to check occlusion and inspects the sprite calls. Shared textures are
disambiguated using each actor's fade controller. The test checks the changing
wall planes and same-plane drawing, including overlapping sockets, both wall
directions and projectile slot order. Cross-plane checks cover the queue and
map priority metadata. They do not compare final pixels or certify an entire
movie.

The [retirement test](../../../XSharp.Tests/X1RangdaRetirementTests.cs)
applies lethal damage to exposed targets in RLN, LRN, LNR, RNL, NLR
and NRL order with and without original slots. The 88 shutter cells
stay closed after the nose dies through the victory sequence. A live
return restores both sides when the eyes survive. The underlying
B414 fix in `d57d8a315` remains in place. See also the
[original CPU measurements](b343-rangda-orders.md).

## Reproduction

Set `XSHARP_TEST_ROM_X1` to the approved USA image and provide the usual
packaged stage fixtures. Keep the image and generated assets outside Git.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~Rangda'
(cd tools/parity && python -B -m unittest test_x1_rangda_priority test_x1_rangda_orders test_x1_rangda_gate test_x1_rangda_window test_x1_oam_order test_x1_fortress_victory)
```

Release passed all 35 Rangda cases and 62 neighboring checks covering
object order, map plane changes, projectile slots and release. The Python
selection passed 55 checks. Four historical window comparisons
require the matching `ce0f310a` build and were skipped. The current packaged
tests run against the local Release build.
