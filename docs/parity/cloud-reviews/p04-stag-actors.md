# P04, B57 and B61 · Enemy slots on Stag Final Climb

The last Morgun dies on **2055** even though the charged shot stays at
(2628, 331). The weapon pass changes its contact descriptor from
$B688 to $B68C. Returning the low byte to $88 for that comparison
alone leaves the enemy alive. This distinction matters to the striped
pipe because the hit prevents publication of a live tail.

## Coverage

[The receipt](p04-stag-actors.json) joins the [pipe study](p04-stag-vents.md).
Every one of the 19,334 occupied enemy records across the 3,488 saved
samples is accounted for. Count a slot at the start of a transition.
The last sample still contains one Beetron.

| ID | Marker or role | Sampled slots | Held | Independent calls |
| --- | --- | ---: | ---: | ---: |
| $02 | 39 and 81 | 3,265 | 9 | 3,256 |
| $1F | Morgun | 711 | 6 | 705 |
| $22 | Beetron | 3,488 | 9 | 3,478 |
| $30 | Gas Pipe | 11,870 | 54 | 11,816 |
| Total | | 19,334 | 78 | 19,255 |

The [actor checks](../../../tools/parity/native_x2_stag_actors.py)
start at $00:D211 with D set to the occupied slot, DBR 6, both widths
eight, a private stack and the preceding sample's low memory.
The stage 04 foreground and event directory come from the USA image.
The recording's checked initial state supplies the lookup words.
Every held 64-byte slot stays unchanged. The first three rows take
7,439 dispatches and 612,140 instructions within those calls.
The controls use separate visits, including a short weapon pass and
a camera pass for the duplicate placements. Each call compares all
64 destination bytes, after camera allocation in the duplicate cases.
This is a local replay with other slots at their sampled positions.
A complete scheduler replay is a separate check of the ordering.

## Six lethal contacts

These are the post-move body and weapon origins in whole pixels.
$02:B992 still uses the incoming body. At $08:DAD4 all six winners
are in $10D8. The first reads $06:F4CE and the others read $06:F4CB.

| Display | Marker | D | Body | Morgun | Weapon | Shot | Damage |
| ---: | ---: | --- | --- | --- | --- | --- | ---: |
| 467 | 71 | $0E98 | $C805 | (2774, 782) | $B5DA | (2768, 786) | 5 |
| 1329 | 87 | $0ED8 | $C823 | (2632, 1119) | $B688 | (2630, 1141) | 8 |
| 1542 | 86 | $0ED8 | $C823 | (2616, 955) | $B68C | (2624, 953) | 8 |
| 1766 | 70 | $0E98 | $C805 | (2742, 663) | $B68C | (2723, 649) | 8 |
| 1921 | 79 | $0E18 | $C823 | (2632, 454) | $B68C | (2644, 469) | 8 |
| 2055 | 76 | $0E58 | $C823 | (2648, 298) | $B68C | (2628, 331) | 8 |

All 705 calls reproduce the 64-byte slots after a single $08:CB42
update and the ordinary $00:CEAB to $00:CEBD weapon pass. The
weapon and actor gates are zero throughout. No later player or
weapon state is supplied. Repeating each lethal call without that
pass preserves the measured body and position, leaves one HP and
publishes a tail instead. The hit path reaches $02:B9AD, leaves
the HP byte at $80, suppresses $02:BC85 and enters lifetime 4.
The following ordinary call frees the slot.

The [earlier contact controls](../native-morgun/contacts.md)
explain how $C805 and $C823 differ. Of eleven action choices
at $02:BC0F, omitting the preceding random update changes only
+$36 at 223, 393, 683, 1283, 1698 and 1865. The other five produce
the same choice. These eleven decisions include two repeats after
the actors at markers 87 and 86 first choose a path. Nine
lifetimes include six holds. An elapsed display count alone cannot
identify the action visit.

## Two contacts missed by the fixed body

The [compiled control](../../../tools/parity/test_x2_stag_weapons.py)
uses the XSharp 999a448e X2BusterControl with each observed facing and
both origins, including their fractions. It compares the same shot
against the selected native body and Morgun.Data.Hitbox. In this build
ContentEnemy returns the latter for both ordinary bounds. Its local
edges are (-16, -28, 20, 10) for the default left facing. The $C823
body has center (-8, 1) and radii (7, 16), ending seven pixels lower.
Both right-facing bodies are mirrored.

For ID 03 the control steps the weapon five times for its final
preparation shape (26 by 18) and six for first flight (48 by 36).
It places the resulting local box at the shot origin. The CPU
control also tests both by changing only $10F8 after weapon motion.
The compiled intersection with the selected native body agrees on
all eleven tests, including the ID 06 dash shot. With the fixed
body four of the six recorded lethal contacts are accepted.

The numbers below are the weapon top minus the actor bottom after
integer rounding. Positive values give the separating vertical gap.
Both actors face left and horizontal overlap holds for both shots.

| Display | Shape | Native gap | Fixed gap | Native contact | Fixed contact |
| ---: | --- | ---: | ---: | --- | --- |
| 1329 | $B688 measured | -4 | 3 | Yes | No |
| 1329 | $B68C control | -13 | -6 | Yes | Yes |
| 2055 | $B688 control | 7 | 14 | No | No |
| 2055 | $B68C measured | -2 | 5 | Yes | No |

At 2055 the preparation control preserves $C85F, +$3B equal
to one and lifetime 2. The measured hit instead leaves $C823,
+$3B zero and lifetime 4. This explains the state entering
[the 2056 pipe comparison](p04-stag-vents.md#a-fifth-comparison-on-2056).
The experiment holds positions fixed. It does not establish that
the autonomous engine reaches either pair of origins.

## Rejected duplicates and the active controller

Marker 39 occupies $0D18 at the start. It advances 3,231 times
and reaches $08:C9DF on 404 visits between 7 and 3240. On 3240
the camera enters at X 2684 and exits at 2688. $01:AD17 still
admits the call and the countdown becomes eight. On 3241 X 2688
is outside the [half-open interval](../native-code/x2/x2-actor-02.md).
Mode 4 keeps the count at eight. The next visit releases the slot.

Marker 81 has the same $0402 key. $01:ACDE rejects it immediately
on 23 calls. Checking occupied slots alone can conceal the release.
The separate $00:DC50 control uses the preceding camera position
and the measured new camera endpoint. It rebuilds the linked
occupation flags after the duplicate rejection. Across 27 relevant
transitions the duplicate first appears four times, returns to
the same slot 18 times, changes slots once and disappears four times.
At 2993 the camera moves from Y 456 to 452. Marker 80 takes the
vacated $0DD8 and marker 81 is admitted at $0E98. This reuse
explains why the apparent continuous runs are multiple allocations.

## Limits for B57, B59 and B60

Marker 45 at $0D58 remains at (1688, 1536) with the two $10
links at $1A18 and $1A38. $07:D170 runs on all 3,478 admitted
calls and the material comparison at $07:D177 runs 413 times in
the preceding-sample control. None of the admitted samples has
material $33. All controls return through $07:D17E. This recording
cannot exercise the later charge, horn, break or destruction cases.

From `tools/parity`, run
`python -m unittest test_x2_stag_actors test_x2_stag_weapons`.
Set `XSHARP_TEST_SCENE_DIR` for the private samples and also
`XSHARP_TEST_ROM_X2` for CPU dispatches. The optional
`XSHARP_TEST_ACTOR_BUILD` points to the .NET 9 test output of
999a448e with embedded enemy geometry, test dependencies and
portable symbols. The report contains no transfer contents.
