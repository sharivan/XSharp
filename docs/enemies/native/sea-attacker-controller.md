# Sea Attacker and the Launch Octopus group emitter

Supported X1 USA SHA1: `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The [source receipt](sea-attacker-source.json) retains body82:A189..A339,
emitter82:FB6D..FCA8, type2/id0F dispatch, fixed-point helpers, both combat
boxes, rise tables, all four animation programs and the five native placements.
C# is a manual adaptation of this assembly, not automatic AI transpilation.
The two Shared controls have no runtime ROM, Core, graphics or audio dependency.

## Body and native group bands

The body initializes HP2/contact2 and resistance row3. It faces toward X and
stores horizontal speed4, but initially moves only vertically. A first update
sets the target height; the following eight updates rise at constant signed8.8
speed. Normal groups contain Low/Middle/High fish rising16/48/112 pixels at
2/6/14 pixels per update. Extended groups contain Low/Middle, rising32/88 at
4/11. Existing coordinate fractions are preserved. The original emitter writes
these band indices into child scratch33; `RiseBand` gives them named meanings.

Reaching the target starts a60-update wait. After20 updates the body selects
its transformation program and changes from the offset14x38 combat box to a
centered16x16 box. After40 more updates it faces X again, selects swimming and
moves horizontally4 pixels per update. Reaching128 pixels from its initial X
stops horizontal movement and begins a6-pixel downward exit. Visibility32/16
and retirement64 use the configured viewport size. Fatal damage schedules the
next destruction dispatch; offscreen retirement is silent and does not drop.
Both body forms keep the standard X1 resistance table. Custom/cross-game
attacks retain configured damage. Destruction uses common explosion23 and the
already-reviewed drop argument1 helper, with its RNG draw and original weights.

## The missing native scenario event

No type3/id1C body is directly placed in the original maps. X1 stage1 instead
contains five type2/id0F emitters at(1775,677), (1907,664), (2143,704), (2272,704)
and(2384,680). Their source bytes are1/1/0/1/1. The exporter previously ignored
this handler, so enabling the body alone could not restore the encounter.

`logic_sea_attacker_spawner` is an optional X1 logical entity. It admits groups
within128 horizontal pixels. Its idle timer stops outside that distance. A low
RNG nibble decrements the admission counter, reset to3 on admission; values13..15
bypass that decrement. Admission prepares36 updates, then the next dispatch
allocates two/three bodies from highest to lowest band. Full or partially full
allocation still rearms the60-update wait. The optional original-slot mode uses
the exact regular enemy range0E68..1227:15 slots, separate from player weapons
and hostile projectiles. Normal mode keeps the engine's larger capacity.

At admission82:FC7E also creates type2/id17 with subtype01. This is **a palette
splitter**, not a visual bubble or telegraph. The adapter reuses the existing
vertical `ChangeDynamicPropertyTrigger`, forward1/backward0. The exporter
retains palette0/1 as indirect resource dependencies, so this action uses prepared
resource snapshots. Spawned boundaries retire offscreen and can coexist as in
the source. Exact native task ordering and allocation of those boundaries remain
precision work.

`ExtendedRise` translates the source zero/nonzero choice. Native source bytes
remain only at the import boundary and in retained ROM event records; this
controller does not consume the legacy inherited `ContentEnemy.Subtype` field.
That unused inherited compatibility property still exists in the common base;
removing it from all older adapters is a separate migration. Noncanonical bit80
also reads global vertical scratch not set by this body. Real placed emitters
use only0/1; no invented meaning for that scratch is exposed.

## Assets, extraction and validation

All14 existing atlas images were checked against the ROM's group2B, assembly2D
and palette86. Pivots, geometry, missing-tile checks and decoded PNG scanlines
match; compressed PNG bytes can differ between zlib versions. Runtime now uses
the actual four native image programs instead of approximate generic sequences.
The idle policy excludes Sea Attacker; unrelated generic actors stay idle.

The imported binary and editable Octopus level are regenerated together:

```powershell
python tools/parity/extract_x1_sea_attacker_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
python tools/levels/regenerate_levels.py --game X1 --stage 1
& ./tools/Test-Regressions.ps1 -NoRestore
```

The level tool verifies all five positions and semantic settings, rejects leaked
packed fields, validates the final binary, imports editable source and rebuilds it
before publication. Named optional entity factories keep this logical controller
out of hosts that do not mount X1 enemy content. Module registration remains
transactional. The editor discovers the public classname and the body's
`extended_rise` keyvalue without constructing gameplay objects.

See [validation](sea-attacker-controller-validation.json) for focused and complete
host results. No new emulator or original-game PPU/audio comparison was performed.
Full native task/contact ordering, scratch inheritance, palette-transition timing,
OAM priority and original effect/task-slot occupancy are not established here.
