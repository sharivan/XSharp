# X3 payloads and launch points, 29 December

## Ganseki Carrier, R31

The original draws a support on the far side of the cargo. On the two
rock poses tested by the [original-game review](https://github.com/sharivan/XSharp/blob/460f12fe/docs/parity/cloud-reviews/b179-carrier-order.md),
the rock covers 324 shared points and the body covers the other 24.
Moving the rear support to the cargo queue changes the winner at those
324 points. Changing only the priority against the background does not.

| Part | Queue | OBJ priority | Engine order, back first |
| --- | ---: | ---: | ---: |
| Rear support | 8 | 2 | 1 |
| Exhaust | 6 | 2 | 2 |
| Rock or mine | 6 | 2 | 3 |
| Body | 4 | 2 | 4 |

All eight [queue checks](../../../XSharp.Tests/X3CarrierOrderTests.cs)
failed on the unmodified assembly. Each now advances the actors, reads the
engine draw list and checks the plane and order for three consecutive
visits. Both facings, both payloads and both allocation modes are covered.
The native controls use the rock in stage 7 and a mine on the introductory
dive.

The [packaged stage test](../../../XSharp.Tests/X3GansekiCarrierLayerTests.cs)
also runs the two carriers with a fixed target on each side. It collects
the real actor submissions when all four parts first appear and at
R−1, R, R+1, R+6 and R+12. Here R is the release visit. The last five
poses match the [twenty original overlaps](b179-carrier-order.md)
for both cargo types. Each opaque support and payload intersection
shows the payload unless the body covers it. The four points sampled
at R−1 also match the two distinct palette entries.

In the rightward dive the default enemy spawn turned the mine towards
X while it was still held. That gave 223 exposed payload pixels one
visit early and changed the ink at (101,100). The held pose now stays
unflipped. The rightward release at `$07:CA3A` changes it from 221 to
223 pixels while the body keeps the other 88 covered. The separate
throw and drop deployments retain their own initialization. This
comparison excludes unrelated sprites, background priority and
terrain after the sampled release.

## Volt Kurageil upper ports, R39

At `$3C:BD19` and `$3C:BD2F` the facing bit selects the same half of
the offset table and the angle table. The right port points inward and
has negative horizontal offsets. Its third muzzle is one pixel lower.
The old controller read the opposite set of coordinates while the sector
numbers already matched.

| Port relative to core | Shot offsets relative to port | Sectors |
| --- | --- | --- |
| Left (−37,−19) | (+12,−15), (+20,−15), (+16,−8) | 3, 14, 24 |
| Right (+37,−19) | (−12,−15), (−20,−15), (−16,−7) | 14, 3, 24 |

[The CPU test](../../../tools/parity/test_x3_kurageil_ports.py) steps
each selected port through launch. [The managed checks](../../../XSharp.Tests/VoltKurageilTests.cs)
compare all six origins through the 48 stationary updates and retain the
steering and missile controls. Seven previously failing assertions now
pass within a 24-case suite. The [independent review](https://github.com/sharivan/XSharp/blob/2e80c0b5/docs/parity/cloud-reviews/b187-volt-upper.md)
also distinguishes a submitted pose on closing from a post-update frame.
The two closing checks failed independently. On update 331 the
controller had selected frame 10 while the screen still showed 11.
Each port now exposes the last position and frame it actually
submitted. Its logic may already be on the next image. The closing
view through 392 and the omission at 393 are covered alongside both
launch directions. All 30 port and attack checks passed.

## Volt Kurageil entrance, R38

The [original trace](https://github.com/sharivan/XSharp/blob/2e80c0b5/docs/parity/cloud-reviews/b186-volt-entry.md)
separates the door, two transitions and two track requests. The
door delegates its introduction to this boss. That delegation used to
leave the stage track active. On admission the boss now requests
$27. After the first transition it starts the scripted walk.

The player consumes the last terrain result on the following update.
The first unsupported call holds the walking image and X position.
The next one selects the falling pose before applying any velocity.
Horizontal motion stays stopped until the first step after support
and the walking pose have both returned. The
[gap controls](../../../XSharp.Tests/VoltKurageilEntryTests.cs)
check the pose changes, facing and motion on both sides of the gap.

After the crossing the five attachments appear. A second 32-visit
transition completes before the gauge becomes active. With a starting
timer of two the 32 increments happen on alternating calls. The
following expiry requests $1A and releases player control. The
[checkpoint 2 test](../../../XSharp.Tests/VoltKurageilStageTests.cs)
walks through the second door with both allocation modes. It checks
one opening and one closing, both track commands in order, stationary
X while falling, the resumed walk, the complete meter and the transition
to combat. Both variants failed before the change and passed after it.

This checks the commands emitted by the muted host. The measured waits
for the original audio device are separate from the game update timers.
The sandbox does not insert artificial waits for that device.
