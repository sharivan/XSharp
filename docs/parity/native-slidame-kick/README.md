# X2 Slidame and the next wall jump

The player starts falling at Y=551 on the inward side of an active middle field. Jump is pressed
one logic update later. Admission differs in 8 of 24 cases. The paired entries give
CPU / managed. Distance is from the moving field center in whole pixels before correction.
The [individual observations](comparison.json) include positions before and after each field scan.

| Contact visit | Field | Center X | Solid mask | 12 pixels | 17 pixels | 18 pixels |
|---:|---|---:|---|---|---|---|
| 181 | left | 6456 | 601 / 601 | yes / yes | yes / yes | yes / yes |
| 181 | right | 6599 | 601 / 601 | yes / yes | yes / yes | yes / yes |
| 196 | left | 6464 | 601 / 601 | yes / no | yes / no | no / no |
| 196 | right | 6592 | 601 / 601 | yes / no | yes / no | no / no |
| 213 | left | 6472 | 703 / 703 | yes / yes | yes / yes | yes / yes |
| 213 | right | 6583 | 703 / 703 | yes / yes | yes / yes | yes / yes |
| 232 | left | 6482 | 703 / 703 | yes / no | yes / no | no / no |
| 232 | right | 6574 | 703 / 703 | yes / no | yes / no | no / no |

## Why the spacing matters

At 12 pixels the [field](../native-code/x2/x2-pool-f59a-03.md) moves the player four pixels.
At 17 pixels the inclusive overlap has depth one and no displacement is necessary. Both positions
still overlap on the second pass, [the contact publisher](../native-code/x2/x2-service-08d651.md).
The left field gives $0A04=$C2 and the right gives $81. At 18 pixels there is no contact.

The next player update merges the byte into +$5E and reads +$2C on fresh Jump in the falling action.
$08:98F9 reaches $08:BA47 directly and requests action $10. The clear at $08:9493 follows that decision.
$00:CEA8 clears the byte again before the field scan can renew it. Holding Jump without a new edge
does not enter this path.

Removing just the two high bits at the update boundary lets the CPU use the regular terrain test.
This control still jumps after visits 181 and 213. After 196 and 232 it stays in action $08.
In those latter cases the fields have advanced beyond the last column of solid cells. At distance
17 the only difference needed to distinguish the routes is the published contact, even when
the player does not move on impact.

## Managed control and limits

The fixture runs the Slidame controller, the real field resolver, Player.RefreshSolidContacts
and LadderGapPhysicsTests.Probe.Tick with the X2 physics profile and both world and sprite collisions
enabled. SlidameField.Step applies the displacement and accumulates directions for the crush check.
The field has no IPlayerSolidContactSource implementation to supply a wall for the next jump.
Player.GetWallJumpDir can still find solid tiles at the shorter spacings. A useful regression is to
preserve field contacts through the next player update, probe both sides and check that an 18-pixel
separation still requires the normal terrain route.

The Intro placement is (6528,688), with camera (6400,560) and initial player marker (6455,688).
Visit zero is admission with clock low byte 51. Both sides follow the encounter through placement
of the moving fields. Each case then places an airborne player with zero speed, runs a neutral
update with the fields and requests Jump on the next one. The CPU runs $00:CE73 twice. The managed
fixture supplies an imported-package identifier, terrain stops, a fixed outside column and the
field maps with material $3B. Three rows at Y=528,544,560 have equal collision masks. Bit zero
represents X=6448 and bit ten X=6608. The tests compare these masks after terrain replacement.

The managed player already differs by one vertical pixel before the field update in 4 cases.
These have 12-pixel starts near a solid column. The raw comparison retains this positional difference
separately from the jump decision. The setup tests controlled entry and immediate jump admission,
leaving natural approach, subsequent jump motion and visual timing open.

Use `python -B tools/parity/native_slidame_kick.py` with the pinned X2 USA image. Add
`--compare-managed` to run the temporary assembly. The fresh, held and cleared-contact controls
are in `tools/parity/test_x2_slidame_kick.py`.
