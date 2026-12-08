# Igloo generation and retained Tombot source

Igloo57 enters at87:E354 and generates Tombot3A through the common enemy pool.
The Igloo is the generator, not an object carried by the bird. The supported X1
USA revision is449A00631208FBCC8D58209E66D0D488674B7FB1. The retained
[tombot-source.json](tombot-source.json) includes bounded original bytes/hashes
for both actors, motion/aim services, animation programs and small effects30/31.

## Adapted generator

The source initializes a word timer to60, waits, then enters a first active
interval of288 updates. The active interval attempts allocation every96 updates,
so the first attempt is156 admitted updates after initialization, not166.
It enters a288-update cooldown; subsequent active intervals last384 updates.
The word timer is decremented and checked before the spawn counter: no attempt
occurs on the update that ends an interval. With no other Tombots, attempts are
156,252,732,828,924 during the first1020 admitted updates.

The native84:A1D0 helper returns two bytes per matching active common-enemy
record. Comparing its result with0C imposes a global six-Tombot limit, not a
per-generator limit. At that limit, the Igloo enters cooldown before decrementing
its spawn counter. Native failed allocation still resets the96-update timer.
The Core adapter counts queued/living, non-retired Tombots across all generators;
it guards the general entity capacity before creation. Exact cross-slot ordering
and the complete original common-enemy pool remain precision work.

X1IglooSpawnerControl is serializable and lives in XSharpShared, without renderer,
audio, ROM or RNG dependencies. The Core adapter initializes after authored spawn
parameters are restored, skips the initialization update and restarts its initial
wait after respawn. Existing HP16/row11 Fire Wave/fist resistance, deferred death
and the foreground destruction recipe remain in the original receiver adapter.
Tombot now declares its existing TombotLoad effect as a precache dependency.

## Tombot body/effects adaptation

The generator milestone initially retained the legacy body. The subsequent
[Tombot adapter](tombot-controller.md) now implements the reviewed body and
small30/small31 motion/lifetimes below, with regenerated sprite64 and smoke17
art. The six smoke images match the retained common atlas pixel for pixel; native
OAM priority/layer mapping remains separate presentation work:

- Ordinary initialization selects phase2/counter16/upward0180. Native10 starts
  phase4/subphase0/counter2; clearing only the low byte retains upward0100.
- Takeoff has a2-update preparation,44-update acceleration interval and16-update
  deceleration interval. Transitions skip specific motion/animation advances.
- Pursuit samples the shared integer32-direction helper and halves original
  velocity pairs. Retarget delay is32+(((nativeDirectPage>>5)+globalFrame)&7),
  independent of RNG. Preserve existing velocity when a turn is requested.
- Turning uses animation selector2 and flips facing at flags81, not a fixed11
  updates. Escape uses horizontal distance296 from home, not max-axis298.
- On release, allocate up to two small30 fragments before any child mutation,
  with selectors6/5, Y+9, directed offsets1/9 and VX+/-0080. Effect30 moves on
  initialization, decrements its byte lifetime before movement, falls with30
  acceleration and alternates draw/cull updates. It is not one generic falling
  load. The source allocates31 small slots1928..1D08,32 bytes each.
- Takeoff emits small31 at Y+11 on selected countdown bits. Its sprite17 program
  initializes without drawing, checks the previous terminal marker, accelerates
  upward10 and then moves/draws. Its graphics0A/palette1C/tile-bias80 association is crosschecked
  against all six retained common smoke images. Tombot sprite64 has24 retained frames and8 scripts.
- Native01 presets right. Native10 ORs that bit if X is at/right but does not clear
  an existing right bit when X is left. Exact native80 clears Y's high byte; its
  optional Y escape check reads scratch parameters not set by this caller.
  Preserve opaque import data until that context is understood; do not invent
  a public property for unresolved bits or add a raw subid field to the entity.

## Repeatable checks

```powershell
python tools/parity/extract_x1_tombot_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

The separate extractor console also exports a review packet with `--ids 3A,57`,
`--call-depth 1` and `--instruction-limit 20000`. The tools extract assembly/data; the reviewed C# adaptation is manual.

See [the validation receipt](igloo-spawner-validation.json). Pure/adapter tests
protect word countdowns, boundary ordering, capacity, failed attempts, respawn,
serialization and the receiver's existing weapon policy. Complete-host tests
check update156 and resumed generator/children/RNG state with prepared assets.
This is not a new original-emulator full movie, PPU or acoustic comparison.

The generator tests do not certify the legacy proximity/offscreen policy.
Igloo root87:E381 checks display visibility without an own explicit retirement
branch on display failure; review the shared dispatcher/admission context before
changing that policy. Detailed destruction particles and explosion composition
also remain separate from the retained damage/map recipe.
