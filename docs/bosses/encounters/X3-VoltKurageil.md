# Volt Kurageil in Doppler II

In F8 choose Doppler II with Vile destroyed, checkpoint 2. Walk right through
the first boss door. Both choices read X3/11.xlevel. The loader selects the
event stream before spawning any actors. Stream 11 starts the fight at the
door at (4344, 359). Stream 14 makes it an ordinary door and places
[Vile Mk-II](X3-VileMkII.md) farther east. See [runtime stage assembly](../../levels/native-stage-variants.md).

## Room and control (X3 USA)

* Event $4A at (4384, 384) dispatches to $3C:B5FD. The chamber starts at
  (4352, 256). The door hands movement to the scripted walk. $3C:B708 waits
  for X to cross $11F8, then X stops at 4600. The meter fills by one every
  two updates with sound $15.
* $3C:B792 and $3C:B932 request a minimum camera Y of 456 at $1E78.
  Keep the other door limits, including maximum Y 512. The effective
  minimum follows the viewport as X rises. Water remains at 512 per
  $02:DF16. The foreground surface uses $0E with $0D below it.
* $3C:BDEF tracks horizontally between world X 4512 and 4720 at Y 536.
  $3C:BC31 and $06:C95E attach five ports. $3C:BC91 picks the upper
  pair above the core. At or below it, horizontal distance under 64
  selects the bottom port and the other positions select the lower pair.
* Projectile $1A dispatches at $08:CC01. The bottom launches six missiles,
  an upper port launches three spiraling shots and a lower port waits
  for its returning projectile. The latter also releases the controller
  when destroyed. The boss owns contact and weapon reception.

## Original presentation

$3C:B6AC loads BG2 program $D8. The table at $06:F3C3 leads to resource
$C1 at $29:C76A. The body uses 150 tiles ($1AD through $242) from the
stage bank and palette row 7 at the second checkpoint. The OBJ parts use
assemblies $A0 through $A2. The build retains the original tile bytes,
page and transfers. At precache the renderer decodes the idle page and
five open states. $3C:BE48 applies the runs from $06:C984 to VRAM $5800.
Every closing transfer must restore the entire idle page. The anchor
(128, 107) from $3C:BDC6 becomes (64, 43) inside the 128 by 144 crop.

## Regression scope

[Managed tests](../../../XSharp.Tests/VoltKurageilTests.cs) check the decoded
pixels against independent ROM hashes, all five transfer pairs, tracking,
animation and projectile transitions. [LevelSmoke](../../../tests/XSharp.LevelSmoke/VoltKurageilSmoke.cs)
runs with and without original object slots. It enters on foot, observes
the meter, bounds and water, then uses invulnerability and free positioning
to force three different attacks. A controlled lethal hit checks explosion
completion and removal of dependent entities.

This verifies the encounter path. Full combat from recorded inputs, final
layer ordering, damage flashing, audio timing and lag still need a
frame-by-frame comparison with the original.
