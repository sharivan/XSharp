# X2 stage lives use the live player palette

At Neons 492 the first two differences to the right of the shot were
at (255, 0) and (255, 1). The stage life in slot `$1518` had reached
the edge. Its sheet `$11` images each have 194 opaque pixels. Their
shapes and pivots matched the shared atlas, but the atlas combines OBJ
palette indices 1 and 13 into one white. Four of those pixels, at the
sides and chin, use index 1. The artwork also has a different gray
for index 14.

The precache builds indexed versions of both cells and retains the
original holds, boxes and pivots. An X2 placed life renders them with
the player's active palette, including weapon and charge changes.
Other item paths keep using the common sequence. The new layer test
checks both 16 by 16 index planes against their native compositions.

| X2 route | Displays | With player banks before → after | Without player banks before → after |
| --- | ---: | ---: | ---: |
| Neons | 917 | 681 → 770 | 631 → 704 |
| Burner | 797 | 628 → 628 | 509 → 509 |
| Slope | 568 | 58 → 58 | 58 → 58 |

Both passes changed 123 hashes at Neons 492–614 and 72 at Burner 483–554.
No previously exact display was lost. The 8,298 changed pixels in the
banked Burner interval all match the reference now. Other differences
remain on every one of those displays. Slope and the 512-display Gator
control retained every hash. Gator has no reference video in this run.
Sampled playback and camera states remained unchanged on both passes.

The same-display RGB24 checks now cover Neons 483–530 with player banks
and 483–509 without them. The next local differences occur at 531 on
the right and 510 on X respectively. Earlier differences, including
the first walking cell at 316 with banks, remain separate. This measures
the logical stage surface and does not certify a movie or desktop backend.
