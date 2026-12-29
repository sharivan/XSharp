# Roaming Serges

The [room selector](x2-hunter-selection.md) delegates the first Serges
encounter to type three $56. Its platform and shield occupy two more
actor slots. The first landing checks the bottom of the body directly.
On later sweeps $29:9BF4 omits the override at $29:9B62 and the feet
reach four pixels beyond the box. The spin therefore detects the floor
one visit before it changes the attack. Using the arrival rule throughout
the encounter left Serges spinning on that transition.

The platform tests its previous position before copying the body X.
Its Y tracks the body only during the locked phases. A fire edge rearms
the shield even on the previous timer's last visit. Contact is independent
of the odd-visit draw. The projectile dispatcher runs before these three
actors and before any of their new shots. A released slot retains both
coordinate fractions. This matters when the first aimed shot reuses the
opening projectile's address.

The spin processes three slices per angle. The shot test sees the updated
slice, the old cooldown and the current vertical distance from the top
of the camera. The output exposes the projection request separately from
the ordinary animation cursor. Group $97 needs its own drawing path.

## Coverage

`test_x2_serges_roaming.py` visits the live bank in four controlled runs.
One continues through another choice and the start of a third spin.
A second changes the starting clock. The other two exercise an unseen
meeting and the fire edges. `X2SergesRoamingTests.cs` compares the body,
platform, shield and eight projectile records after each of the 1,295
updates. The selected fields include speeds, fractional coordinates,
substates, timers, health, the ordinary animation, rotation angle and
slice. During projection the test omits the ordinary body cursor. For a
fresh shot it compares the position and selector before movement starts.
It ignores expired slots' stale bytes and preserves their fractions for
the next allocation.

The tests use a fixed player and no reader delay. Separate controls
exercise full and unbounded queues, mirrored shots, shield rearming and
the five mine anchors. The spin pixels, damage, retirement and live
room integration require their own checks.
