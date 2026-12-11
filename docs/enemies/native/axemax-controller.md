# Axe Max: native cycle and regenerating logs

The composite Core architecture is retained: a placement/root, a solid base,
a damageable lumberjack and solid logs with weapon receivers. Native clocks
live in device-independent Shared classes, using the existing native sprite
animation interpreter. This is a manually adapted source port; the extractor
retains source/data and does not automatically transpile AI.

The canonical MegaEDX catalog is `MegaEDXCore/Research/mmx1-axemax.json`.
USA1.0 body81:D023 moves to81:D033 in USA Rev1; projectile08 moves from81:B187
to81:B191. These offsets differ. Seven named spans per revision retain original
bytes and hashes. The six scripts atAF:B08D are byte-identical between the two
revisions. Source26 is contact damage3; the common initializer sets resistance
row3 in28. Body HP is8, rather than the legacy16. Both body and log receivers
use the reviewed row3 for native X1 weapon columns. Other-game/custom attacks
retain their existing damage contract. Body destruction has no item-drop call.

## Native timing and engine integration

Initialization selects standing script5 and starts30 admitted updates. The
upper child must be ready before entering the throw state; otherwise the actor
retries after one update. Throw preparation selects script1, advances animation
and decrements36 on that same update. It releases the lower child when that
timer reaches zero. An old terminal marker with remaining duration2 starts the
second throw. The final terminal marker with duration1 restores standing and a
32-update wait, and requests the40-update post-throw regeneration delay. A
successful thrown-log contact requests the native120-update laugh. Custom pile
sizes preserve their previous number of throws; imported actors use two logs.

Child maintenance arms16 only when the missing-child counter is zero. Both live
children clear it. Throwing holds the missing-child countdown; it does not
continually reset or advance it. The remaining-base state resumes that countdown
after body death. A failed lower allocation rearms16. The engine retains its
general entity capacity; complete original slot occupancy is a separate policy.

Regenerating logs accept weapons while rising. Sixteen one-pixel moves reach
idle on the sixteenth move, and that transition does not respawn/refill the
weapon receiver. Initial/renewed base/logs request their prepared X1 formation
cue7D; throwing and restoring an existing log do not replay that cue.

All14 body/base/log images now come from original OAM/tiles/palette, replacing
manual atlas crops. The body displays its native script image directly, with no
second host animation clock. The editor uses the same native initial selectors
for the body, base and log previews. The root declares its component precache
dependencies, so this composite can be prepared before gameplay.

Both the compatibility factory and regenerated `enemy_axe_max` placements use
the existing32-pixel camera-column scanner. The importer exports semantic
`SpawnOnNear`, `SpawnOnCameraColumn` and `Respawnable` options; it does not expose
id/subid on the runtime actor. Regeneration checks placement coordinates and
options against the retained native event inventory.

## Evidence and limits

The106-update293..398 fixture is regenerated from the original Penguin capture.
It checks phase, subphase, action/regeneration clocks, animation flags, duration
and script pointer, with explicitly declared external child-update and fatal-hit
inputs. It is not an autonomous scene replay. Actual production independently
protects admission292/293, action clocks through364, regeneration through336 and
body HP through338. The first live child-contact difference is337; body HP first
differs at339 and body destruction occurs at370 rather than365. Later matching
timer values do not erase that discrepancy.

The actual unassisted Penguin suffix moves its first motion/camera difference
from381 to404 and its first stored-velocity difference to405. RNG420 remains
open. Motion matches245 of833 input results159..991 (29.4117647059% of that
declared suffix, excluding aligned frame158). Startup, complete scene/pool
initialization, precise buster contacts, log pushing/carrying, retirement and
full PPU/acoustic equivalence remain open. In particular, native X is pushed
sideways by a log at404; the generic solid resolver instead lands him at405.
Do not replace that native interaction with a frame-specific position fix.

The complete-host snapshot test saves after the first released log, then compares
120 subsequent updates across restore: controller/animation state, health,
position, velocity, regeneration, log motion and RNG. It checks native displayed
images, prepared sound count and all eight muted outputs. It does not certify
old snapshot migration or native pool/lag parity.

```powershell
python tools/parity/extract_x1_axemax_source.py --rom <USA1.0> --rev1 <USARev1> --scene docs/parity/penguin-stage-begin/native/scene.bin.gz --check
dotnet EnemyExtractor/bin/Debug/net9.0/EnemyExtractor.dll --rom <USA1.0> --x1-axemax-art --output <directory>
python tools/Export-EditorSpriteMetadata.py
python tools/levels/regenerate_levels.py
python tools/parity/sync_x1_slope_research.py --catalog axemax --studio <HunterBaseStudio>
```

MegaEDX exposes revision-specific symbols and HunterBaseStudio embeds the same
catalog. Studio integration here is research metadata, not a Studio controller,
replay bridge or complete native importer. No new emulator run was necessary;
the recorded original core remains BSNESv115+.
