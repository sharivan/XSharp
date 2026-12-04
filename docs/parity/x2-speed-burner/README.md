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
  have48/24 movement updates at0475 subpixels. The stored vertical speed retains
  its low byte with high byteFF, but the movement helper `00:D9E3` integrates X
  only. Integrating that stored Y speed caused a different trajectory.
- Ground jump admission precedes support loss. Facing-wall and opposite-input
  gates end the run. Fresh jump in the airborne action emits an effect in the
  original; it does not grant a second jump.
- The charged aura follows player integer XY, uses sprite26's independent image
  clock, alternates contact admission, and selects player palettes110/28/2A.
  The ordinary sprite is25. Their animation resources must be selected before
  the runtime animation instances are created, not merely when the actor spawns.
- Base/additional energy costs are0100/0200. The shared native armor discounts
  apply separately. Native receiver damage columns are0E/17; authored targets
  without a source resistance row use the adapter's2/4 base damage.
- Source audio commands38/39/3A are ordinary fire, underwater vapor and charged
  dash. Their names and matching manifest names regenerate from the AudioExtractor
  catalog and are recorded in `docs/native-audio-renames.json`.

## Regeneration and host separation

Use two absent or empty output directories:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --player-weapon x2-speed-burner --output <ordinary-output>
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --player-weapon x2-speed-burner-aura --output <aura-output>
```

Copy the named PNG/JSON pairs into `XSharp.Assets.X2/Weapons` and their generated
animation data into `XSharpShared/Engine/Players/X2`. The retained extraction
receipts are `extractor-source.json` and `aura-extractor-source.json`. Runtime
uses the optional resource assembly, with no ROM access. Geometry, palettes and
native logic are independent of rendering, audio and an executable host.

The host adapter supplies input, terrain probes, allocation, precached sprites,
sounds and native damage admission. It clears the outgoing shooting pose when
entering the burning dash, advances the dash animation, and restores movement on
exit instead of leaving a permanent horizontal slide.

## Validation and remaining fidelity work

Twenty-two focused controller cases cover both directions, animation/hitbox
growth, ground allocation, water conversion, impact/retirement, ground-child
contacts, charged duration/X-only motion, exit gates, alternating aura contact,
palette changes and binary continuation. Extractor tests export both packets
twice and compare every output byte, including raw graphics and recovered code.
The full engine suite passes6,578 cases with34 existing skips, and the extractor
suite passes89 cases with the supported local ROM.

Muted hidden D3D9 validation fires both modes through real input/energy handling,
checks real terrain/enemy contacts, charged atlas binding and player animation,
finite movement,20-update live-trail full-state/BK2 continuation,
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

Outstanding native details:

- Submerged actor06 variants80/81 use `02:AB37..AC07`, a cyclic velocity/priority
  table at06:B5A7, parent following, and independent large actor31 bubble requests.
  These plumes and bubbles are not integrated yet. The charged aura requests
  large actor31 directly on even source frames, with two random coordinate draws
  after successful allocation (`02:B148..B191`); it does not allocate small06.
  The portable controllers retain distinct water-plume/bubble requests. Runtime
  RNG is consequently not yet comparable to the original for those missing actors.
- The host uses the shared terrain collider and authored muzzle, rather than
  every native terrain probe/player gun pose. Native global waterline/0A48
  conditions are not represented by the material0D/0E adapter alone.
- Charged exit currently maps native recovery onto existing POST_DASH/FALL
  states. The source's complete action56 recovery, airborne jump dust, exact
  source slot/fraction reuse and controller-only original-game comparisons remain
  open. The optional source-slot smoke verifies admission, not total scheduling
  or allocation equivalence with the original.

Testing commands and startup environment options are in
[player-weapon-testing.md](../../player-weapon-testing.md).
