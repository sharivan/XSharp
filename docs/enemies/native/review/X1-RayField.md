# X1 Ray Field

The supplied X1 USA source for object 43 initializes eight growth updates and
a 50-count lifetime at $87:B936..B981. Growth at $87:BA02..BA16 does not
probe the player. At $87:B982..BA01 the lifetime decrements first, leaving
49 contact probes. Expiration therefore wins over an overlap on update 58.
Testing contact inside the controller also catches a player entering a strip
on a single active update. The previous ongoing-contact callback could miss
that entry or fire before the expiration check.

The pointer setup at $87:B948..B969 and branch at $87:B988..B98D use
$86:D20F for the vertical strip and $86:D214 for the horizontal strip.
Only kind 2 probes both. Kind 3 retains the vertical strip despite having
a second pointer. Its former square sensor included off-axis positions.

The parent jumps to returns at $87:B89C and $87:B8CE. The tests retain the
existing delayed charge and cooldown, verify growth and contact geometry,
and distinguish a trip on the final probe from expiration via the parent's
one-shot extended charge. They use the engine player hitbox and entity
factory.

## Sensor display and contact

The packaged X1 Tower, Sigma I and Sigma III levels retain thirteen
placements of ID `$42` and eleven of `$44`. Both the `original_object`
loader and the legacy names reach the X1 module when registered.
The native placements use parameters `$01`, `$08`, `$11` and `$12`.
Bit 5, cross patterns and kind 3 are exercised separately in tests.

The source of the gray strips was the placement of the second tile row.
The resource directory at `$86:F1B7` transfers six tiles of graphic
`$67` to slots 0–5 and the next six to 16–21. Flattening the source
before applying those transfers put opaque padding beneath the beam and
replaced both horizontal emitters. Nine of the twelve assembly frames
differed. Both upper emitters already survived in images 6 and 7. Their
clockwise rotations equal the original horizontal emitter tiles. The
beam cells survive in the first row of the other pieces.

`RayFieldPresentation` reassembles those cells in memory at precache.
The beam occupies a single row or column of 79 colored pixels. The
sensor retains its own wider collision strips. The 19 frames of Ray
Trap use a contiguous transfer from resource `$68` and already matched.
Both assemblies use palette `$013A` in the surveyed stage load sets.
The runtime uses the packaged images and metadata.

At `$84:9C0E`, equality of the integer separation and sum of radii keeps
carry set. The field now includes either touching edge on each axis.
The extended charge is requested once. A regular trip broadcasts to
live traps. Bit 5 instead requests one ID `$01` (Hoganmer) at the beam
center plus (48, −64), unless one is active or spawning. The parent
advances its cooldown and alternation even if all fifteen enemy
records are occupied. Slot reuse supplies the child's fractional bytes.

`X1RaySensorTests` checks both packaged atlases against reference hashes
of palette indices composed from the X1 US object lists, the palette
mapping, both original-object routes, edge contact, slot pressure and
the two responses. Remaining live checks include exact player descriptors,
enemy dispatch order, parent-slot recycling, per-piece hardware limits
and frame-by-frame comparisons in all three stages.
