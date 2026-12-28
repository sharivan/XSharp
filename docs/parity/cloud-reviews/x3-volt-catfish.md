# Volt Catfish stage checks

X3 USA. These checks cover specific interactions in the supplied level.

## Ceiling sensor

[Trapper](../native-code/x3/x3-actor-trapper.md) spawns the light at
$05:BE3E. $01:FB67 dispatches the three small-slot roles. In the normal
attack the terminal image has dark pixels over a 31 by 16 area. Drawing
that image above the terrain looks like a hole. No terrain replacement
is requested by the attack.

The beam uses +$11 = $2F (OBJ 2). $01:FBF4 clears the two priority
bits for role 4, leaving $0F (OBJ 0). The engine applies this to the
flash throughout its lifetime, including both mirrored orientations.
A muted BSNES Mercury 094 accuracy capture near (608,2648) found role
4 at (568,2744) with +$11 = $0F in slot $1878. Only the actor record
and OAM were used for this check.

`test_x3_trapper_layers.py` runs the original initialization with the
same placement and checks the roles, offsets, images and flags.
`X3TrapperReviewTests` verifies the runtime priorities together with
the existing beam timing and contact checks.
