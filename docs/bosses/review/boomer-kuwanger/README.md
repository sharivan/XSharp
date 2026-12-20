# Boomer Kuwanger in the X1 Sandbox

The optional X1 module handles event 05 with variant zero in both exported levels. The named level alias and native placement reach the same factory. The Penguin demo stays independent of the module. The [controller](../X1-BoomerKuwanger.md) consumes integer map coordinates, random draws and collision results, with no game host or ROM needed.

## Room ownership

The tower door starts the stage 07 encounter on closing. The camera column places the stage 09 rematch before its door finishes closing so the clear gate cannot mistake the room for an empty one. Admission waits for the camera at (4096,256), restored controls and the end of traversal. The temporary occupant saves the reference to the dormant final boss. On defeat the engine restores Bosspider, releases X and allows the clear gate to extend the camera limit to 5376. Save states preserve the suspended reference.

## Evidence

- [Room and event analysis](../../encounters/X1-BoomerKuwanger.md) identifies both door paths and the gate.
- [Timing and audio](Timing.md) separates native counters from test frame indices.
- [Art](Art.md) includes the regeneration command, atlas and animation checks.
- [Contact](Contact.md) records weapon columns, immunity and collision descriptors.
- [Capture](Capture.md) documents pinning, interruption and ceiling probes.
- [Children](Children.md) covers projectile and effect slots, aiming, return and trail timing.

The HunterBaseStudio profile exposes 238 addresses from mmx1-boomer-kuwanger.json for the reviewed US v1.0 revision. The Python mirror test checks every span against the supplied image when XSHARP_TEST_ROM_X1 is set.

## Regression scope

Run XSharp.LevelSmoke with --kuwanger on 07 checkpoint 2 or 09 checkpoint 3 using the Sandbox content packages. The tower test walks from the checkpoint. The fortress test stages X and the camera before the real door because checkpoint 3 is earlier in the level. Both use the real door, map, camera, actor, projectile and defeat updates. The test takes separate branches from the combat snapshot for a close capture and a seeded warp. A replay of 40 ticks from a second snapshot checks state continuation during the horn flight. An injected attack tests damage, immunity and a lethal exception. This does not test obtaining or firing the specific weapons.

Still open are uninterrupted fortress traversal through the later Bosspider encounter, mixed audio, original hardware sprite overlap, the exact captive pose and a complete frame-by-frame comparison of both fights. These scenarios do not qualify as verified movies.
