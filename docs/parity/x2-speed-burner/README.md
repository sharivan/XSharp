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

Fourteen focused controller cases cover both directions, animation/hitbox
growth, ground allocation, water conversion, impact/retirement, ground-child
contacts, charged duration/X-only motion, exit gates, alternating aura contact,
palette changes and binary continuation. Extractor tests export both packets
twice and compare every output byte, including raw graphics and recovered code.

Muted hidden D3D9 validation fires both modes through real input/energy handling,
checks real terrain/enemy contacts, charged atlas binding and player animation,
finite movement,80-update full-state and80-update XSharp BK2 continuation, and
unchanged asset-cache counts. These are host consistency checks, not comparisons
against an original-game movie. `host-validation.json` records results for each
allocation mode. The retained host screenshots were inspected directly.

Outstanding native details:

- Small actor06 (`01:84E7..8538`) is not instantiated yet. Its source requests
  are preserved by the portable controllers: ordinary trail every fourth frame,
  two initial underwater children, and charged underwater emission on even
  frames. The source uses sprite48/selector11, a60-update lifetime, source RNG
  for upward speed0100..01FF and odd-frame drawing. Runtime RNG is consequently
  not yet comparable to the original for these missing children.
- This small sprite references common VRAM tiles2F/32/3F. Weapon graphics
  program4E (`06:980D`) uploads64 bytes2CFC60 to6280,64 bytes2CFCA0 to6380 and192
  bytes2B8000 to6420. Those uploads alone do not establish these shared tiles.
  The extractor does not fabricate a steam atlas from unrelated DMA.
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
