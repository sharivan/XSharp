# Spiky shell, terrain states and exposed wheel

Supported X1 USA ROM:449A00631208FBCC8D58209E66D0D488674B7FB1.
The [source receipt](spiky-source.json) retains body15 at82:9BCB..9F4A,
slope classification, movement helpers, collider descriptors, receiver3 and
seven sprite22 programs. C# was manually adapted from these routines. The
extractor generates source/data/art; it does not itself transpile the AI.

## Armored movement

Initialization sets shellHP2/contact2, caches speed0180, stores upwardFC00
and probes terrain before selecting animation0. Initial velocity follows the
unsigned player-X comparison; the native facing helper only sets bit40 for a
player on the right, preserving an inherited right-facing flag on the other
branch. The adapter restores placement before initialization and supplies its
authored direction through a named direction property, not a raw subtype.

Ordinary rolling applies the fixed1.5/4 horizontal/downward movement, then the
existing source-derived X1 enemy terrain resolver. It does not use generic
engine gravity. On a side contact without floor contact, facing reverses
without inventing a jump. With floor contact it selects animation1, stores
upward0600, caches the entering VX, sets VX0 and gravityC0. The next update's
gravity-first motion therefore rises5.25 pixels. Landing selects0, reverses
facing, negates cached VX and restores upwardFC00.

The raw below byte is classified by84:9AAB/9ACD. Its CPX/BPL decisions retain
byte signed-result behavior; direction/velocity can invert categories through
86:BB9A. Slopes enter a separate state, select3 or6 and retain slope class,
acceleration3/4 and acceleration direction. Starting this state does not move.
The moving branch compares the high byte of VX with04, rather than clamping
the whole speed to4 pixels. Returning to ordinary rolling preserves the
original class-dependent4-subpixel adjustment toward ordinary speed.

The rolling and wall-hop dispatch advances animation once per admitted update.
Slope dispatch advances it twice: once in its own wrapper and once in its
parent wrapper. The adapter disables generic gravity, automatic animation,
world physics and generic offscreen retirement to avoid an extra update.
Native visibility margins32/16 and retirement margins64 are retained around
the configured camera dimensions.

## Exposed wheel and destruction

Depleting the shell restores oneHP, selects2 and enters the exposed controller;
a nonlethal shell hit does not remove it. The exposed collider changes the
combat box to(0,9,13,11); the terrain descriptor stays(0,3,13,16,13).
Animation flag01 admits friction5 and movement. A nonfloor contact can execute
two movement helpers, retaining their asymmetric vertical acceleration and
the original pre-state collision reference. No-contact or terminal flag80
starts a3-update death delay. A fatal hit on the exposed wheel starts1 update.
The adapter defers Sprite.Break only for that accepted fatal-damage path;
external explicit Break retains its normal engine behavior.

Terrain results now expose their final relative probe offsets, corresponding
to native slot29/2A. A subsequent root lookup uses the corrected origin plus
those offsets; this differs from keeping the old absolute query point after
floor correction. Raw3F schedules death without a drop. The existing terrain
origin/probe/code/contact fixtures still guard the resolver's old results;
those historical captures do not independently capture the newly exposed
slot29/2A fields, whose retention follows static code and focused tests.

Natural completion, fatal damage and raw3F use the existing shared explosion
receiver, queued once. The reviewed body has no separate action-sound queue
or child projectile. Shared explosion23, hit audio and ordinary drop handling
remain in Core. The thirty-column standard receiver3 is used for original X1
attacks; custom/other-game attacks keep their configured damage.

## Art and validation

`EnemyExtractor --x1-spiky-art` exports graphics1F, palette3E and the28 images
used by all seven reviewed selectors. Assembly entries28..30 are not referenced
by those scripts and include unrelated/unloaded tile references; they are not
silently admitted as missing art. Original OAM extents/origins are retained,
including transparent padding. Runtime and the editor preview use the same
regenerable atlas rather than the old manual rectangles.

```powershell
python tools/parity/extract_x1_spiky_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet EnemyExtractor/bin/Debug/net9.0/EnemyExtractor.dll --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-spiky-art --output <directory>
python tools/Export-EditorSpriteMetadata.py
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

The [validation receipt](spiky-controller-validation.json) records the failed-before
4-pixel falling case, native terrain/HP regressions, slope/wall/marker tests,
source/art regeneration and complete-host checks. Shared logic has no runtime
ROM, Core, graphics or audio dependency. This functional source-derived port
does not establish new original movie/PPU/acoustic parity. Full native slot/task
and contact ordering, inherited scratch state, OAM priority, global drop timing
and lag remain separate precision work.
