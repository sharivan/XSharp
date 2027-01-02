# Testing player weapons

In Visual Studio, select **XSharp.LevelSandbox** and the **All Weapons (X1-X3)**
launch profile. It starts in X1 Intro with the X1 arm upgrade, every registered
special weapon and Boomerang Cutter selected. Use F8 to change stages.

LevelSandbox mounts all three packages. Pause and press R, then choose Weapons.
The list includes work in progress. Select Buster to switch back. To start
with all registered special weapons and Boomerang Cutter selected, set these variables
in the launch profile.

```ini
XSHARP_WEAPONS=all
XSHARP_WEAPON=boomerang_cutter
```

| Game | Registered weapon IDs |
| --- | --- |
| X1 | `shotgun_ice`, `boomerang_cutter`, `rolling_shield`, `chameleon_sting`, `homing_torpedo`, `electric_spark`, `storm_tornado`, `fire_wave` |
| X2 | `crystal_hunter`, `bubble_splash`, `spin_wheel`, `strike_chain`, `speed_burner`, `silk_shot`, `magnet_mine`, `sonic_slicer` |
| X3 | `tornado_fang`, `frost_shield`, `gravity_well`, `triad_thunder`, `spinning_blade`, `parasitic_bomb`, `acid_burst`, `ray_splasher` |

Each game has eight selectable Maverick weapons with ordinary and charged
actions. The [launch tests](../XSharp.Tests/NativeSpecialWeaponLaunchTests.cs)
exercise the four additional X1 weapons and three additional X2 weapons.
To try Magnet Mine, select `magnet_mine`. Equip the X2 arm upgrade for
the native charged launch. To try the [double buster](parity/cloud-reviews/prioridades-2027-01-02.md#item-34--buster-duplo-de-x2),
keep the X2 arms, select Buster, charge both shots, release and press Shot again.
For the measured X2 contact rules, see the [penetration tests](parity/cloud-reviews/prioridades-2027-01-02.md#item-32--penetração-das-armas-em-x2).

For [Bubble Splash](parity/x2-bubble-splash/README.md), use these settings.

```ini
XSHARP_PLAYER=x2
XSHARP_ARMOR_ARMS=x2
XSHARP_WEAPONS=x2
XSHARP_WEAPON=bubble_splash
```

Hold Shot to fire a stream. With the arm upgrade, keep holding past full
charge and release to deploy the orbiting shield. Check the ammo meter as
the shield replaces bubbles. Try jumping underwater with the shield active.
A teleport should clear the shield without an extra ammo debit. Ordinary
bubbles already in flight are independent of the shield.

For [Ray Splasher](parity/x3-ray-splasher/README.md), set `XSHARP_PLAYER=x3`,
`XSHARP_ARMOR_ARMS=x3`, `XSHARP_WEAPONS=x3` and `XSHARP_WEAPON=ray_splasher`.
Tap Shot for the seven-ray burst. Turn during the burst to change the
direction of subsequent rays. Hold Shot until fully charged and release
on the ground or during a jump. The orb rises, stops and fires radially.

For [Acid Burst](parity/x3-acid-burst/README.md), use the following settings.

```ini
XSHARP_PLAYER=x3
XSHARP_ARMOR_ARMS=x3
XSHARP_WEAPONS=acid_burst
XSHARP_WEAPON=acid_burst
```

On dry ground, press Down and Shot together to see the floor splash and
four fragments. Charge and release to launch two bouncing shots. Underwater
the same release produces bubbles at the muzzle. Use the original F8 row
to test a stage independently of the weapons unlocked at startup.

Set `XSHARP_ARMOR_ARMS=x1` to test the charged Cutter.
For Chameleon Sting, equip the arm upgrade and select `chameleon_sting`.
Turn off God Mode and NoClip to test the protection. A normal shot splits
into three rays. Hold Shot until fully charged, release and watch the cloak
change blink cadence twice before it expires.
See [Chameleon Sting mechanics](development/player-weapons.md#chameleon-sting).

For Rolling Shield, select `rolling_shield` with the same arm upgrade.
See [shield behavior and limitations](development/player-weapons.md#rolling-shield).
See [Cutter timing and validation](parity/x1-boomerang-cutter/README.md).


Open the developer console with the backtick key (`). Sandbox enables cheats by
default; Demo starts with cheats disabled. Listing/selecting already owned
weapons does not need cheats. Grants and `weapon_energy` require `sv_cheats 1`;
use `weapon_list` to inspect energy without cheats.

```text
weapon_list
sv_cheats 1
weapon_give all
weapon_select buster
```

`weapon_list` is the authoritative list of **registered firing controllers** in
the current application. It includes each ID, ownership, selection and energy.
Native pause-menu names alone are not implementations. `weapon_give all` grants
and fully refills only registered weapons; it does not select one or bypass its
equipment requirements. You can also grant one ID:

```text
weapon_give spin_wheel
weapon_select spin_wheel
weapon_energy spin_wheel
weapon_energy spin_wheel 28
weapon_select buster
```

`weapon_energy` uses displayed points, including fractions, rather than raw
resource units. Giving a weapon again refills it. Unknown IDs are rejected;
there is no entity/asset creation or first-use asset loading in these commands.

## Current controllers and prerequisites

| ID | Required equipment |
| --- | --- |
| `spin_wheel` | Optional X2 asset package. Ordinary shot needs no armor; charging needs an arm upgrade (use X2 arms for the native loadout). |
| `strike_chain` | Optional X2 asset package. Ordinary hook needs no armor; hold/release with an arm upgrade for the longer charged chain. |
| `speed_burner` | Optional X2 asset package. Ordinary fireball needs no armor; charge with an arm upgrade for the ground/air burning dash. |
| `crystal_hunter` | Optional X2 asset package. Ordinary shots crystallize suitable surviving enemies; charge with an arm upgrade for the transition/distortion and gameplay slowdown. The distortion supports Direct3D9, Direct3D11 and OpenGL. |
| `tornado_fang` | Optional X3 asset package. First drill, then split volley; charge/release with arms and hold Shot again to sustain the attached drill. Sustain repeats the native charged cost every64 updates. Detailed receiver/wall/breakable parity remains in progress. |
| `giga_crush` | Armor ability: X2 body. Starts empty; recharge by absorbing projectiles or explicitly set its test energy. |
| `item_tracer` | Armor ability: X2 helmet. |
| `hyper_charge` | Armor ability: X3 enhanced arms (`x3:enhanced`). |

For example, test Giga Crush with:

```text
sv_cheats 1
player_armor_body x2
armor_ability_list
armor_ability_energy giga_crush 28
armor_ability_select giga_crush
```

Then use the shot button. `armor_ability_list` reports equipped requirements and
resources separately from `weapon_list`. Removing the required part hides and
deselects its ability; re-equipping preserves its stored resource. Inventory
grants never equip armor, grant these abilities or refill their resources.

 The arm/helmet commands are `player_armor_arms` and
`player_armor_helmet`, accepting `x1`, `x2`, `x3`, `x3:enhanced` or `none` as
appropriate. Charged modes require the arm capability specified by the weapon; Spin Wheel
uses the shared special-weapon charge path with equipped arms.

Spin Wheel is registered as `spin_wheel` when the updated X2 resource assembly
is mounted. Its common and charged forms can be tested with:

```text
sv_cheats 1
player_armor_arms x2
weapon_give spin_wheel
weapon_select spin_wheel
weapon_energy spin_wheel 28
```

Tap shot for the ordinary wheel; hold through the full charge and release for
the eight-direction burst. A whole point of energy is required for admission.

Strike Chain uses the same commands with `strike_chain` in place of
`spin_wheel`. Hold shot to extend the ordinary chain; release to retract.
Hitting suitable terrain pulls X toward the hook, while health/ammo/life drops
can be retrieved on the return. Charge fully with upgraded arms for the longer
chain. Only one hook can be active; its nine animated links are separate effects.
`XSHARP_WEAPONS=spin_wheel,strike_chain,speed_burner,crystal_hunter` grants these four, or use
`XSHARP_WEAPONS=x2` for all currently registered X2 weapons.

To test Crystal Hunter, use `weapon_give crystal_hunter`,
`weapon_select crystal_hunter` and `weapon_energy crystal_hunter 28`. Hold up
while firing for the upward launch. A surviving accepted enemy hit creates a
solid crystal that can be broken with fast horizontal movement, including a dash.
Equip `player_armor_arms x2`, charge and release for the time effect. The transition
holds the player/camera and distorts foreground tiles for180 updates;
the subsequent240 admitted updates run at half rate. This deliberate timing
does not enable console-overload emulation. See
[source details and validation limits](parity/x2-crystal-hunter/README.md).

To test Speed Burner, use `weapon_give speed_burner` followed by
`weapon_select speed_burner`. With `player_armor_arms x2`, hold shot until charged
and release on the floor or in the air. The ordinary shot emits ground flames
over supported terrain. Charging adds two energy points to the one-point base
price before armor discounts. Water suppresses fire damage and emits two moving
plumes plus independent vapor; the charged aura emits scattered vapor instead
of visible fire. See [source and current limits](parity/x2-speed-burner/README.md).

See [native energy discounts](player-weapon-energy.md): X2/X3 helmets halve the
additional charge parcel; head+body also halve the base. Full armor is not
required. Spin Wheel's undiscounted charged emission costs3 points (1 base+2
additional), independently of an ordinary shot emitted on the initial press.

The same generic commands will work for subsequently registered weapons; no
weapon-specific console command is necessary.

## Startup environment

Both Demo and Sandbox accept:

| Variable | Meaning |
| --- | --- |
| `XSHARP_WEAPONS=all` | Grant/refill every registered special weapon. |
| `XSHARP_WEAPONS=spin_wheel` | Grant/refill named weapon IDs. Commas, semicolons or whitespace separate IDs. |
| `XSHARP_WEAPONS=x2` | Grant/refill registered X2 weapons, excluding armor abilities. `x1`, `x3` and mixed groups/lists are also supported. |
| `XSHARP_WEAPON=spin_wheel` | Select an owned weapon after registration/precache. It must be granted above or already owned. |
| `XSHARP_ARMOR_ABILITY=giga_crush` | Select an ability supplied by equipped armor. Does not refill its energy. Mutually exclusive with `XSHARP_WEAPON`. |
| `XSHARP_WEAPON=buster` | Start with the buster selected. |
| `XSHARP_PLAYER=x2` | Sandbox: select the X2 player bundle before loading. Demo currently chooses its X1 strict bundle in the host configuration. |
| `XSHARP_ARMOR_BODY=x2` | Equip the X2 body before loading. Other slots use `XSHARP_ARMOR_HELMET`, `_ARMS` and `_LEGS`. |

Startup configuration does not need live cheats enabled, matching the existing
equipment startup settings. It does not change Demo/Sandbox cheat defaults.
The request is applied once after content registration and resource preparation,
before gameplay. Map changes/respawns do not reapply it or refill spent energy.
Snapshots/demos retain the actual inventory through the game-manager state.
Invalid IDs/selections emit one warning and reject the whole request without a
partial grant. Unset variables preserve ordinary game progression.

Example from **cmd**, run at the repository root:

```bat
set "XSHARP_PLAYER=x2"
set "XSHARP_ARMOR_BODY=x2"
set "XSHARP_WEAPONS=all"
set "XSHARP_ARMOR_ABILITY=giga_crush"
dotnet run --project XSharp.LevelSandbox --no-launch-profile -- --game=X2 --stage=2
```

For Demo, use the same environment and:

```bat
dotnet run --project XSharpDemo --no-launch-profile
```

The inventory/selection variables work in both applications. Demo's existing
`PenguinDemoConfiguration.ConfigurePlayer` chooses the X1 strict player bundle
after generic profile environment import; the `XSHARP_PLAYER=x2` line in the
Sandbox example does not change that Demo host choice. Its explicit armor
environment imports occur later and can still supply the required X2/X3 parts.

These assignments affect the current terminal and child applications. Clear one
with e.g. `set "XSHARP_WEAPONS="`. `--no-launch-profile` avoids environment values
from a launch profile overriding the terminal's test setup. Any separately set
`XSHARP_PHYSICS`/`XSHARP_BUSTER` still overrides those fields of the player bundle.

In Visual Studio, put these entries in the chosen launch profile's
`environmentVariables` object instead. For example:

```json
{
  "XSHARP_PLAYER": "x2",
  "XSHARP_PHYSICS": "x2",
  "XSHARP_BUSTER": "x2",
  "XSHARP_ARMOR_BODY": "x2",
  "XSHARP_ARMOR_ARMS": "x2",
  "XSHARP_WEAPONS": "all",
  "XSHARP_WEAPON": "buster"
}
```

A specific list grants only its named IDs; for example:

```ini
XSHARP_WEAPONS=spin_wheel
XSHARP_WEAPON=spin_wheel
```

This is an additive startup grant, not a permanent allowlist: it does not remove
previously owned weapons or suppress abilities granted by equipped armor or the
player profile. It does not unlock unimplemented weapons. `all` spans every
registered content family, regardless of the current player or level profile.
Game groups filter by the registered weapon definition's source game. For
example, `XSHARP_WEAPONS=x2,x3` includes both groups and omits armor abilities.
Unknown IDs and explicit armor-ability IDs reject the whole grant request.

Native menus retain their fixed slots. Open the pause menu and press R
(right weapon switch), then choose Weapons for the scrolling cross-game list.
Move with Up/Down and confirm with Shot or Jump. An asterisk marks the active
weapon. With cheats enabled, a plus marks a weapon granted on selection.
Equipment actions still require their armor parts. Only registered content
from mounted packages can appear.

### Replace the inventory

### Player profile loadouts

A player JSON bundle loaded with `--player-profile-asset=Profiles/Custom/player.json`
can include these two optional fields alongside `initialArmor`:

```json
{
  "initialWeapons": ["x2", "frost_shield"],
  "initialWeapon": "spin_wheel"
}
```

The Sandbox resolves these names once after registering the controllers during
the first level precache. The example grants registered X2 weapons plus Frost
Shield and starts with Spin Wheel. Use `[]` for no ordinary weapons, or omit
the array to retain the starting inventory. Groups are `x1`, `x2`, `x3` and
`all`. The separate `weapons` field declares new definitions requiring host
controllers. Selecting a weapon never grants it.

`XSHARP_CVAR_PLAYER_WEAPONS` replaces the profile inventory and clears the
profile's selection request. `XSHARP_WEAPONS` adds to the resulting inventory.
An explicit startup selection overrides the profile choice. Unavailable IDs
produce a warning before the inventory or selection changes. Changing the map
does not reapply the loadout or refill energy.

### Console and environment

Query `player_weapons` to see the owned special weapon IDs. With cheats
enabled, use one of these alternatives to replace the set during play.

```text
set player_weapons all
set player_weapons x2
set player_weapons shotgun_ice,frost_shield
set player_weapons none
```

Retained weapons keep their ammo, newly added weapons start full, and removing
the equipped weapon selects Buster. Armor actions follow their equipped parts.
Disabling cheats prevents further console edits and keeps owned weapons.
The setting changes session ownership. Subsequent gameplay grants still work.

At startup `XSHARP_CVAR_PLAYER_WEAPONS` sets the inventory after content
registration. If also present, `XSHARP_WEAPONS` then adds and refills its
requested weapons. `XSHARP_WEAPON` selects from the resulting inventory.
Invalid IDs reject the request before any changes. Leave the replacement
variable unset to preserve the starting inventory.

Query `player_weapon` for the current selection. Use `set player_weapon spin_wheel`
or `set player_weapon buster` to switch without granting weapons or refilling
ammo. Selection does not require cheats. To start with the X2 inventory and
Spin Wheel selected in the Sandbox, set both variables:

```ini
XSHARP_CVAR_PLAYER_WEAPONS=x2
XSHARP_CVAR_PLAYER_WEAPON=spin_wheel
```

An explicit `XSHARP_WEAPON` or `XSHARP_ARMOR_ABILITY` takes precedence over
`XSHARP_CVAR_PLAYER_WEAPON`.

Full saves restore ownership, exact energy units and selection through the game
manager. If the selected weapon is no longer registered, the engine warns and
selects Buster. It preserves the missing weapon's energy in the session. This
covers inventory metadata only. A save containing live entities or assets from
an absent module can still require that module to load.

The existing armor, HP and sound convars retain their own environment
bindings. See [armor configuration](development/player-armors.md) and
[Spin Wheel implementation status](parity/x2-spin-wheel/README.md).

## Gameplay weapon-meter symbols

The meter below the energy segments now displays the selected weapon's native
symbol. Its source is the weapon definition's `SourceGame`, independently of
the current stage, player profile or pause-menu profile. X1/X2/X3 each carry
their own small `HUD/<game>/WeaponIcons.png` atlas and matching manifest in their
data-only asset assembly; displaying an icon does not mount another game or
initialize its pause menu. Symbols use the compact native gameplay glyphs,
captured through ordinary shoulder selection. Their12x11 lower-cap pixels fit
the meter without the larger16x16 equipment-menu frame or a scaling filter.

Weapon precache callbacks run once per registered ID per level load. When a
callback registers another controller, its callback runs in the next batch
before icon loading and sound bank discovery. Use `PrecacheEntityAssets<T>()`
to declare projectile and effect types without spawning them. Registration
persists across levels, so register each controller only once.

All registered weapon icons are loaded during level precache, before console
grants or weapon cycling can select them. Selection and state restoration only
look up prepared frames. A custom weapon can override its symbol with
`SpecialWeaponDefinition.HudIconAsset` or `"hudIconAsset": "HUD/Custom/drill.png"`
in its profile asset. The image must be packaged, at most64x64 pixels, and present
at level load. A custom weapon without a defined symbol keeps the legacy W
fallback; native weapons use their extracted glyphs when their updated game
package is mounted.

Regenerate the three tiny atlases from the retained gameplay HUD packets with:

```powershell
python tools/Export-WeaponHudIcons.py
```

The command requires no ROM, emulator, Pillow, graphics or audio device. Each
manifest retains the source ROM identity, core and source packet SHA256. The pixel
tests compare regenerated PNGs byte for byte, including all30 native symbols.
See [the original-game reference and recapture workflow](parity/weapon-hud-icons/README.md).
