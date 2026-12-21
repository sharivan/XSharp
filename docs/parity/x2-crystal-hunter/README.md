# X2 Crystal Hunter

This is the source-based Crystal Hunter implementation on the native weapon
branch. It is not full original-movie parity. The charged HDMA table builder and
DX9 layer distortion are implemented; complete per-enemy response rows, native
scene/drop allocation and original rendered-frame scheduling remain separate
work in the broad active goal.

## Original source and extraction

The supported USA ROM SHA1 is `637079014421563283CDED6AEAA0604597B2E33C`.
`source.json` retains the reviewed bytes, animation scripts, OAM, upload records,
palette programs and addresses. `ordinary.asm` and `charged.asm` are bounded
automatic control-flow recoveries, not complete linear listings: table targets
and callee-return register widths require the separately retained byte receipts.
The extractor produces data and assembly; no automatic AI translation is used.

- Selection02 uses ordinary actor07 (`01:8D1C`) and charged actor10 (`01:9CCF`).
  Actor0D/16 (`02:AC08`/`08:E57F`) belongs to Magnet Mine and must not be used
  as a Crystal Hunter controller reference.
- The ordinary launch uses native VX0340, VY0000. Holding up selects VX0300,
  VY0140 instead. Native positive VY is upward. `00:D919` subtracts gravity10
  before XY integration; `01:8DC0` clamps only the high velocity byte toFB,
  preserving its low byte. Reflection reverses VX and inhibits damage for30
  admitted updates.
- The common damage receiver (`08:DA9B`) records actor07's target in weapon+38.
  A surviving accepted hit enters the capture controller. Reflection80 uses the
  ordinary reversed-flight path. The boss/actor35 exception does not become a
  frozen platform. Compatibility is opt-in: authored/unreviewed receivers are
  not automatically eligible for a crystal. Authored enemies can override
  `CanBeCrystallized`; incompatible receivers reflect by default, with reviewed
  response80 targets also publishing `ReflectCrystalHunter`. A deliberate
  damage-only boss weakness can override `TakesCrystalHunterDamageWithoutCapture`;
  this reserves the native actor35/Overdrive Ostrich exception without treating
  every unsupported enemy as an ordinary damage target.
- Capture copies target integer coordinates while retaining weapon fractions,
  selects sprite10/script2, then tests the old animation marker before changing
  to the frozen script3 and requesting sound43. Frozen collision half-extents
  are16x21. Falling crystals use gravity40 and a half-speed upward bounce.
- A settled crystal is indefinite unless the native scene flag1F72 enables its
  F0-update expiry. `LimitedCrystalLifetime` exposes that semantic choice; native
  scene flag import is not yet connected automatically.
- The break probe is centered six pixels below the crystal with half-extents
  16x15. Native integer horizontal player speed must have magnitude at least3.
  This includes suitable airborne movement; it is not merely a dash-button test.
- Shattering requests explosion23 and sound2C. Eight small08 effects use variants
  25/26, sprite10/scripts4/5, resident palette, gravity30, source velocity rows
  `06:EE38`/`EE48` and slot-dependent alternating drawing. Each successful
  reservation consumes two creation RNG draws; initialization consumes another
  two. Native item row8 consumes a further draw and chooses small/large health
  with equal probability. The native pickup pool and landing/shatter camera shake
  have not yet been reproduced by this host adapter.
- `06:AF57` allows one outgoing shot. Player+AA (`0A82`) additionally limits
  ordinary Crystal Hunter actors, including frozen crystals, to three. Formation
  releases the outgoing count at `01:8E72` without releasing the total count.
  Base/additional charge prices are0100/0100, with shared native armor discounts.
- Charged actor10 transitions forB4 (180) admitted updates, then sets1F32=80,
  1F33=01 and a F0 (240) admitted-update timer. Both native gameplay entries
  (`00:8F7A` and `00:98D6`) increment that gate and skip the entire gameplay
  opportunity on odd parity, before RNG/player/actor dispatch. Thus the slowdown
  timer lasts480 opportunities, not240 video frames; a final odd opportunity and
  admitted routine0C cleanup precede removal of the gate. Its pulse45 occurs
  with remaining timersC0/80/40. Intentional weapon slowdown is independent of optional SNES
  overload/precision policies.

Sprite10 has16 frames and six scripts. Selection02 first loads raw graphics
program40 (`06:9788`); images0/10..15 depend on those resident tiles. Flight
images1/2/4/5 retain image3's partial DMA. Both sets must be present in a
self-contained atlas. Palettes42 and102 supply projectile/player colors.

Regenerate without an emulator or renderer, from the repository root:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --player-weapon x2-crystal-hunter --output "$env:TEMP/xsharp-crystal-hunter-packet"
```

Copy `CrystalHunterX2.png/json` into `XSharp.Assets.X2/Weapons`, generated
`X2CrystalHunterData.g.cs` into `XSharpShared/Engine/Players/X2`, and the source
JSON/assembly receipts into this directory. The optional X2 resource assembly
contains assets only; simulation and extraction have no render/audio dependency.

## Host behavior and validation boundary

The native compatibility check is not a geometric size test. Common enemy
initialization (`00:DA22`) selects response row3; actors can replace that row.
Column07 is01 in row1 (`06:F411`), and80 in rows2/3 (`06:F4A9`/`F4CF`). The
current review verifies Scriver, Disk Boy, Pararoid V1 and Pararoid R5 selecting
row1; their surviving accepted hits may form crystals. Aclanda, Cannon Driver,
Barite Laser, Garakuta and Hanged Reploid use reflecting rows2/3. These bodies
reverse the shot without damage. Shared reflection rejects the hit before
accepted-hit callbacks can queue body/head destruction, while each actor's
hit-zone and admission gates remain in place. Shield/part and
remaining-actor response coverage is still a per-controller review task.

A free projectile never selects the crystal-forming script, including when it
passes solid map terrain. The hosted screenshot uses an explicitly eligible
invisible test target to isolate capture/solid geometry; it is not evidence of a
crystal forming in an empty room or a native small-enemy live capture.

Registration uses the shared inventory/energy/console system and the optional
X2 assembly. All visual/audio dependencies are prepared at level loading.
`IEntityUpdateOwner` suspends separately stored body controllers when their
enemy is crystallized; independent emitted projectiles keep their own updates.
The captured enemy is retired with its crystal, preventing a hidden controller
from continuing to attack or restoring the wrong actor after offscreen removal.
No serialized fields are added to the preexisting Enemy hierarchy. The new
weapon owns the saved target reference; a derived engine lookup is invalidated
on load/restore and updated immediately on capture. This avoids changing the
field layout of historical enemy save states. The hosted save/movie tests cover
the new capture lookup; they do not certify every older recorded movie.

The charged gate runs before gameplay RNG and FrameCounter advance, while video,
input opportunities and pause/menu presentation remain responsive. Save states
retain its odd/even opportunity phase in the effect's portable controller.
No CPU overclock or artificial console-overload pauses are required for this.

## Charged distortion

`X2CrystalHunterWarpControl` ports `$01:9D4F..9EA6` without a graphics device or
ROM dependency. It retains both224-word buffers, alternating publication phase,
16-update pulse clock, initial32/subsequent16-update expansion clock and the
180-update lifetime. `$06:B7D2..B83C` supplies the descriptor, indirect tables and
expansion patterns through regenerable extractor data. These are not sine-wave
approximations. Native unsigned word arithmetic also preserves scroll wraparound.

The descriptor uses indirect HDMA mode2 and register `$210E` (BG1 vertical
scroll). `$08:831D..8328` copies the prepared table at`$0952` to the published
table at`$0902`; this explains why the actor's header and builder use different
addresses. The180th build clears the channel enable, before the240-update slow
phase. `native-warp.json` retains hashes of both complete buffers for every one
of the180 builds, together with clocks, parity, header and prepared/published
tables. The test compares every captured word through SHA256, not selected rows.
The receipt pins the ROM, state, core, emulator, timing settings and Lua checksum.

The additional Right-held capture verifies X stays at integer(129,943), camera
Y784, across all179 visible routine02 rows. The native freeze bytes1F25..2B are
all01 then clear on the transition into routine04. X resumes horizontal movement
on subsequent admitted slow updates. The host holds player/camera, sprites and
their separately owned controllers during the distortion; ordinary logical
entities and menu presentation remain independent. Fine-grained native frozen
pool exceptions and OAM submission are not claimed equivalent by this adapter.

DX9 renders each foreground priority pass into a precached transparent target,
then samples it with the native signed vertical offsets. Sprites, background BG2
and HUD are not distorted. Keeping the two priority passes separate preserves
sprite interleaving. The HLSL shader is compiled during device initialization;
the target, scanline texture and upload arrays are prepared during device/asset
setup. Rendering only updates existing resources. This is a backend-specific
implementation behind a common presentation contract, not the planned universal
shader language.

Direct3D11 and OpenGL now implement the same contract through SDL2's accelerated
geometry path. SDL2 exposes no portable custom-shader hook, so a prepared batch
of one-pixel strips samples the source target with the same point-sampling rule.
No source pixels are read back or reuploaded by this pass. Row-index and vertex
arrays are allocated during device preparation and rebuilt after device resize.
DX9's shader explicitly aligns raster and texture pixel centers, including at
fractional logical scales. `VerticalScanlineScroll.MapSourceRows` provides the
corresponding device-independent point-sampling map for other consumers.

`backend-validation.json` records the subsequent three-backend milestone. All71
render tests passed, including12 cases covering both SDL drivers, three target
heights, two logical heights and five native waveform states. Six portable
scanline-map cases passed. Muted full weapon fixtures passed on Direct3D9,
Direct3D11 (with original object slots) and OpenGL, including GPU row samples at
logical heights224/280, capture/shatter, transition admission and save/BK2
continuation. This is current backend integration evidence, not original PPU
publication equivalence. To run a fixture after building the host:

```powershell
python tools/parity/run_crystal_hunter_smoke.py --backend direct3d11 --slots --output <new-empty-directory>
```

Use`direct3d9` or`opengl` for the other drivers. The runner keeps the window hidden,
mounts the level/weapon packages and reuses existing Sandbox audio files.

The authored224 rows are centered in logical camera pixels. Taller viewports
leave the extra rows undisplaced; pixel scaling changes sampling resolution,
not controller clocks or the wavelength. Both distortion buffers are included
in the effect's state and BK2 continuation.

The distortion milestone passed6620 engine tests (34 existing skips), all91
extractor tests and eight new portable cases. Both muted DX9 allocation modes
passed40-update distortion save/BK2 continuation, the player/camera hold,
ordinary capture/shatter, charged slowdown and no late asset loads. The GPU
fixture verifies every target row against an independently encoded color ramp,
first without displacement and then using the native waveform. Builds completed
without warnings/errors. `warp-validation.json` records these results, matching
Demo/Sandbox/smoke assemblies and the retained `host-warp.png` image. The older
`host-validation.json` describes the preceding functional milestone.
Text artifact hashes in the new receipt normalize CRLF to LF before SHA256,
so a Windows Git checkout does not invalidate the evidence through line endings.
PNG and assembly hashes use their binary bytes unchanged.

To regenerate the original evidence with a compatible prepared BSNES state:

```powershell
python tools/parity/capture_crystal_hunter_warp.py --state <prepared.State> --output <new-empty-directory> --move
```

The tool uses the private background-desktop launcher, muted unthrottled stock
BSNESv115+, protects the user's ROM/state/configuration hashes and emits full
temporary data plus`native-warp-summary.json` for the retained fixture. It grants
only arms, weapon selection and energy; it does not inject a scene, camera,
palette or graphics. The fixture proves the builder for this stationary admitted
anchor. It does not prove the complete native PPU image, NMI publication latency,
other actors' scheduling or whole-stage movie equivalence.

Run focused source/controller checks and the muted DX9 integration smoke:

```powershell
$env:XSHARP_TEST_ROM_X2=(Resolve-Path XSharp/Assets/ROMs/BestGame.mmx).Path
dotnet test EnemyExtractor.Tests --filter FullyQualifiedName~PlayerWeaponExtractorTests
dotnet test XSharp.Tests --filter FullyQualifiedName~X2CrystalHunterTests
```

The LevelSmoke host accepts `--penguin 0 --crystal-hunter`, the optional X2 asset
package, content root and optional `--original-object-slots`. See the retained
host validation receipt for the actual completed checks. Passing these checks
does not prove native gun placement, terrain probes, every enemy's current-state
resistance, whole-stage RNG, exact HDMA/PPU publication timing or stock-core movie equivalence.

The preceding functional milestone (`a2ec2c7f`) passed6612 engine tests with34 existing skips,91 extractor
tests and60 audio tests. The24 Crystal Hunter cases include free-flight/no-block,
native launch rows, explicit receiver eligibility and pre-damage reflection,
capture/fall/bounce/shatter, fragment motion and saved time-gate parity. Both
muted host allocation modes passed40-update crystal save/BK2 continuation and
40-opportunity charged save/BK2 continuation, with an explicit check that the
controller clock actually advances during comparison. Core, Demo, Sandbox and
the smoke host use matching core/shared DLLs in `host-validation.json`.

## Receiver and retained-body correction (2026-12-06)

`contact-source.json` is regenerated by
`python tools/parity/extract_crystal_hunter_contact_source.py`. It pins the USA
ROM, resistance responses, native HP subtraction/death branch, retained target
dispatcher and audio call sites. Row1/column07 is01; rows2/3 are80. The common
receiver subtracts HP before deciding whether the target survives. This internal
debit is preserved following the user's explicit clarification; a compatible
one-HP target follows the native lethal branch rather than forming a crystal.

At `01:8E49`, capture changes the retained target to dispatcher06. Its pointer and
presentation records remain in use while the crystal updates the target's position.
The host now keeps that enemy visible in its captured pose, restores its original
palette instead of retaining a white damage flash, and suppresses the ordinary
`OnDamaged` AI reaction after attachment. Gameplay updates remain suspended for
the captive, including across save states and BK2 replay.

The accepted nonlethal hit queues20 at `08:DB0D`; that missing host notification
has been restored. Formation still queues43 at `01:8E77`, followed by2C on shatter.
The ordinary projectile initialization has no independent launch cue. The player's
charging-bit path also queues03 through008549; this is distinct from the formation
sound (the extracted Common command03 entry contains no audio). No extra buster
launch sound is added to Crystal Hunter.

The revised host fixture renders a visible, already-precached enemy skin, verifies
its palette/frame/visibility and unchanged AI age, checks the accepted-hit cue,
then exercises solid collision, dash shatter, full-state and BK2 continuation.
The retained `host-frozen.png` shows that presentation correction; it is a host
regression fixture, not an original-game PPU comparison.

## Moth opening, X2 US, burner route

Samples count from the movie start at zero. The first shot launches
at (691, 912) on 401. Its motion at 402 leaves fractions (0.25, 0.0625)
when it breaks the shield. The next shot launches at pixel (725, 908)
on 419. With original slots enabled the nine-record scan at $00:DB02
reuses $10D8. At 420, $01:8E3B writes the captured enemy's integer
position, leaving the crystal at (720.25, 896.0625).

- Formation still probes the floor. $01:8E98 calls $08:CD5E using the
  16 by 21 half-extents at $06:B69C. $08:CDE2 looks four pixels below
  the foot, center before edges. At 421, $08:D242 places the crystal
  at Y 890.0625 over floor 912. The captive stays at Y 896. The integer
  follow write at $01:8FA0 belongs to free vertical motion.
- Solid contact starts after formation at 438. At 439, $01:8F77 uses
  inclusive overlap ($08:D865) and the shallow push at $08:CC7F.
  X at pixel (732, 857) moves up one pixel to Y 856.57421875, retaining
  VY -147 in engine units and contact $C4. The standing rectangle has
  center offset -1 and radii (6, 14). Dash uses +5 and (6, 8).
- At 440 jump release branches from $08:9868 to fall. $08:98DC reads
  the saved floor bit and $08:BA31 lands X despite the upward velocity.
  Walking resumes at VX 376. At 444 X is one pixel past the right edge.
  At 445 the dash controller tests Jump ($08:9CBE) before lost support
  ($08:9CCF). The jump begins without displacement at VX 0, VY -1363.

At sample 420 the owner enters state 06. $05:8EBA calls $05:8FD8,
which rejects a missing owner, a different actor ID or owner states
04 and 06. The detached shield switches to routine 04 and disappears
at 421. Letting the shield keep flying caused a spurious write of $80
to the frozen owner's +36 at 493. The original retains 0.

At 505 the previous camera Y is 647. The crystal at integer Y 890
fails the draw test at $00:D859 (relative Y 243, upper limit 240
exclusive). $01:8DD4 checks the previous draw flag at +0E and clears
the captive and the weapon on 506. The regression checks removal of
both actors through the end of the window.

The muted continuous tests run through 715 with and without original
object slots. Only the slot-enabled check requires exact crystal
subpixels. The [magnetic field](../../levels/native-level-animation.md#moth-magnetic-field)
also runs during this window. This is partial scene coverage.
