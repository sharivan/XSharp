# Flammingle body and killable flame

Supported X1 USA ROM SHA1: `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The [source receipt](flammingle-source.json) retains body `81:C02A..C240`,
projectile `81:AB24..ABFB`, the native aiming and motion helpers, animation
programs, collision descriptors and paired death offsets. The controller was
manually adapted from this assembly to C#. Extraction generates source/data/art;
it does not automatically transpile AI. Shared controllers have no renderer,
audio, Core or runtime ROM dependency.

## Body and animation events

Initialization restores the authored placement before starting the source idle
selector, fixes facing left, sets HP8/contact3 and performs no animation advance.
The first active idle update initializes the 120-update countdown. After the
countdown, the activation box must overlap the player before requesting attack.
The next update selects the attack program. The old animation flag40 emits the
flame; flag80 returns to idle. For a player in range at initialization, emission
occurs on active update160, not on the old generic 38-frame state counter.

The source's unconditional branch at `81:C0F0` skips its earlier player-facing
comparison. Consequently the body does not automatically turn toward X. The
separate turning program remains available for an explicit state change. A flame
that damages X or is destroyed increments the parent feedback byte. Idle consumes
this feedback during its wait, then plays two attack-animation cycles without
emitting another projectile. Flags, frame selection, state and counter retention
are covered independently of the engine adapter.

The fixed base and moving head are separate receiver/contact boxes. Pose flags
select one of nine head descriptors. Entity now supports component hitboxes while
retaining their union for broad spatial queries. Actual touch and ordinary weapon
hits test component pairs, so a shot in the empty gap cannot damage the body. The
default one-box path keeps existing floored-origin and edge rules. This does not
promote native inclusive combat-boundary rules globally to other games.

## Flame and destruction

Emission allocates one of eight native 64-byte projectile slots at1428 when the
optional original-slot mode is enabled. A full pool suppresses emission without
consuming RNG. Reused slots retain their8.8 coordinate fractions. The flame has
HP4/contact2, accepts attacks and uses the source32-sector aim with its own
facing-dependent restriction table. It moves at the table's signed8.8 constant
velocity without generic gravity or terrain collision. Native visibility32/16,
retirement64 and signed parent-distance288 checks are retained around the
configured camera dimensions. Retirement cleans up on the next update.

Successful player damage or fatal weapon damage notifies the parent. Contact
retires silently; fatal damage plays explosion23 once before retirement. The
body's own fatal damage is deferred to its destruction update, which invokes
ordinary drops, queues one audible main explosion and creates two silent effects.
Two native RNG draws choose a shared X offset and opposite Y offsets.

## Regeneration and validation

`EnemyExtractor --x1-flammingle-art` exports all23 original OAM frames, graphics02,
assembly09, palette1E and four selectors. No missing tile references are accepted.
Runtime uses the generated rectangles/origins and the original15 opaque colors;
the editor preview uses selector1 frame3 rather than flame frame0.

```powershell
python tools/parity/extract_x1_flammingle_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet EnemyExtractor/bin/Debug/net9.0/EnemyExtractor.dll --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-flammingle-art --output <directory>
python tools/Export-EditorSpriteMetadata.py
& ./tools/Test-Regressions.ps1 -NoRestore
```

See [validation](flammingle-controller-validation.json) for the failing-before
countdown regression, unit/source/art checks and complete muted host results.
This is a functional source-derived port, not a new original-game movie/PPU/audio
parity measurement. Exact shared drop probabilities/RNG ordering, parent slot reuse,
full task/contact ordering, OAM priority, native08/sub05 secondary-effect art and
slot capacity remain precision work.

The [post-capsule trace](../../parity/penguin-stage-post-capsule/README.md)
subsequently established that camera-placed bodies retain their enemy slots
offscreen in X1. The original-slot mode keeps them allocated. Other modes
retain the normal configurable retirement policy. The flame has independent
culling. Both body and flame participate in the spatial partition so weapons
can discover them. The body rejects hits in the gap between its two boxes.

## Penguin post-capsule drop

The X1 USA call at `81:C1A6` uses `84:A37F` with row 0 before the explosion and two offset draws.
The [movie audit](../../../tools/parity/audit_x1_penguin_post_capsule.py)
checks the RNG, the large health pickup and the actor lifetimes against
the retained BSNES reference with native update cadence.
