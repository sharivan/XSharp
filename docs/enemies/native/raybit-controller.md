# Ray Bit body and projectile22

Supported X1 USA ROM:449A00631208FBCC8D58209E66D0D488674B7FB1.
The [source receipt](raybit-source.json) retains body51 at87:D607..D85B,
projectile22 at87:88B5..8967, the face-player/RNG/movement helpers, collider
descriptors and all six sprite85 programs. C# behavior was adapted manually
from these routines; extraction does not itself transpile the AI.

## Body

The Shared controller initializes HP-independent behavior with a forced jump,
timer1, VX+/-0180, upward0400 and gravity40. The first26 admitted updates
retain position; the27th applies gravity before its first1.5/-3.75 movement.
This replaces the legacy fixed38-update idle and16-update preparation.
Prejump flags01 advance the animation without decrementing the standing timer;
the old80 marker enters the airborne phase without moving on that transition.

Airborne movement uses signed8.8 values and the existing source-derived
`X1EnemyTerrain` service, with descriptor(0,-1,12,11,13). Side contact clears
only the low byte of VX, exactly like native byte-STZ1A. Landing sets standing,
timer30/choice0/selector5. It does not clear the stored upward velocity. The
descending image is selected once and held until landing, matching the source.

At timer16, unsigned word distance128 from home can override facing; otherwise
the actor faces X and prepares its next velocity. A fixed number of jumps does
not itself reverse it. When choice0 expires, one native RNG call is masked by03:
zero selects shooting; nonzero selects jumping, with shooting forced after more
than three counted jump choices. The initial forced jump consumes no RNG.
The selection helper falls through to prejump setup even when it selects shooting;
the subsequent marker/counter visit enters selector2. Do not replace this with
a fifty-fifty choice or sample RNG every standing frame.

Shooting emits once on flags01 and returns to standing on the old negative
terminal marker. Allocation failure still consumes that emission event. HP4,
contact4 and resistance row1 remain in the Core adapter. Fatal damage now uses
the reviewed X1 argument1 item-drop helper, including one RNG advance before
allocation. Native player-first ordering uses an actor-owned weapon contact pass;
legacy ordering and explicit damage APIs retain their existing dispatch. See the
[Penguin follow-up](../../parity/penguin-stage-begin/raybit-fix/README.md) for
original admission/hit timing, source revisions and remaining precision limits.
No generic sprite gravity or animation clock moves or
advances the actor a second time. Authored placement is restored before native
initialization, including respawn. Every displayed native body image is available
on each registered body animation.

## Laser

Projectile22 shares the eight64-byte slots1428..1628 with the other reviewed
projectiles when original slots are enabled. General mode retains the engine's
usual entity capacity. The parent writes its integer origin without muzzle
offset; a recycled slot can retain its8.8 coordinate fractions.

Selector3 displays images6..9 at that stored origin. On update11, its old80 marker
selects4, moves the integer origin18 pixels in the firing direction and20 upward,
and queues sound33 without moving along the trajectory. Player contact becomes
active on the following update. Active updates decrement lifetime64 before
contact/motion; there are63 possible2.25-pixel moves. The forming muzzle is not
retired merely because display visibility fails; active display failure retires.
The combat box is(0,0,+/-7,+/-7). This is its own laser image sequence, not a
copy of the body. Its source sprite85 has no native explosion on ordinary
retirement; the shared projectile handler's sprite28 explosion branch is separate.

## Assets and reproducible validation

`EnemyExtractor --x1-raybit-art` regenerates all12 body/projectile images from
graphics7E, assembly85 and palette168, retaining original OAM extents/origins
and all six scripts. Palette entry4 is982840 rather than the duplicated green
entry of the old hand-authored palette. The editor preview uses native selector5
and the same atlas receipt. The entity has no raw subid property; its imported
subtype does not configure this reviewed routine's behavior.

```powershell
python tools/parity/extract_x1_raybit_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet EnemyExtractor/bin/Debug/net9.0/EnemyExtractor.dll --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-raybit-art --output <directory>
python tools/Export-EditorSpriteMetadata.py
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

Pure and adapter tests protect the failed-before first movement, native terrain
landing, unsigned patrol, choice timing/forced shooting, one emission, both laser
directions/offsets, lifetime/culling, native slot exhaustion/reuse, respawn, palette,
available images and serialized continuation. The muted complete-host fixture
checks both slot modes, a single arm cue, a separate16-pixel laser image,
prepared sound count and40 resumed body/projectile/slot/RNG updates.

This functional source-derived port does not establish a complete original-game
movie, PPU or acoustic comparison. Complete pool occupancy/ordering, native lag,
inherited slot attributes, OAM priority and exact contact scheduling remain
separate precision work. Legacy public tuning constants remain source-compatible;
the new controller owns the native timings. The same controllers/terrain data
can be used without Core, graphics, audio or ROM access at runtime.

See [the validation receipt](raybit-controller-validation.json).
