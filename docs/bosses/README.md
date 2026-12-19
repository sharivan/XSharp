# Boss implementation status

The [X1](X1.md), [X2](X2.md) and [X3](X3.md) inventories record the starting
point at `8421a792`. Each entry identifies the available encounter evidence,
the code or resources found in the checkout and the remaining work. Counts
refer to the scopes in each inventory. A variant, a separate form and a
miniboss may be listed separately. The [X1 Intro](../parity/x1-intro/handoff.md)
remains paused. See the [ordinary enemy review](../enemies/native/review/index.md)
for the preceding controller work.

## Host integration

The LevelSandbox and its level smoke tests now share
[`SandboxContent.CreateModules`](../../XSharp.LevelSandbox/SandboxContent.cs).
It includes all three optional boss modules. The standalone Penguin demo
keeps its X1 content list. `SandboxContentTests` exercises both values of
the native player animation option and checks the module IDs and existing
Aclanda setting.

A module can be loaded while its registry is empty. X2 and X3 still need
per-actor event factories. A body controller can be tested in isolation
before a fight is playable. Activation also requires the level and door
handoff, presentation, collisions, child entities, audio, and defeat or
cleanup path. Check save and restore during the encounter. Register a
movie as verified only when the [regression requirements](../development/regression-testing.md)
hold for the whole scene.
