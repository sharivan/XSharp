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
factory. Exact native collision-edge behavior, slot ordering and the
special-event spawn under bit 5 remain unverified or unimplemented.
