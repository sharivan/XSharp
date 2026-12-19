# X1 Lift Cannon child coordinates

The [retained X1 USA packet](../lift-cannon-controller-source.json) records the
regular58 and 5A spawn writes at 87:EA41 and 87:EA70. They copy the integer
position words and offset Y by -14 and +83 respectively. The gun at 87:E5C5
and shaft at 87:EB8A add the difference between the platform's current and
previous integer Y. Hostile and smoke spawns at 87:E6E2 and 87:E7BA likewise
use the gun's integer coordinates. The decorative segment at 87:EBC6 starts
64 pixels below the primary shaft.

The adapter used to propagate the platform's full fixed-point origin into all
these positions. For example, from Y 500 the first upward step reaches 498.5,
so the gun and shaft should be at 484 and 581. They previously reached 484.5
and 581.5. The controller now retains the platform fraction and supplies
integer child origins to both the host and the emission callbacks.

`X1LiftCannonReviewTests` checks two adjacent steps in both directions and
both projectile and smoke pairs from a fractional placement. These checks
address coordinate transfer only. Original hostile-slot fraction restoration
remains separate. Retained regular-slot fractions, task ordering, player
pushout and complete live playback remain unverified.
