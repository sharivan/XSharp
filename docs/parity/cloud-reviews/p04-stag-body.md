# P04 and B61 · The incoming body on nine Morgun paths

**The revised controller accepts all six recorded lethal shots.**
The [old fixed rectangle](p04-stag-actors.md) at `999a448e` rejected
1329 and 2055. In the [new control](../../../tools/parity/test_x2_stag_body_revision.py)
at [ec8ed7b1](https://github.com/sharivan/XSharp/tree/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7)
the actor moves to the two recorded subpixel positions on its own.
Its selected body accepts both shots. The player corner case in the
[continuous CPU run](p04-stag-climb.md) still needs a separate check
in the full engine.

## Which visits reach the body

All 711 occupied observations in Stag Final Climb include six
suspensions. The [slot receipt](p04-stag-actors.json) identifies the
other 705 calls. Nine initialize. Three change phase on departure
before selection. Six retire after a lethal contact and three retire
after departure. The other 684 reach the weapon check. Of those, 678
publish a tail and six go straight to the defeat path.

| Marker | Slot | First occupied display | Initial X,Y fractions in 1/256 | Body visits |
| ---: | --- | ---: | --- | ---: |
| 87 | $0F58 | 221 | 0, 0 | 111 |
| 86 | $0DD8 | 313 | 0, 247 | 132 |
| 71 | $0E98 | 391 | 0, 0 | 75 |
| 87 | $0DD8 | 681 | 224, 167 | 98 |
| 87 | $0ED8 | 1281 | 0, 0 | 45 |
| 86 | $0ED8 | 1480 | 96, 48 | 61 |
| 70 | $0E98 | 1696 | 240, 136 | 69 |
| 79 | $0E18 | 1863 | 0, 0 | 57 |
| 76 | $0E58 | 2017 | 0, 0 | 36 |

Each path starts with the stage 04 package, the occupied position
including fractions and the placement's facing bit. Use the observed
visit schedule and restore the preceding global RNG state on the
eleven action choices, including two repeat choices. Advance the
ordinary global draw before the actor's own draw. The test supplies
no later actor coordinates, velocities, animation counters, contacts,
terrain responses or body selections. It uses fresh fixtures for the
nine paths. Full scene scheduling, seeding from power-on, slot
allocation and the decision to stop updating are outside that result.

## Two rectangles and one outgoing tail

The [65816 listing](../native-code/x2/x2-actor-morgun.md) covers the
actor entry, mode calls and return. These offsets use the unheadered
X2 USA mapping.

| Bus | File | Operation |
| --- | --- | --- |
| $02:B986 | $013986 | With D at the actor, DB=$06, A and indices 8-bit, JSR $BC62 before the mode step. |
| $02:BC62 | $013C62 | Select the primary descriptor and clear publication +$3B. |
| $06:C7F7 | $0347F7 | Index by the low four bits of incoming +$0F. The packed byte's low nibble selects the body. |
| $06:C805 | $034805 | Add ten bytes per index. The two five-byte records supply separate damage and terrain bounds. |
| $02:B98E | $01398E | Test the player after movement. The script may already show another pose. |
| $02:B992 | $013992 | Test the weapons with the latched body. A negative result selects $02:B9AD. |
| $02:BC85 | $013C85 | Publish the outgoing tail on surviving visits. |

The first two bytes of each half are signed offsets. The next two
are unsigned radii. Mirror the horizontal offset for right facing.
The terrain helper also reads the final byte. Both halves and all
four edges are tested independently. Comparing the outgoing marker
instead would pick a different body on **31** visits.

| Body index | Address | Damage center and radii | Terrain center and radii | Visits |
| ---: | --- | --- | --- | ---: |
| 0 | $06:C805 | −6, 2, 10, 11 | −2, 0, 7, 12 | 137 |
| 1 | $06:C80F | 0, −2, 10, 10 | 0, −2, 13, 10 | 24 |
| 2 | $06:C819 | 0, −1, 8, 10 | 0, −1, 8, 10 | 58 |
| 3 | $06:C823 | −8, 1, 7, 16 | −6, 3, 6, 6 | 120 |
| 4 | $06:C82D | 15, −6, 16, 10 | 15, 0, 11, 13 | 0 |
| 5 | $06:C837 | 0, 1, 16, 10 | 2, 0, 11, 8 | 345 |
| 6 | $06:C841 | 8, 1, 9, 10 | 8, 3, 12, 9 | 0 |

The compiled actor matches all 684 visits on position, direction,
mode, substate, both stored velocities, next action choice, script
address, countdown, flags, frame, body index and both rectangles.
A separate forced-selector test returns to mode zero and sets the
incoming flags. All fourteen selectors, both facings and all four
combinations of bits 6 and 7 agree in 112 checks. Rows 4 and 6
are covered only by the forced cases here.

## Contact and retained fractions

The [recorded shot origins](p04-stag-actors.md#six-lethal-contacts)
include their fractions. The compiled buster runs through preparation
or first flight as appropriate. The resulting box is placed at the
recorded shot origin. All eleven tests agree with the CPU controls.
The last alternative on 2055 correctly misses when the shot stays
in preparation. The table gives the signed vertical gap from the
top of the weapon to the bottom of the body after flooring.

| Display | Shape | Fixed build | Revised build | Recorded hit |
| ---: | --- | ---: | ---: | --- |
| 467 | $B5DA | −10 | −13 | Yes |
| 1329 | $B688 | +3 | −4 | Yes |
| 1542 | $B68C | −30 | −37 | Yes |
| 1766 | $B68C | −42 | −45 | Yes |
| 1921 | $B68C | −13 | −20 | Yes |
| 2055 | $B68C | +5 | −2 | Yes |
| 2055 | $B688 | +14 | +7 | No, control |

Clearing only the admission fractions changes **360** positions.
After flooring, 231 positions still differ, 99 horizontally and
181 vertically, with overlap between the axes. The mode, substate,
stored speeds, facing, action choice, script and selector still
agree. Both vertical gaps at 1766 move by one pixel. None of the
eleven contact decisions changes. Check retained fractions separately
from bounds if the first mismatching observation is positional.

Set `XSHARP_TEST_SCENE_DIR` to the private scene root and
`XSHARP_TEST_ROM_X2` to the approved X2 USA revision. Supply
`XSHARP_TEST_DEC29_BUILD` for the compiled `ec8ed7b1` path,
`XSHARP_TEST_ACTOR_BUILD` for the earlier control and
`XSHARP_TEST_FIELD_SOURCE=1` for both Git source checks. From
`tools/parity` run `python -m unittest test_x2_stag_body_revision test_x2_stag_weapons`.
The private projection of the later tests included a namespace alias
for `PrecacheAction`, addressed upstream in `ca446c28`. No render
output, live gas reaction, player damage callback or final level
parity is asserted by the isolated paths.
