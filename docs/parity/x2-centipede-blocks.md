# Centipede solid blocks and the vertical passage

The large moving square in B12 is Installer (type 3, $39). The smaller
ceiling block in B13 is Blecker ($37). Both test the player after motion.
Their wall receivers differ even while the blocks appear stationary.

## The opening beside the ceiling block

The stage 05 foreground has a vertical passage from X 1616 through 1663
above the eastern edge of marker 28. Its left wall ends at Y 367. The
Blecker is at (1598,382). Markers 103 and 104 instead occupy a recess
under a solid ceiling at Y 1296..1311. A kick can be accepted there
without providing a way up. The recess controls keep the blocks
suspended deliberately. The earlier [automatic alarm](native-code/x2/x2-actor-blecker-spotlight.md)
at marker 101 can release both during the actual approach.

[$03:A6C6](native-code/x2/x2-actor-blecker.md) resolves the ordinary
16-by-16 half extents before the alarm check. Then $03:A82C substitutes
24-by-16 half extents, tests the **corrected** position, publishes a
wall side and restores the descriptor. The second test runs even on a
miss against the narrow solid. It does not push the player. A neutral
airborne X can kick at horizontal distance 30. At 31 the block is out
of reach. Vertical limits at that distance are -29 and +31 relative
to the block origin. An equal horizontal center selects a wall to the
right. The release latch still produces contact on the alarm visit.
The following launch no longer produces that contact.

Before the change the block provided only its square sprite collision.
The fixture missed four adjacent kick cases in the later recess and the
kick at the actual passage. The shaft now admits the same edge as the
CPU. A neutral visit followed by one fresh Jump and continued hold gives
the following integer coordinates.

| Initial X at Y 390 | Contact | Action after Jump | Visit 7 | Visit 16 |
| ---: | --- | --- | --- | --- |
| 1628 | $C0 | 16, wall kick | 1629,385 | 1638,353 |
| 1629 | $00 | 8, fall | 1629,399 | 1629,428 |

For a full ascent, start at (1628,390), facing left. Count the neutral
visit as zero. Hold Right and Jump from visit 1. Reverse horizontal
input and release Jump for one visit each at 27, 54 and 81. Press it
again after each release. Continue left onto the elevated walkway.
The trigger for the initial kick is the suspended object. Ordinary
terrain supplies all three subsequent kicks.

| Visit | Integer position | Player action |
| ---: | --- | --- |
| 1 | 1628,390 | Kick from the left block |
| 28 | 1654,336 | Kick from the right wall |
| 55 | 1628,283 | Kick from the left wall |
| 82 | 1654,230 | Kick from the right wall |
| 125 | 1600,175 | Walk on the upper platform |

The CPU and engine tests independently hash 126 pairs of integer coordinates
and a second sequence of X, Y, VX, VY and action. Each field is a little-endian
signed 32-bit integer. Coordinates and velocities in the second sequence use
units of 1/256 pixel with positive Y down. Both sequences match. The action
counts are 14 walking ($04), 55 ascending ($06), 5 falling ($08) and 52 wall
jumping ($10). The tests check the kick and landing transitions separately.
The input is synthetic. The comparison uses one relevant block and the real
foreground with a fixed camera. It does not cover the remaining player fields,
other actor slots or a camera-following run.

## What happens when the alarm sounds

The simple swept collision previously left the first update of marker 28
at Y 382.25. The native value is 384.25. At marker 103 the actor was
still falling on the visit when the native script started to open.

$03:A707 moves before $08:CD5E probes the ceiling or floor. A ceiling
correction keeps the upward impulse. The initial acceleration is 64
subpixels per visit. $08:D0DC and $08:D242 alter the integer position
only. With the airborne field clear, all three floor probes reach four
pixels below the box. A single supporting cell under the left edge,
center or right edge produces the same landing. The code retains the
ordinary motion path for other collision materials.

| Marker | Initial Y | First integrated Y | Eighth Y | Landing visit | Landing Y |
| --- | ---: | ---: | ---: | ---: | ---: |
| 10, 13, 19, 23 | 287 | 288.25 | 288 | 41 | 431.25 |
| 27 | 334 | 336.25 | 336 | 41 | 479.25 |
| 28 | 382 | 384.25 | 384 | 33 | 463.25 |
| 103, 104 | 1328 | 1328.25 | 1328 | 41 | 1471.25 |

The CPU controls visit all eight markers. C# covers one member of each
row. Neither the latch nor the launch counts toward the movement visits.
The impact selects opening pose 3 and replaces the hit receiver. After
37 more updates the terminal marker switches to firing pose 11.

## Installer and color math

[$2A:C88C](native-code/x2/x2-actor-installer.md) runs $08:CC7F and
$08:D651 with the same 26-by-26 half extents. Marker 34 is a 48-pixel
square at (1816,424). Its placement clears nine foreground cells.
At the center height both sides admit a kick at distance 32 and miss
at 33. The engine's controller already missed at -33 but the player
then found the same sprite again in the generic one-pixel wall probe.
In the X2 profile those probes now respect the same controller exclusions
as the movement sweep. Other solid sprites and ordinary map probes remain
available. Installed blocks use the restored foreground. The existing
[route tests](../../XSharp.Tests/X2InstallerStageTests.cs) also cover
carriage, replacement and actor-slot pressure.

The existing sprite sheets match every pivot, extent and RGBA pixel
of the independently composed stage graphics. No image replacement is
required. The Installer's bright center disappears on locking poses
4 and 5 and returns on 6 and 7. The upper OBJ palette number determines
whether the existing alarm effect can tint a sprite.

| Sheet | Poses | Stage load record | OBJ color bank |
| --- | ---: | --- | --- |
| $53, Blecker | 18 | $2A:B88A, B8EF | 7 |
| $53, Blecker | 18 | $2A:B922 | 6 |
| $5A, Installer | 11 | $2A:B8E9, B8FC, B91C | 4, or 5 for a breakable route block |

The same $E2 color data serves both Blecker destinations. The event
at X 5952 selects load set 8 on the forward crossing. $03:A65E saves
the attributes at initialization. Later selector changes leave the
existing slot unchanged. Installer uses $FC. $2A:C868 and $2A:C9D6 replace the palette bits when the receiver
is breakable. Previously Installer reported no OBJ palette, so the
upper-bank color pass omitted the visible moving body.

## Verification

```sh
export XSHARP_MUTE_AUDIO=1
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~Blecker|FullyQualifiedName~Installer|FullyQualifiedName~CentipedeBlockPoses|FullyQualifiedName~X2ControllerWall'
python3 -B -m unittest discover -s tools/parity -p 'test_x2_centipede_blocks.py'
```

The Python tests require a local X2 USA image through XSHARP_TEST_ROM_X2.
They read stage placements, the static foreground and the loaded palette
selectors. They do not run a live graphics transfer. Windows still needs
a camera-following approach through all load changes, a simultaneous
spotlight release, the overlay on moving and newly installed squares,
and a comparison of the full player, camera and entity state including
invisible slots. Boss-room behavior is separate from these controls.
