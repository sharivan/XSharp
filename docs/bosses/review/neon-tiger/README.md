# Neon Tiger in Safari Park

The optional X3 module registers event $56 in stage 08. The packaged encounter uses the existing placement and final boss door. The rematch in stage 12 is still unbound.

- [Selector timing, entry and action markers](Timing.md)
- [Collision and facing](Contact.md)
- [Stage terrain and movement](Terrain.md)
- [Rays and claws](Projectiles.md)
- [Body and child resources](Art.md)

## Packaged regression

Run XSharp.LevelSmoke against X3/08.xlevel at checkpoint 2 with --neon-tiger and the Sandbox content and asset packages. The controller receives terrain probes, a deferred contact callback after motion and a random draw only on selection. The guard checks an active charged buster projectile. Holding a charge alone leaves the attack open.

In the scripted run, room admission occurred at update 296, descent at 298, HP fill at 424 and combat at 490. The first volley appeared at 615. The test also restores 114 updates from a snapshot, exercises a wall dive, a four-leg traversal and a low-health charge, then checks lethal damage and a single defeat notification. These counts are local to the harness, which restores states and chooses seeds for different branches. They do not certify full movie parity. Exact visual and audio comparison against a complete native encounter remains open.
