# Internal MegaEDX API

This standalone library is the C# MegaED X reader used by XSharp's ROM world
loading and level import/export tooling. It has no renderer/audio dependency.
Existing ROM stage/checkpoint decoding remains separate from runtime simulation.

The [X2 runtime research register](../docs/x2-runtime-research.md) links the
revision-pinned investigations, original measurements, reusable fixtures and
remaining parity work. `Research/mmx2-usa-runtime.json` is the canonical catalog
synchronized with HunterBaseStudio; `Research/mmx2-progress.json` records the
measured milestone and evidence hashes.

```csharp
var symbols = XSharp.MegaEDX.Mmx2RuntimeResearch.GetSymbols(romPayloadSha256);
```

The API returns read-only SNES bus addresses, widths, encodings and descriptions
for the documented X2 USA payload only. Strip any copier header before hashing.
It does not import native emulator save states or enable arbitrary ROM writes.
Checkpoint camera maximums become world edges after adding viewport dimensions;
effective/requested runtime top-left limits remain distinct. A later movie's
active limits, graphics set and controllers are not reconstructed by loading the
checkpoint alone.
