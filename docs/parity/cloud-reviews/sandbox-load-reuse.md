# B50 · Reusing graphics during a sandbox level load

The selector can open multiple resource states of the same level.
Many repeat the complete tileset and tilemap JSON. Each copy previously
triggered a parse, pixel validation, bank validation, a 512 × 512 index
atlas and another pass through its maps.

## Ownership and invalidation

* The root package keeps source bytes for those two directories while
  it opens its reachable snapshots. Two selectors can share one path.
  The comparison uses all uncompressed bytes, including the final byte
  and the length. A mismatch takes the ordinary parse and validation path.
  No path cache survives a reload. JSON definitions are read-only.
* Identical geometry can reuse tile validation only while every original
  palette is present with at least its original size. Palette content
  and the other definitions are validated separately.
* The loader can share the private index atlas within that package.
  Each resource state keeps its own colors. Alpha changes can force a
  reservation for the empty map at index zero. The loader keeps offsets
  consistent across the complete layout. Public atlas constructors still
  allocate independent mutable arrays.
* Graphics devices and their texture lifetimes are unchanged. This avoids
  keeping a graphics device or references to a previous stage alive.

## Measurements on 30 December

One Linux .NET 9 Release process per version, one logical processor for
the managed harness, an in-memory graphics device and muted output.
The harness constructed the engine, mounted the X3 assets, loaded
checkpoint zero and ran the first update after each selection.
It sampled process CPU time and current-thread allocations around the
load. Preparation probes and first updates are outside those intervals.
The warm trials followed the same sequence in both processes.

| Trial | X3 selection | Prior MiB | Reuse MiB | Prior CPU ms | Reuse CPU ms |
| ---: | --- | ---: | ---: | ---: | ---: |
| 1 | Hornet | 493.05 | 391.41 | 16,774.3 | 11,926.5 |
| 2 | Hornet | 201.52 | 88.24 | 5,388.1 | 3,453.9 |
| 3 | Crawfish | 211.61 | 117.80 | 3,860.0 | 3,756.3 |
| 4 | Hornet | 211.65 | 92.18 | 2,764.3 | 3,385.1 |
| 5 | Crawfish | 178.26 | 96.68 | 2,828.2 | 2,890.6 |
| 6 | Crawfish | 178.18 | 100.60 | 2,593.0 | 3,276.2 |

Allocations fell from 1,474.27 to 886.91 MiB across six loads. These
are cumulative allocations. They do not measure peak memory. CPU time
increased in the last three trials. Background workloads varied, so these
observations cannot establish a repeatable load-time improvement on Windows.
The first 64 bits of both foreground and background texture SHA-256 hashes
matched after each update. This is a separate observation from the exact
index-array comparison below.

## Reproduction and regression coverage

Run the synthetic tests without a graphics device. For the additional
catalog check, set `XSHARP_TEST_LEVEL_CATALOG` to a complete local
sandbox Levels directory containing `catalog.json` and its packages.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
export XSHARP_TEST_LEVEL_CATALOG="$PWD/XSharp.LevelSandbox/Assets/Levels"
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~LevelPackageTests|FullyQualifiedName~LevelResourcePackageTests|FullyQualifiedName~LevelSnapshot'
```

The catalog control checks fresh atlases against the prepared ones for
each selection, including both Doppler II routes. On the local catalog,
51 selections yielded 224 distinct states within their packages and
448 layer atlases. Of those, 286 used an earlier instance. The comparison
covers every index byte, palette name, map count and offset. The synthetic
controls also change equal-length definitions, shorten a palette, change
only alpha, reuse a path, leave one unused and reopen the same input.
Windows startup, GPU uploads and the first displayed frame remain separate
measurements.
