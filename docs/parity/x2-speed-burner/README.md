# X2 Speed Burner

The optional X2 asset package registers `speed_burner` with ordinary fireball
and charged burning-dash controllers. This is a functional source-based port;
full original-game frame parity is not established. The broader goal remains
active, including the fidelity items listed below.

## Reviewed native code

The supported X2 USA ROM has SHA1
`637079014421563283CDED6AEAA0604597B2E33C`. The extractor receipts retain bounded
bytes, animation scripts, OAM, upload inheritance, palettes and their addresses.

- Actor0E and its underwater alias23 dispatch to `02:ADB5`. Actor17 dispatches
  to `02:B04C`. The ordinary fireball moves0500 subpixels per update and grows
  its hitbox with the launch script before entering the looping full-size image.
- Material sampled24 pixels below controls ground-flame allocation every fourth
  source frame. The child has its own falling/rolling/extinguishing controller,
  timer3C, initial speed0100 and rolling speed0200. Hits select the fireball's
  native impact script; a hit ground child retires directly.
- Player actions5C/5E (`08:AC7E..ADAB`) own charged movement. Ground/air runs
  start with counters 48/24 and allow 49/25 horizontal steps at $0475
  subpixels when uninterrupted. Both `08:ACEA` and `08:AD4C` call C610
  before decrementing +52, so the underflow update moves too. The stored
  vertical speed retains its low byte with high byte FF, but the movement
  helper `00:D9E3` integrates X only.
- On entry discard the previous dash startup counter. The final moving step
  keeps image $38. The action request at `08:C664` changes only +02/+03.
  The first recovery visit owns the next image.
- The charged aura sets +30 via `02:B06D` or `02:B078`. The player folds it
  into +8A at `08:943C` for the actor contact gate at `08:D752`. The
  flame's alternating damage check is independent. Immersion at `02:B0FB`
  clears protection for the rest of the dash. The engine restricts this to
  incoming enemy contacts and keeps terrain damage separate.
- In the Moth burner capture the airborne run moves through update 366
  (X 511.4921875, Y 825.234375, timer $FF). `08:BA79` requests $56
  recovery. With forward held, update 367 clears both velocities without
  displacement, retaining speed $0475 in +5C. Update 368 resumes falling
  with XSharp VX 1141 and VY 64 subpixels. The continuous packaged
  [Moth checks](../../levels/native-level-animation.md#x2-moth-movement-after-ready)
  cover this transition and the subsequent weapon switches.
- Ground jump admission precedes support loss. Facing-wall and opposite-input
  gates end the run. Fresh jump in the airborne action emits an effect in the
  original; it does not grant a second jump.
- The charged aura follows player integer XY, uses sprite26's independent image
  clock, alternates contact admission, and selects player palettes110/28/2A.
  The ordinary sprite is25. Their animation resources must be selected before
  the runtime animation instances are created, not merely when the actor spawns.
- Base/additional energy costs are0100/0200. The shared native armor discounts
  apply separately. The [contact controls](../cloud-reviews/x2-weapon-recontact.md)
  distinguish ordinary dry $0E, charged $17 and submerged ordinary $23.
  Without a native receiver row the corresponding base amounts are 2, 4 and 1.
- Source audio commands38/39/3A are ordinary fire, underwater vapor and charged
  dash. Their names and matching manifest names regenerate from the AudioExtractor
  catalog and are recorded in `docs/native-audio-renames.json`.

## Regeneration and host separation

Use three absent or empty output directories:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --player-weapon x2-speed-burner --output <ordinary-output>
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --player-weapon x2-speed-burner-aura --output <aura-output>
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --player-weapon x2-water-vapor --output <vapor-output>
```

Copy the named PNG/JSON pairs into `XSharp.Assets.X2/Weapons` and their generated
animation data into `XSharpShared/Engine/Players/X2`. The retained extraction
receipts are `extractor-source.json`, `aura-extractor-source.json` and
`water-vapor-extractor-source.json`. The ordinary generated data also includes
the native eight-row submerged velocity/priority orbit. Runtime
uses the optional resource assembly, with no ROM access. Geometry, palettes and
native logic are independent of rendering, audio and an executable host.

The host adapter supplies input, terrain probes, allocation, precached sprites,
sounds and native damage admission. It clears the outgoing shooting pose when
entering the burning dash, advances the dash animation, and restores movement on
exit instead of leaving a permanent horizontal slide.

## Validation and remaining fidelity work

Thirty-two focused controller cases cover both directions, animation/hitbox
growth, ground allocation, water conversion, impact/retirement, ground-child
contacts, charged duration/X-only motion, exit gates, alternating aura contact,
palette changes and binary continuation. Extractor tests export both packets
twice and compare every output byte, including raw graphics and recovered code.
The full engine suite passes6,588 cases with34 existing skips, and the extractor
suite passes90 cases with the supported local ROM.

Muted hidden D3D9 validation fires both modes through real input/energy handling,
checks real terrain/enemy contacts, charged atlas binding and player animation,
finite movement,20-update live-trail full-state/BK2 continuation,
20-update wet full-state/BK2 continuation,
80-update charged full-state and80-update charged XSharp BK2 continuation, and
unchanged asset-cache counts. These are host consistency checks, not comparisons
against an original-game movie. `host-validation.json` records results for each
allocation mode. The retained host screenshots were inspected directly.

Small-pool actor06 is bound through directory `80:F9EA`, trampoline `80:FA1E`
and entry `02:AAA4`. Entry04, rather than06, owns `01:84E7` and sprite48.
The dry actor06 trail now uses the already resident sprite25's static frame4/5,
five ordered source RNG draws, acceleration branch,32-update lifetime and
odd-frame drawing. Allocation uses the optional shared12-slot small pool and
retains recycled fractions. Children sample parent integer XY before parent
motion. No additional atlas or first-use asset load is needed.

`native-trails.json` retains five original actors and154 consecutive actor
updates captured from the pinned ROM in BSNES. A device-independent test feeds
each actor's five observed RNG results into the C# controller and checks exact
XY, VX/VY, timer and image on every captured update. It does not prove whole-game
RNG ordering, host scheduling or PPU equivalence. The prepared-state capture only
sets selection10 and owned/full energy at1FC8, then fires through normal input;
it never moves X or changes the stage, camera or palettes. Regenerate with:

```powershell
python tools/parity/capture_speed_burner_trail.py --state <prepared-X2-BSNES-state> --output <empty-output>
```

The tool launches muted/unthrottled on a private desktop, preserves the ROM,
source state and user configuration, and rejects missing/fewer RNG observations.
Each row is admitted by an execution hook at the actor entry, with independent
video-frame and core-lag markers. A frame with no actor execution is not fed to
the controller comparison merely because video advanced. Multiple actor entries
in one video frame are rejected instead of silently dropping intermediate work.
Core library hashes and timing settings accompany the trace. See
[the optional native timing policy](../../development/native-precision-policy.md).

## Submerged plumes and independent vapor

Submerged small06 variants80/81 (`02:AB37..AC07`) start on opposite phases of
the cyclic velocity/priority table06:B5A7, retain launch image6, follow their
weapon's integer horizontal displacement and retire when the owner disappears
or their previous draw was out of bounds. The source allocation order is upper
then lower. They emit independent large31 vapor every fourth source frame.

The large31 directory80:F653 reaches01:F177 through80:F7CC. Its expanding path
has one non-drawing initializer followed by24 acceleration/animation updates;
the compact path has7 movement updates. Each checks the old marker before
advancing again. It has no emitter dependency, collision, sound or random draw.
The host effect declares its own art precache so other emitters can reuse it.

Sprite17 uses compressed graphics0A from1A:CE80,4096 decoded bytes. The global
load record86:F8B3 installs it at VRAM6800, mapping resource tiles0..127 onto
OBJ indices128..255. Stage initialization00:9F03 requests palette1C at base20,
loading colors05:B220 into OBJ2. These are the previously reviewed shared
resources in `docs/enemies/projectile-review.md` and the Cannon Driver ambient
study. The exporter records the compressed bank independently of raw frame DMA
and validates all32 assemblies; runtime has no enemy-module or ROM dependency.

The charged aura requests large31 directly on even source frames. Its two
coordinate RNG draws occur only after successful allocation (`02:B148..B191`);
it does not allocate small06. The host preserves that ordering. Optional native
pool limits are12 small slots at0B48 and40 large slots at1818, shared through the
existing pool controller. Ordinary engine mode does not impose these limits.

`native-water.json` retains60 admitted plume updates and400 records from16 vapor
actors. Tests compare exact XY, VX/VY and image, plus plume queue and cadence.
The reference sets the native waterline at1F40 to1 before each video frame,
alongside ownership/selection, to isolate underwater controllers in a prepared
scene. It does not move X, change the stage, or inject graphics/palettes. This
is conditional source evidence rather than a natural-water-stage route:

```powershell
python tools/parity/capture_speed_burner_water.py --state <prepared-X2-BSNES-state> --output <empty-output>
```

Hosted water checks install a conditional water collision fixture around the
player's movement/probe region in the private loaded level. This changes no
level asset files. The fixture is reapplied before ticks after snapshot/movie
restores; these checks do not establish persistence of arbitrary map-definition
edits. They verify both plumes, image6 retention, independent vapor, correct
atlas, the hidden root's damage column, charged tile-water inhibition,
scattering, finite lifetime and 20-update continuation. Native-slot mode also fills the large pool and confirms that a
failed scatter allocation leaves RNG unchanged. Audio stays muted and cache
counts remain unchanged across all dry/wet checks.

## Outstanding native details

- Native cadence tests read the low-byte counter09CC, separately from the video
  frame number. The hosted adapters currently use `Engine.FrameCounter`.
  Original movie parity also needs the correct source-counter phase and its
  load/menu scheduling, not just equal durations or matching RNG call counts.
- The host uses the shared terrain collider and authored muzzle, rather than
  every native terrain probe/player gun pose. Native global waterline/0A48
  conditions are not represented by the material0D/0E adapter alone.
- Charged exit currently maps native recovery onto existing POST_DASH/FALL
  states. The complete action56 recovery, airborne jump dust, weapon scheduling
  and controller-only original-game comparisons remain open.

## Weapon records

In original-slot mode the fireball, ground flames and charged aura compete
with Strike Chain, Spin Wheel and Crystal Hunter for nine X2 weapon records.
`$08:B711` calls the first-free allocator at `$00:DB02` before spending energy.
Fireball placement at `$02:AE1A` uses `$01:892B`. During a dash, the player
finishes motion before this placement, and the requested firing pose selects
the startup or running offset. Each ground flame requests a separate weapon
record at `$02:AF8E` and copies only integer coordinates at `$02:B00D`. If the
table is full the parent keeps moving and the missed flame is discarded.
The charged aura follows the player's integer coordinates at `$02:B10C`
while retaining its own two fractional bytes through the final hidden update.
`X2SpecialWeaponSlotTests` covers exhaustion, independent child lifetime,
dash muzzle positions, aura tracking and reuse across weapon families.

## Moth recovery

The US X2 recording `Moth Stage (begin with burner).bk2` runs from
sample 0 to 797. XSharp checks movement, floor contact, controller
state, charge and aura retirement in both object allocation modes.
All velocities below are signed screen units of 1/256 pixel per update.

- At 715 X is at (1016 + 152/256, 591 + 203/256). At 716 the
  opposite direction ends $5E on ground. $08:AD26..AD4B dispatches
  through $08:BA79 and $08:BA72 to $08:C664. This requests $20.00
  without displacement. VX +1141, VY +237 and +5C = 1141 survive.
- $08:9D85 resets +5C to 376 via $08:C669. $08:9DBB checks a new
  jump before applying the direction. $08:B9C8 and $08:BA14 take
  the +55 = $10 dash branch. At 717 VX is zero, VY is -1363 and
  +5C is 885. At 718 $08:9832 and $08:BEB3 apply left and gravity.
  VX is -885 and VY is -1299. The direct grounded burn jump via
  $08:ACAB and $08:C3BF shares the impulse. Separate tests exercise
  this second route in both directions.
- At 771 X reaches (895 + 153/256, 655 + 169/256) at VY +1472.
  Landing runs at 772..774, idle is requested at 775 and velocity
  is zero from 776 through 797.
- The charged aura ($17 at $10D8) enters routine $0A at 366 and
  716 via $02:B0B9. It is hidden and harmless. $08:BBD7 still
  observes ownership on the next player pass. $02:B102 releases
  $0A0D and $0A55 during the weapon pass at 367 and 717. The
  charge counter/phase reads 187/0 at 717 and 0/2 at 718.

The capture does not establish complete visual or scene parity.

The normal projectile uses the [shared X2 launch calculation](../x2-strike-chain/README.md#airborne-shot-placement-and-the-shared-x2-buster-records)
for jump and fall as well as dash. The charged rush has its own movement
controller and does not use the normal projectile's muzzle offsets.

Testing commands and startup environment options are in
[player-weapon-testing.md](../../player-weapon-testing.md).
