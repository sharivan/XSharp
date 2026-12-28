# X2 Wheel Gator stage barrier

The installed stage 08 event at index 9 points to type 3, ID `42`
at (512,1696). This ID was absent from the enemy module. The nearby
type 1 tracer and the stage 07 toppling wall have different handlers.
[The controller review](../../../parity/native-code/x2/x2-actor-42.md)
covers `$03:CF68` and the nine foreground edits.

## Intact state

The actor fills a 64-pixel gap between solid foreground strips. The
contact radii are 33 and 32. The control byte starts at `80`, suppressing
optional underside damage. If the player is not standing on the barrier,
a vehicle overlap rolls back the vehicle's integer X only. An unbroken
offscreen exit leaves the placement eligible for another approach.

The receiver starts with 32 HP and shares [weapon row 15](X2-IceBlock.md#contact-weapon-response-and-terrain)
with the ice blocks. Each visit considers a single accepted overlap.
The live Rabbit fist uses column `19` for one point, promoted to `1A`
for two points. Shoryuken `04` deals sixteen. Spin Wheel and the arm
cannon reflect. Numbered weapon slots take precedence over creation order.

## Demolition

Selector zero changes the right foot on the lethal visit. Four columns
then disappear right to left on visits 1, 5, 9 and 13. Each visit makes
four independent explosion requests in descending row order and replaces
the lower and upper caps. The interior of the opening was already air.
The last column sets requested scroll X to 256 through 512 and maximum
scroll Y to 1792 while retaining the previous minimum Y.

The effect origin moves to (288,1568). Two bands use separate clock masks
1 and 3 for exactly 240 more visits. Each band checks its optional command
before drawing the X and Y values. Even a full effect pool consumes the
390 random values for this interval. The release at `$00:DB5C` leaves the
completed event off the re-entry queue.

The graphics transfer `$2A:BBEB` selects key `90`, palette `0148` and
group `85`. Scatter program `$2A:FF93` writes twelve tiles on page `60`
and eight on page `61`. Four unused tile positions must remain between
the two runs for 16-pixel parts to reach the correct lower row. The
build verifies this normalized bank and the tests verify pivot and colors.

The hangar may have a live collision receiver even if the host's optional
X2 package lacks this bank. The enemy module carries the same checked
961-byte bank. Precache first looks in the mounted packages and only then
reads the assembly resource. It never mounts another package, so custom
resources retain precedence.

`WheelGatorBarrierDrawsTheIntactOpeningUntilTheBreakingAttack` exercises
both loading paths. It reads the pitched atlas through the indexed palette,
checks every pixel against group 85 and dispatches the world actor layer
at scroll (496,1568). The 64 by 64 frame starts at (480,1664). Its first
16 columns are offscreen on this approach. The receiver stops drawing
during the column sequence, while the explosions are independent actors.
This is a device-free regression. It does not identify the asset package
version in the reported Windows session.

`X2CrystalAndGatorReceiverTests`, `X2CrystalRoomTests`,
`X2WheelGatorBarrierTests` and `X2WheelGatorPunchTests` exercise admission,
weapon selection, contact, both damage paths, map changes, camera request,
effect capacity and retirement. A full playthrough, live camera easing,
simultaneous mounted attacks and original explosion pixels still need
Windows comparison.
