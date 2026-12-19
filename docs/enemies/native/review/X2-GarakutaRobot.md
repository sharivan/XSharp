# Garakuta Robot weapon responses

The supplied X2 USA image matches the SHA-1 in
[`garakuta-robot-source.json`](../garakuta-robot-source.json). In the initialization
path from `$07:A3E0`, `$00:DA22` selects weapon class 3. The layer break at
`$07:A5DC` changes the hitbox pointer, health, wait and animation. It leaves
class 3 selected even for the smaller body. At `$07:A511` the second successful
piece allocation switches to class 0. Marking both returning pieces for removal
still leaves that class active. The rebuild at `$07:A54C` restores class 3.

The weapon dispatcher at `$08:DA9B` indexes `$06:F3A4` by class, then by weapon.
All 38 responses for class 3 match `$06:F4C8`. Spin Wheel deals 25 or 50 damage,
and Crystal Hunter reflects. Class 0 at `$06:F456` reflects all 38 columns.
The former controller inherited the attacker's fallback damage and treated a
protected hit as an ordinary invincible contact. It now uses the existing
hidden flag to select the response. No extra save-state field is required.

`X2GarakutaRobotReviewTests.cs` checks the row against the same class retained
in Cannon Driver's metadata, plus zero damage, an unknown column, custom and
other-game attacks, and both Spin Wheel forms. The contact checks use simulated
allocation and arrival outcomes with a weapon probe across both layer repairs.
They isolate receiver behavior. Native contact order, each weapon's reaction to
reflection, terrain, item drops, and full-stage replay remain unverified.
