# X1 Road Attacker order on the highway

This X1 control for ENG-20261229-07 checks which opaque vehicle parts
cover one another when two cars share the same OBJ priority. It also
checks where each pair appears relative to X.
The existing [slot import](../../XSharp.Tests/RoadAttackerPairImportTests.cs)
restored both owners, the reciprocal links, fractions and pose clocks.
It discarded the ordering bytes.

## Admission

The [wheel controller](native-code/x1/x1-actor-11.md) searches occupied
chassis records at $81:D5F1. No peer selects queue 6. A peer already
on queue 6 selects 2 for the new chassis. A surviving peer on queue 2
leaves queue 6 available again. $81:D6A3 assigns the shell the chassis
selector minus two. Slot reuse can reverse their relative addresses.

At import the two owners already have selectors. Restore each +$12 and
the priority bits of its own +$11 before inserting either sprite. The
[writer](native-code/x1/x1-service-8280b4.md) sees queues 0 and 2 in
front of X and queues 4 and 6 behind. A painter drawing back to front
therefore submits the rear wheels, rear shell, X, front wheels and front
shell. Both shells cover their own wheels.

## Controlled draws

The [renderer tests](../../XSharp.Tests/RoadAttackerOrderTests.cs) use
the translated stopped-pair boundary from the historical USA Rev 1
fixture. The ordering rule and subsequent CPU visits were checked on
USA 1.0. The second car is a controlled placement sixteen pixels to the
right and facing the other way. The test varies the first heading, pair
count, queue assignment and import order.

Before correction the submitted images, bounds and reflections matched
as unordered sets. Ten of forty ordered visits differed, starting at
the simultaneous import when the lower slots held the front pair. The
other thirty visits control the opposite assignment, a split admission
and a single pair. The earlier layer also put the player marker behind
all the vehicles in every setup.

The marker for X stays hidden. The test uses separate blank handles
to identify each pose through the draw calls. It does not establish an
actual occurrence of this forced overlap, a complete rendered highway,
or the timing of OAM publication and display.

After correction, the same 140 wheel and shell calls in 40 visits agreed
in order and geometry. All eight marker positions agreed as well. Two
additional controls remove either chassis and admit a replacement while
its peer survives. All ten automated cases failed on the earlier build
and passed with these changes.
