# Player armor implementation

Equipment is session data; it does not require a renderer, an audio device, a
campaign or a ROM at runtime. `ArmorLoadout` has four independently sourced slots
(`Helmet`, `Body`, `Arms`, `Legs`). `ArmorPartEquipment` identifies X1, X2 or X3
and an optional `Enhanced` flag. Only X3 parts accept that flag. It records a chip
separately from the normal part; owning a blue-capsule part does not imply a chip.

## Initial equipment and live configuration

Both the Penguin demo and LevelSandbox accept these startup bindings, including
through Visual Studio launch-profile `environmentVariables`:

```json
{
  "XSHARP_PLAYER": "x1",
  "XSHARP_ARMOR_HELMET": "x1",
  "XSHARP_ARMOR_BODY": "x3:enhanced",
  "XSHARP_ARMOR_ARMS": "x2",
  "XSHARP_ARMOR_LEGS": "x3"
}
```

Each slot accepts `none`, `x1`, `x2`, `x3` or `x3:enhanced`. Equipment is not
automatically granted by selecting a player family. Native X1 requires any
equipped boots for dash; X2, X3 and the default custom player retain ground dash.

A player-profile JSON asset may contain `initialArmor`:

```json
"initialArmor": { "helmet": "x1", "body": "x3:enhanced", "legs": "x2" }
```

Unspecified slots in that object start empty. This belongs alongside the existing
player-profile fields, rather than being a standalone profile file. Runtime C#:

```csharp
engine.EquipArmor(ArmorParts.Legs, new ArmorPartEquipment(OriginalGame.X2));
engine.EquipArmor(ArmorParts.Body, new ArmorPartEquipment(OriginalGame.X3));
engine.TryEnhanceArmor(ArmorParts.Body);
```

`TryEnhanceArmor` requires the corresponding X3 part and refuses duplicate chips.
Direct equipment configuration deliberately permits any combination of X3 chips;
campaign capsule acquisition restrictions are a separate game-manager policy.

Open the console with backtick and enter:

```text
sv_cheats 1
player_armor_helmet x1
player_armor_body x3:enhanced
player_armor_arms x2
player_armor_legs x3
player_armor_legs none
```

Query a convar without an argument to inspect its current slot. These changes
use the existing simulation-command recording/authorization path; unrecorded
changes during demo playback are rejected. Removing cheat authorization resets
cheat convars according to the console's existing policy.

## Environment/convar association

The console previously had no generic environment binding. `ConVar.EnvironmentVariable`
now declares an explicit association; the trusted host calls
`Console.ApplyEnvironment()` after profile/host configuration and before entity
and level initialization. Values are passed as data directly to convar validation,
never parsed as commands. Invalid overrides warn once on import and retain the
previous value. Read-only convars cannot be overwritten. Startup equipment may
initialize cheat-protected convars without enabling gameplay cheats.

Engine convars have `XSHARP_CVAR_<UPPERCASE_NAME>` bindings, except read-only
values and the armor convars, which use the explicit names above. Examples:
`XSHARP_CVAR_SND_MUTE=1` and `XSHARP_CVAR_VOLUME=0.5`. Core console registries may
opt individual variables in; they do not enumerate or import arbitrary process
environment variables. Existing `XSHARP_PLAYER`, `XSHARP_BUSTER`, physics and menu
selectors retain their existing startup hooks. Order is player environment
selection, host/profile configuration, then convar environment overrides.
Saved-state loading does not reimport the environment.

## Compatibility and source receipts

Session snapshots keep the legacy `Armor` mask. An optional `ArmorEquipment`
object stores mixed origins and chip flags. Old snapshots with only the mask
resolve parts against the configured armor/player family. Existing assignment to
`SessionContext.Armor` resets source overrides; `TryGrantArmor` preserves an
existing mixed loadout. `PlayerProfile.Armor` is computed, preserving the binary
field layout of previously serialized player profiles.

`ArmorProfile` remains the common custom policy, with three game-specific
descendants. Legacy percentage assets continue working. Native profile assets
may select `base: x1/x2/x3`; an explicit `bodyDamagePercent` selects custom
percentage mitigation. An explicitly equipped native body uses its source rule.

Review receipts: [original code ranges](../parity/player-armor-source.json).
Regenerate or verify them with:

```text
python tools/parity/extract_armor_source.py --rom-dir XSharp/Assets/ROMs
python tools/parity/extract_armor_source.py --rom-dir XSharp/Assets/ROMs --check
```

The initial damage rules differ: X1 halves and rounds up; X2 subtracts one with
a minimum of one, then subtracts another if the intermediate result is at least
five; X3 halves and rounds down with a minimum of one. Native code additionally
manages X2 Giga Crush energy and the X3 barrier/chip state. Those stateful effects
are **not implemented by the initial-hit damage rules**.

## Remaining armor milestone work

- Native armor visuals and independently composed part overlays.
- Helmet abilities and terrain-breaking interactions.
- X3 horizontal/upward/double air dash and its source input/state rules; native
  direction-double-tap admission/continuation. X2 button-started air dash is implemented below.
- Arm upgrades, X3 basic buster review, cross/combined shots and chip Hyper Charge.
- Neon Jump: source-backed charge-shot state reset and same-frame jump handling.
- X2 Giga Crush energy/weapon and X3 timed barrier, recovery and chip effects.
- Blue/pink capsule controller integration and campaign chip restrictions.
- Original-game traces of each ability and mixed-loadout regression coverage.

The first equipment/configuration milestone does not constitute complete native
armor behavior or visual/frame parity.

## X2 airborne dash

Equipped X2 boots now select a device-free `ArmorAirDashControl`, independently
of the base player family. The same controller runs with custom, X1, X2 and X3
player profiles. X1 boots do not grant an air dash; X3 boots still require their
separate upward/chip controller integration and are not silently treated as X2.

The native gate compares stored air speed against `0375`, so an ordinary dash
jump already uses X2's air-dash opportunity. The airborne dispatcher runs at
`$08:9D04`, selected by state `54` in the table at `$08:9634`. Each admitted dash
update moves exactly `0375/256` pixels horizontally. It initializes its timer to
`10`, moves before decrementing, and requests state `56` on signed underflow:
17 movement updates with the button held. Releasing Dash, pressing the opposite
horizontal direction, or consuming side contact requests recovery without a
movement update. The native double-tap branch is recorded but is not enabled by
this button-started adapter.

Writing `FF` to player byte `+1D` preserves the previous low byte at `+1C`.
Therefore the horizontal dash retains a nonzero stored Y velocity while its Y
displacement stays zero. This distinction matters to state/movie comparisons.
Recovery `$08:9DD2` clears both velocities, then permits seven vertical gravity
updates before requesting ordinary falling on update eight without displacement.
Horizontal input can end that recovery early. Visuals currently use the existing
precached dash/fall projection; native armor overlays and OAM remain pending.

Transient controller state is saved in the optional `xsharp-player-armor:v1`
extension using raw fixed-point scalars. New Player fields are excluded from the
legacy entity serializer. Loading an older snapshot clears this controller;
respawn, damage, capture and vehicle control also discard the airborne dash.
An initially equipped boots sound bank is prepared during level precache.
Playback requests only cached audio and can use the already cached legacy dash
clip when the optional native bank is unavailable.

The reference fixture is `XSharp.Tests/Fixtures/Armor/x2-air-dash.csv`, with its
ROM/state/script/fixture hashes in the adjacent source receipt. Three windows
contain 63 accepted native updates covering full dash, early release, attempted
reuse, and recovery. They match the controller's requested position, stored
velocity, state/substate and timer exactly. This proves these isolated motion
windows, not an entire level, native armor graphics, or every terrain contact.
Hosted tests additionally exercise the real Player input/physics path and an
in-flight raw-scalar snapshot restore.

Reproduce the controlled experiment with the existing private muted capture host:

```text
python tools/parity/capture_pause_menu.py --rom XSharp/Assets/ROMs/BestGame.mmx --bizhawk "C:/Program Files/BizHawk/EmuHawk.exe" --output <empty-directory> --state <naturally-initialized-native-state> --wait-frames 0 --probe-armor-dash
```

The probe writes only equipment flags, then uses ordinary controller inputs.
It rejects a setup that does not actually admit a jump/air dash. X3 diagnostic
captures made from a previous intro state did not admit the preparation jump;
they are **not** used as airborne-motion proof or committed as parity fixtures.

## Initial milestone validation

- Original-ROM receipt extraction and `--check` pass against the three pinned revisions.
- Console environment-binding coverage includes explicit opt-in, command-text
  injection avoidance, read-only protection and transactional setter rollback.
- Equipment coverage includes mixed slot origins/chips, the X1 actual input
  gate (including forced presses and noclip), legacy and reordered JSON saves,
  player-profile asset composition and rejected-bundle atomicity.
- A complete engine test run passed 4,197 cases, skipped 34 and failed 31.
  Rebuilding and running the pre-change `master` yielded 4,170 passes, 34 skips
  and the **same 31 failing cases**. The failure names were compared from both
  logs. These existing enemy/resource-fixture failures remain outside this
  equipment milestone; this is not a claim of a completely green suite.
- Music-pause envelope tests independently confirm the existing stage-music-only
  gain behavior; this milestone does not change the pause mix.
