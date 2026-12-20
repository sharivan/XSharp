# Magna Centipede in stage 05

The optional X2 module registers the body from event $34 in the extracted
stage. The package already contains both doors and the placement. Re-export
uses the same record and requires no handwritten changes to the level.
The second door starts one boss after the camera has stopped. Merely
scanning the camera column cannot start the fight.

## Native evidence

- [Timing and dispatch](Timing.md) and [body states](../X2-MagnaCentipede.md)
  cover the entrance, gauge, animation markers and per-update order.
- [Body collision and shots](Contact.md) separates the terrain bounds from
  the damage box. The room adapter commits corrected 16.8 coordinates before
  testing player weapons. A lethal hit suppresses body contact. The hurt row
  still admits two native attacks and reflects another.
- [Linked tail](Tail.md) covers the return mask, attacks and detached debris.
  The body cannot wait for projectile slots that were never allocated.
- [Capture](Capture.md) documents the pull, grip, escape, throw and cumulative
  restrictions. The player reads the active encounter's drain state. No armor
  selection or persistent profile changes are required.
- [Presentation](Art.md) describes the supplied sheet and animation scripts.
  The arrival and teleport sample the two scale words independently. XSharp
  uses inverse scaling around the sprite origin for those transforms.
- [Studio catalog](../../../../MegaEDXCore/Research/mmx2-magna-centipede.json)
  contains 244 named ROM regions. The sync tool copies this catalog and the
  notes into HunterBaseStudio independently of the rendering and audio hosts.

## Regression boundary

The muted `XSharp.LevelSmoke` case `X2/05 3 magna-centipede` uses the packaged
checkpoint and simulated right input through the second door. It checks
admission, the arrival transform, tail creation, the introduction pose,
gauge cadence, music and release of the player. It selects the tail attack
by setting the RNG seed before the decision, takes a snapshot with four active pieces,
and compares the restored run with the original engine run. A native attack
probe then checks the tail weakness, the following volley, damage on the hurt
row, impact cues and one defeat notification.

From checkpoint landing, the first validated run admitted the body at update
295, changed assembly at 326, began gauge fill at 435 and enabled combat at
501. A separate branch of that decision selects the magnet. It captures X
on update 660, keeping physical input available. Letting the grip expire
drains one ability and throws X. Restoring the grip and activating GodMode
releases X without applying the drain.

On the tail branch the volley was active at 623, rejoined by 1015 and broke at 1136.
The room cleared at 1849. The snapshot comparison covers 100 updates and
checks each active part's position, velocity and frame, plus boss, camera,
player and RNG observations.

These are scenario regressions. The controller tests additionally exercise
rematch routing in isolation. The stage 12 pad and return transport are still
pending. End-to-end controller-only replay, exact Cx4 output, spatial audio
and full-scene parity against the original remain unverified.
