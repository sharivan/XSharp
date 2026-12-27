# X1 native identity census

The [compact census](x1-native-census.json) reconstructs the sampled identities
in four USA Rev 1 movies. It reads original low WRAM independently of XSharp,
its emitted actors and the comparison reports. **All four remain unverified.**
The [whole-movie procedure](verified-movies.md) still requires a reviewed
mapping and independent observations in every domain.

| Original capture | Samples including zero | Occupied observations | Of which logical events | Observed runs | Vacant with retained data |
| --- | ---: | ---: | ---: | ---: | ---: |
| [Second Bee Blader](x1-intro/1.json) | 704 | 4,151 | 1,513 | 161 | 31,049 |
| [Jamminger](x1-intro/3.json) | 350 | 1,016 | 431 | 20 | 18,584 |
| [Iceless](iceless/native/metadata.json) | 419 | 1,823 | 297 | 21 | 13,680 |
| [Collision regression](x1-collision-regression/native-metadata.json) | 1,150 | 4,696 | 2,210 | 15 | 32,104 |

## Reproduce

Point `$movies` at the original BK2 directory. Each private Intro subdirectory
`1` and `3` under `$captures` contains `source.bk2`, `metadata.json`, `scene.bin`
and `frames.csv`. The two Kuwanger captures are in the repository.

```powershell
python -B tools/parity/x1_native_census.py --movies $movies --captures $captures --check
$env:XSHARP_TEST_X1_INTRO_CAPTURES = $captures
python -B -m unittest discover -s tools/parity -p test_x1_native_census.py
```

Use `--output FILE` in place of `--check` to generate a review copy. Optional
`--frames DIR` writes private diagnostic envelopes with an `inventory` and
per-sample inactive addresses and fingerprints. Tests without private captures
still expand all four reports and rescan the two retained scenes.

The validator checks the raw BK2 SHA-256, revision, core, savestate flag and
input count, both private BK2 copies, raw CSV and uncompressed scene digests.
It requires exactly 8 KiB per state and matches every frame number and all
27 WRAM columns against the CSV, including the inactive vehicle. The emulator
supplies lag separately. These checks bind the supplied files to their receipts.
They cannot establish that a fresh emulator run will produce identical data.

## Identity and storage

The [scheduler review](native-code/x1/x1-service-80d2c1.md) identifies the
physical records below. Its USA 1.0 analysis guides the layout. The counts
and placement checks here use the supplied USA Rev 1 captures.

| Bank | First slot | Count | Bytes each |
| --- | --- | ---: | ---: |
| Final, auxiliary | `$0C38`, `$0C98` | 3, 12 | 32 |
| Fixed vehicle | `$0E18` | 1 | 80 |
| Enemy, shot, child | `$0E68`, `$1228`, `$1428` | 15, 8, 8 | 64 |
| Item | `$1628` | 16 | 48 |
| Effect | `$1928` | 31 | 32 |
| Logical event | `$1D08` | 16 | 16 |

Each sample covers all 110 records once. Every nonzero activity byte counts,
including offscreen, pending, restricted and unknown types. This includes
268 auxiliary charge observations and 1,569 final armor observations. The
[armor and charge projections](x1-registration-coverage.md) still need an
ownership review. Player and camera have separate domains.

Each `runs` entry gives hexadecimal address and selector, then inclusive first
and last sample. `expand(report)` constructs the identity sets in address order.
For example, `enemy:0E68:22@327` first appears at sample 327. A vacant sample
or selector change ends a run. Parameter, activity flags, camera position and
animation changes leave the ID intact. A first observation at zero says nothing
about earlier births. `candidateSha256` pins the expanded inventory with
`verified_movies.digest`. Neither a hash nor a stable run proves uninterrupted
ownership between samples.

A zero activity byte with nonzero phase leaves an unavailable allocation word
(`blocked`). No such sample occurred. The remaining vacant records contain
95,417 retained observations and 181,427 entirely zero observations.
`inactiveSha256` pins the per-frame inactive list. Each frame hashes every
vacant address as a little-endian word followed by its entire record, in
address order. This covers old links, selectors, fractions, speeds, timers
and scratch fields. See the [field decoder](x1-inventory.md) for interpretation.

## What the original data establishes

- The `origins` check reads the shipped native stage event table **after**
  enumeration. For 21 runs the stored pointer selects a matching index, type,
  ID and subtype. All 103 sampled pending markers match their original integer
  coordinates. The [elevator](x1-collision-regression/README.md) already exists
  at sample zero. Its position can differ from the original marker.
- The [mounted cannon](native-code/x1/x1-actor-16.md) has 101 reciprocal
  parent links. The [rotor](native-code/x1/x1-pool-f3cf-1f.md) has 252 attached
  and 46 detached observations. The mounted gun, a dropped [ammo pickup](native-code/x1/x1-pool-f336-01.md)
  and [foreground edits](x1-intro/event-reservations.md) can retain misleading
  placement words. Patch 2 writes one byte and can resemble `$FA02`.
- Logical IDs cover [locks](x1-intro/camera-locks.md), [resource splitters](x1-intro/splitter-retirement.md),
  [lighting](x1-intro/highway-lifetime.md) and foreground edits. Their candidate
  absence lists cover sprite animation and health. Only the light is marked
  nonspatial. Its phase zero can mean normal play, and its wait remains state.
  A promoted lock needs its region in place of the original marker.
  The census grants no timer exemptions.
- `controls` records initial values and changes. Bits 0–5 of `holdMask`
  represent nonzero selectors at `$1F13..18`. In [Iceless](iceless/heart-fix/README.md)
  the heart owns the acquisition signal from 229 through 318. Capacity rises
  at 313 and 317. The holds clear at 318 and the item retires at 319.
- `vacantWrites` gives the later sample, address, stored selector and changed
  decimal offsets where both samples are vacant. In the second Bee Blader
  clip nine such effects store [`$24`](native-code/x1/x1-pool-f3cf-24.md)
  at 659. Four store [`$25`](native-code/x1/x1-pool-f3cf-25.md) at 665 and
  seven at 685. These changes prove writes between samples. They cannot count
  every transient birth or establish its lifetime.

The capture ends at `$7E:1FFF`. Admission flags in the upper WRAM event table
and same-slot reuse within an update remain unresolved. The census cannot
prove that every controller outside these banks has a reviewed mapping,
including HUDs, listeners and triggers. It does not compare managed behavior,
rendered visibility, timers or full inactive-state semantics. Keep these
diagnostics outside the reviewed inventories and verification registry.
