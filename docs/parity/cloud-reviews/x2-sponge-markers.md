# B90 · Wire Sponge controller placement

The Sponge level contains the [three events](x2-weather-column.md)
for the third pedestal in two different forms. The type 1 observer
exists only in the native event table. The orb and lightning also
have exported objects. A native stage 02 package now places the
observer from its own event and binds the lightning actor when its
exported object matches the native coordinates and subtype. The orb
keeps its export order and its existing factory.

The [Rightod controller notes](../native-code/x2/x2-actor-rightod.md)
separate the two hidden actors from the hatched type 3 $27 enemy.
The type 1 $21 observer uses a short slot. The type 3 $2B lightning
actor takes a full enemy slot. Neither borrows space from the other
pool. A host without slot limits still runs both controllers without
reserving records.

At $02:C866 the position test precedes the primary dispatch.
Unsigned X at or above $1500 suspends lightning, including its initial
setup. At $1780 both controllers retire. $02:C87F selects the
ordinary handler on one visit. $02:C8BA starts the 120-count wait
on the next eligible visit. A saved, initialized wait retains its
actual count when the package already provided the matching marker.
A legacy import with no marker still uses the standalone importer.

`X2SpongePlacementTests` checks synthetic package coordinates, stage
and subtype controls, the native-controller switch, pool pressure,
camera admission, delayed setup, culling and re-import. The engine
tests use a different pedestal location from the original CPU control.
They do not certify attachment gravity, the visible strike or scene
parity.
