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
dive. The managed trial covers the carried poses. It does not establish
pixel parity for the whole level or after every possible drop.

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
This origin test makes no claim about that closing pose.
