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
- Air dash/upward dash/double air dash and their source input/state rules.
- Arm upgrades, X3 basic buster review, cross/combined shots and chip Hyper Charge.
- Neon Jump: source-backed charge-shot state reset and same-frame jump handling.
- X2 Giga Crush energy/weapon and X3 timed barrier, recovery and chip effects.
- Blue/pink capsule controller integration and campaign chip restrictions.
- Original-game traces of each ability and mixed-loadout regression coverage.

The first equipment/configuration milestone does not constitute complete native
armor behavior or visual/frame parity.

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
