# Original event facing and orientation

The ROM loader and the level-package importer pass the complete subtype byte
to the actor factory. The receiving actor interprets it. A horizontal sprite
flip, its logical facing, and its first movement direction may have separate
origins.

| Actor | USA ROM control | Spawn behavior |
| --- | --- | --- |
| X1 Hover Platform, event 16 | `$87:97C6..97DB` | Bit 7 selects horizontal speed `FE80` (left). When it is clear the speed is `0180` (right). Stage 07 contains both `01` and `81`. |
| X1 Snow Shooter, event 53 | `$87:DF09` calls `$87:9ED4` | Compares the integer X coordinates and sets or clears the horizontal flip from the result. The reviewed controller faces X on initialization, follows integer X while its retry counter exceeds20, and locks facing/aim during the remaining countdown and windup. See native/snow-shooter-controller.md. |
| X2 Sea Canthller, event 29 | `$07:D776` sets the fixed horizontal flip. The captured type 2A parts start with bit 6 set. | All eight frames mirror around their shared body pivot. The native collision offsets and projectile origins are already right-facing. |
| X2 Aclanda, event 5B | `$29:AE97..AE9E` copies high subtype bits, and `$29:AEDF..AEE3` copies the flags to the head. | Bit 6 sets the body facing. The newly allocated head inherits it during initialization. |
| X3 Trapper, event 3D | `$05:BDE1..BDE8` copies subtype bit 7 to the vertical flip. | The scanner keeps its horizontal orientation when X changes sides. Bit 7 turns the body and its detection sector upward. |

The Sea Canthller orientation is visible in the original movie at frame 431.
The stage 03 Direct3D 9 viewport check uses checkpoint 1 and 420 host updates.
The head appears at the right of the assembled sprite. A headless regression
checks the mirrored draw boxes of all eight pieces around their shared pivot
and the unmodified forward collision offset.

The placement tests cover both raw Hover Platform variants, an extra bit-3
control, the body/head handoff with X on the opposite side, and both Trapper
vertical orientations with X on either side. Other actors can be audited by
checking the initialization routine reached by their original event and then
checking how their existing asset defines its pivot and neutral direction.
