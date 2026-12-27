# Ostrich wall and ramp

[Type 3 actor $52](../parity/native-code/x2/x2-actor-52.md) has six
placements in stage 07. Their parameters separate a starting wall, two
other walls and three supports that are already diagonal. The first
visit subtracts 16 from the integer X and chooses the initial state.
The camera and foreground recipes use that adjusted origin.

| Package event | Parameter | Starts as | Changes on conversion |
| --- | --- | --- | --- |
| 1 | $00 | Wall | Recipe $07 at $04:E518 |
| 65, 71, 76 | $80 | Ramp | No writes |
| 81, 85 | $01, $02 | Wall | Recipe $0A at $04:E573 |

The 15 at $29:980E is health. The [initialization](../parity/native-code/x2/x2-service-00da22.md)
at $29:9800 has already selected response **class three** for +$28.
The ordinary buster removes three HP at $06:F4C8. After the fifth
contact the actor selects image 1, requests cue $22 and still corrects
the player's position as a vertical wall. The next four visits decrement
the wait. The fifth writes ten foreground cells, retains the conversion
for later camera re-entry and selects image 2. The slope starts applying
on the following update.

For a horizontal distance `dx` of 1 to 56 pixels, the rider target is
`wallY - 24 - floor(dx / 2)`. A player 1 to 64 pixels below that height
snaps to the integer target even while rising. The correction preserves
subpixels and velocity. The queue test temporarily moves 32 pixels to
the right but the stored address draws from the restored position.

`X2OstrichRampTests` checks all six package records, three verified
group $76 poses, the three ten-cell edits, conversion delay, contact
edges and camera re-entry before and after the map change. The same
loadsets use resource $77 in different VRAM regions and palette $0128
in OBJ bank four. The build only writes the checked transfer into the
intermediate folder. No source artwork changes.

The shipped records have distinct nonnegative subtype indices. Their
placement owners retain the conversion during the current level.
The [Ride Chaser](x2-ride-chaser.md) also receives the side flags from
an intact wall. The inclusive edge test uses the vehicle descriptor.
Persistence across stage reloads, exact VRAM transfer order and live
input movies still require separate checks.
