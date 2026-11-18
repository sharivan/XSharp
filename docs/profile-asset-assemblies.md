# Asset assemblies for player profiles

`XSharp.Assets.Common` contains the shared player projection, buster and effect
sheets, plus the default profile descriptors. The core loads its resources
during precache. `XSharp.Assets.X1`, `XSharp.Assets.X2` and `XSharp.Assets.X3`
are optional data assemblies. Each has profile descriptors and can embed the
corresponding audio collection already present under
`XSharp/Assets/Sounds/Native`. The projects define no gameplay types and
reference no engine or backend. Build the desired projects individually.

Mount the assemblies in the host configuration callback before selecting a
profile. This example assumes the host already references the X2 asset project.

```csharp
Action<BaseEngine> configure = engine =>
{
    engine.RegisterAssetAssembly(System.Reflection.Assembly.Load("XSharp.Assets.X2"));
    engine.PlayerProfile = engine.LoadPlayerProfileAsset("Profiles/X2/player.json");
};
BaseEngine.Initialize(hostType, initializers, modules, gameManager, configure);
```

Custom assemblies can use the same logical resource paths. Use
`OpenAssetForPrecache` for descriptors and palette data and
`CreateImageTextureFromAsset` for textures. A host can mount a custom replacement
for the shared images using their existing logical resource names. Each mounted
path has one owner. The default package supplies unoverridden shared resources.

Audio uses the same manifest schema, identifiers, hashes, loop coordinates and
save-state keys as loose assets. Per-path lookups prefer mounted resources and
then check the existing sound directory. The engine verifies and decodes audio
while preparing the level. Playback uses the prepared PCM cache.
The data assemblies use existing project assets. Original per-game character
art, armor, special weapons and pause-menu assets are separate content work.

`player.json` can reference a `physicsAsset` path. Existing profile files can
still use `physics` with a preset name or null for the host's selection. A host
can also set `engine.PlayerPhysics` independently with
`LoadPlayerPhysicsAsset("Profiles/X2/physics.json")`.

A movement descriptor selects one of `common`, `legacy`, `x1`, `x2` and `x3`
through `base`. Omitted settings inherit that preset. For example, a custom
package can disable held-dash ground jumps:

```json
{
  "schema": 1,
  "kind": "physics",
  "base": "x2",
  "name": "MyMovement",
  "overrides": {
    "AllowHeldDashGroundJumps": false,
    "Gravity": 16384
  }
}
```

Use the exact movement property names in `overrides`. Fixed-point numbers
use 16.16 raw units (65536 per pixel). Durations and input delays use whole
frames. A collision box is six fixed-point numbers in origin XY, minimum XY,
maximum XY order. Optional overrides such as `TopLadderDescendOffset` accept
null to clear an inherited value.

The audio descriptor accepts independent `combat` and `collection` maps.
The combat keys are `enemyExplosion`, `enemyDamage`, `bossDamage`,
`shotReflection` and `rideArmorPunch`. Every entry supplies `game`, a numeric
`command`, and an optional `context` (defaults to `Common`). A missing action
uses the base profile. The [equipment profile documentation](player-profiles.md)
describes pickup keys and the loaders for armor, weapon and pause menu assets.

`tools/Test-AssetAssemblies.ps1` compares embedded resources with their source
files. `XSharp.Audio.Tests` also tests reads from a resource-only fixture with
no loose sound directory, including WAV, FLAC, MP3 and loop metadata.
