# X1 Missile: invisible foreground receiver

Event `46` is a stationary damage receiver for the missiles drawn by the Storm
Eagle foreground. It is not a flying enemy. The native handler at `87:BC8B`
clears draw flag `0E` after the weapon-damage helper and never initializes a body
sprite, contact damage or ordinary offscreen culling. The generic group `7C`
sprite record, including its stage resource context, does not describe this
event's live body. Its legacy atlas remains available for compatibility, but
neither the runtime nor editor displays it as the receiver.

The revision-pinned [source record](missile-controller-source.json) retains the
handler, helper, damage row, placement tables, map patterns and camera code. This
is a manual C# adaptation of reviewed assembly, not a generated CPU emulator.

## Placement and damage

Native stage `05` has five placed events, using selectors `2,1,0,4,5`. Selector
`3` has a valid table entry but no placed event was found. The import factory
keeps the authored activation position and translates the selector into named
configuration; only the active receiver moves to the source table's center.

| Selector | Damage center | Strip origin | Half size | Strips | Pattern |
| --- | --- | --- | --- | --- | --- |
| 0 | 848,1632 | 800,1600 | 52,32 | 6 | alternating |
| 1 | 848,1376 | 800,1344 | 52,32 | 6 | alternating |
| 2 | 848,1120 | 800,1088 | 52,32 | 7 | alternating |
| 3 | 904,1120 | 896,1088 | 12,32 | 1 | alternating |
| 4 | 3312,928 | 3200,896 | 116,32 | 22 | alternating |
| 5 | 3792,552 | 3744,528 | 52,24 | 4 | blank |

HP is 32. Damage row 3 at `86:EFD7` gives normal/semi/full X1 buster damage
`1/2/4`, rather than the generic enemy resistance. Lethal damage enters native
subphase 2; the next update prepares subphase 4 and a six-update countdown.
The receiver never deals contact damage, drops items or rearms its native event.

The public configuration consists of `CenterOffset`, `DamageBounds`,
`DestructionOffset`, `DestructionStrips`, `TilePattern`, `ReplacementTilemap`
and the three replacement-column arrays. Custom maps can supply different
prepared tilemap IDs without encoding native selectors in gameplay entities.
Columns are copied on initialization and accept one through 64 nonnegative IDs.

## Strip destruction and sound

Every sixth destruction update removes one 16-pixel-wide strip. Two explosion
attempts each consume two full RNG results, masking X by 15 and Y by 63. Those
four draws occur even when the visual pool is full. Each attempt immediately
queues existing native common sound `23`, with deduplication disabled. The final
attempt position becomes the receiver's stored origin. There is no shot or
generic death cue.

The local helper at `87:BD37` uses a **16-bit accumulator and 8-bit indices**;
decoding it as M8 loses the `0508` small-effect initialization. It calls
`84:A462`, which requests common effect `02`, assembly `08`, subtype `05`.
The current host reuses the prepared common explosion visual and its optional
X1 small-effect slot budget. Exact subtype-05 artwork/lifetime and the original
SRAM bookkeeping remain a precision gap.

Native map actions 7/8/9 resolve through the **stage-05** pointer table:
`84:BD39`, `84:BD4A`, `84:BD5B`. The patterns are vertical columns
`56,58,58,61`, `57,59,59,61`, and `0,0,0`. Each step alternates 7/8 except
selector 5, which always uses 9. The host resolves the whole column against the
already loaded tilemap before writing it through the normal dirty-map path.
No ROM read, file load or sound precache occurs during destruction.

## Horizontal camera tremor

`84:A31A` requests duration 6, amplitude 5 and period 2. The horizontal half of
`80:E169` produces offsets `5,0,0,5,5,0`, with later requests resetting the
global effect. An independent logical entity outlives the destroyed receiver.
It implements the reusable `ICameraShakeSource` presentation interface. The
renderer samples sources once per world pass; world geometry and sprites share
the offset while logical camera coordinates, physics and HUD remain unchanged.
Existing head-impact shake is preserved. This is not a completed implementation
of configurable `env_shake` or the X2 Gator stage's tremor system.

## Regeneration and validation

```powershell
python tools/parity/extract_x1_missile_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
python tools/Build-NativeSoundAudit.py --actor X1:Missile
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

The source tool regenerates the retained source receipt and host-independent
shared data. The existing imported binary/editable events already identify
event 46 and contain the required map definitions; their factory translation
applies on loading, including after a fresh ordinary level export. No special
manual level patch is required.

The [validation receipt](missile-controller-validation.json) records the failing
generic-body regression, all six source variants, exact strip clocks, damage,
paired audio/RNG under pool pressure, serialization, custom columns and world
presentation sampling. Muted complete hosts use an actual imported stage-05
placement and a real X1 buster shot, compare 20 updates after full save/restore,
and verify removal, maps, effects, RNG and prepared audio on DX9, D3D11 and
OpenGL in both entity-budget modes.

These checks establish functional source adaptation and engine continuation,
not whole-stage original movie/PPU/acoustic parity. Native regular-pool task
ordering, allocation residue and exact common-02/subtype-05 presentation remain
open. Old snapshots containing the former generic Missile fields are not
certified compatible; the established bounded player replay remains a separate
regression contract.
