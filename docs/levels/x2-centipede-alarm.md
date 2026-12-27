# Magna Centipede alarm corridor

See [X2 foreground priority](x2-sky-and-foreground.md) for the player and
the `$0F` hiding material. Three different type 3 records share the
alarm in this area.

| ID | Routine | Responsibility |
| --- | --- | --- |
| `$55` | [`$29:9975`](../parity/native-code/x2/x2-actor-blecker-spotlight.md) | Sweep, detection, alarm and color |
| `$37` | [`$03:A64B`](../parity/native-code/x2/x2-actor-blecker.md) | Suspended enemy |
| `$54` | [`$05:9485`](../parity/native-code/x2/x2-actor-54.md) | Floor sections and player support |

## Presentation

Detection already moved the spotlight and released the suspended enemy.
The former presentation path kept the light hidden. At `$29:9A45` and
`$29:9AAB`, a moving source submits its image if the sum of the route and
`$09CC` is odd. The same test applies during stationary recovery. The
`$80` automatic alarm never submits an image. The `$00:D859` window
extends from −32 through 287 horizontally and −16 through 239 vertically.
The wider lifetime check only runs on a sweep.

The [object program](../parity/native-object-programs/x2.json) at
`$2A:B884` loads resource `$8B`, assembly `$80` and palette 6. Its
48 by 48 image has the pivot (24, 24). The floor section at `$2A:B87E`
uses the first 192 transferred bytes of the 1,216-byte resource `$6F`,
assembly `$5C` and palette 5. It has three 16 by 16 images centered at
(8, 8). The build verifies both payload hashes using the existing local
input in the intermediate output directory. No images are generated
in the asset tree.

At detection the fixed color starts at zero. On the next 128 recovery
visits, `$29:9A96` sends timer minus sixteen to `$CB`. The writes to
`$2132` at `$08:8118..812A` use the low five bits for red and overwrite
green and blue with zero. The result is four ramps from 0 through 31.
The first completion clears the alarm. A later source can still write
the fixed color. `$2131 = $13` adds the fixed color to BG1, BG2 and
OBJ palettes 4 through 7. X and the backdrop keep their ordinary colors.
The existing Giga Crush window takes precedence.

## Floor

The first corridor contains stage records 15 through 18. Their subtype
order is 1, 0, 3, 2. Each has its own enemy slot when limits are enabled.
Initialization, alarm latch and countdown setup are separate visits.
After the 30th decrement, the native absolute patch at `$2A:A800`
replaces exactly one solid cell per section. The four selectors 3
through 6 write map IDs 100, 37, 37 and 106. Both neighboring cells
remain intact. The first falling visit adds a quarter pixel to the
four-pixel speed before applying it. Contact is resolved before motion.
A passenger receives the whole-pixel difference while retaining both
fractions. An integer Y above 528 schedules removal on the next visit.

## Validation

Run the `X2AlarmRoom` and `Blecker` filters with `XSHARP_MUTE_AUDIO=1`.
The initial six new cases failed against the invisible light, absent
graphics and missing floor factory. Separate regressions exposed missing
enemy-slot ownership and palette assignment. The controls cover all
ten routes, automatic detection, hiding material, recovery and sound
requests without audio playback. The new tests compare four independent
pixel hashes, both parity phases, the narrow window, map changes in the
shipped level, neighboring solids, rider displacement, release and the
128 color values across five layer categories.

Later type 1 `$3C` constructors that produce signed `$54` children are
outside this first-corridor test. The exact presentation order when
the hardware object queue fills, live register timing at camera changes
and imported mid-alarm state still need an independent Windows replay.
