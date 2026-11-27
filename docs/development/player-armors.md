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
- Native direction-double-tap admission/continuation. X2/X3 button-started air
  dash and X3 enhanced-boots reuse are implemented below.
- Arm upgrades, cross/combined shots and chip Hyper Charge.
- X3 gun-pose subframes, upgraded-shot admission, projectile OAM/trails and optional
  native weapon-slot reuse. Basic projectile simulation is implemented below.
- Neon Jump: source-backed charge-shot state reset and same-frame jump handling.
- X2 Giga Crush energy/weapon and X3 timed barrier, recovery and chip effects.
- Blue/pink capsule controller integration and campaign chip restrictions.
- Original-game traces of each ability and mixed-loadout regression coverage.

The first equipment/configuration milestone does not constitute complete native
armor behavior or visual/frame parity.

## X2 airborne dash

Equipped X2 boots now select a device-free `ArmorAirDashControl`, independently
of the base player family. The same controller runs with custom, X1, X2 and X3
player profiles. X1 boots do not grant an air dash. X3 boots use the additional
upward/chip behavior described below.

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
It rejects a setup that does not actually admit a jump/air dash. The early X3
diagnostic attempts did not admit preparation Jump; those failed attempts are
not parity fixtures. The cause and corrected experiment are documented below.

## X3 boots and enhancement chip

The same source-independent equipment slot now admits X3 horizontal air dash,
Up + Dash and the enhanced boots' second use. The horizontal branch shares the
17-update displacement/retained-speed behavior. The upward branch at `$04:8C05`
uses a `20` timer (33 movement updates). It reads the **pre-animation** low flag
nibble at `+0F` through `$06:B346`. Sprite33/34 selector20 at `$3F:D248` has
durations `3,3,3,8,2,2,2` and flags `00,01,02,03,44,05,86`; the terminal entry
loops to itself. This produces 21 displacements of `0078/256` pixels, followed
by twelve of `0500/256` pixels. Horizontal position stays fixed while the stored
horizontal velocity is retained. The source animation clock, not rendering,
determines these speed changes and the two Common0A requests at flag44.

At `$04:A973`, an already latched `+5C=0375` rejects another ordinary air dash.
An X3 boots chip (`$1FD7` bit80) instead tests and clears `+C2` bit01 **before**
testing the facing-side obstruction. A rejected wall-facing request can therefore
consume that extra use. Ground/landing and the reviewed wall-support states
restore usage. Damage/capture/vehicle cancellation preserves a consumed budget;
respawn resets it. A dash jump also sets the `0375` latch, so using an air dash
after a dash jump consumes the chip opportunity rather than granting two more.
This flag is saved alongside the source game, upward mode and animation clock
in the optional armor-runtime extension. Older X2 extension payloads still load.

The X3 capture initially pressed Jump during native idle initialization `/00`.
`$04:82D0..82F7` initializes idle and returns without testing that fresh press.
Moving Jump to the already initialized idle update resolved the capture. CPU
execution hooks confirmed admission at `$04:C988` and `$04:A6FE`. Preparation
walks within the original scene using ordinary input; no player-coordinate,
collision, camera or palette changes are made. The X3 fixture records the
corrected experiment, including no boots, early release, attempted unenhanced
reuse, full upward dash and both enhanced reuse directions.

`x3-air-dash.csv` adds 249 original updates in nine admitted dash/recovery
windows, including one correctly rejected unenhanced repeat. The tests compare
requested position, stored velocity, native state/substate, dash timer, chip
budget and upward animation flags. Every compared update also round-trips the
controller state. Real Player tests cover X3 upward/chip behavior under all four
base player profiles and an in-flight raw-scalar snapshot. Ordinary motion
between the isolated dash windows is not claimed as complete X3 physics parity.
Armor graphics, effects and direction-double-tap admission remain pending.

## X3 basic buster simulation

`MegaManX3BusterProfile` now creates `NativeX3Buster` for normal, semi-charged
and fully charged shots, independently of the current stage's source game.
The core `X3BusterControl` implements the reviewed dispatchers at `$01:88D2`,
`$01:8974` and `$01:8FA2`. The prior generic animation-driven projectile is
still available to custom profiles; selecting a custom profile with X3 as its
sound/art source does not implicitly replace its configured motion policy.

The normal shot adds `0040/256` speed **before movement**, then clamps stored
speed to `0600/256`. Its saturated displacement is therefore `0640/256` while
the displayed stored speed remains `0600/256`. Semi-charge preparation follows
the player's integer X, retaining the weapon slot's fraction and initial Y.
Fully charged preparation follows both X and Y, using the gun-bearing image
table at `$39:9000/9064`. Its shorter two-entry preparation script is different
from X2's three-entry script. Full-charge flight initializes `0800/256` speed
and returns without displacement; semi-charge flight initializes `0600/256`
and moves in the same update. Offscreen bounds are X3's `+20/0140` horizontal
and `+20/0120` vertical unsigned tests, not X2's smaller vertical margin.

Projectile state and geometry use the extracted script durations/flags and
collision tables. Reflection and lethal/nonlethal contact select their own
native dispatch branches. Impact placement uses `$04:D781`'s half-inclusive-
overlap calculation. The host adapter bypasses ordinary world physics so native
displacement is not applied twice. Legacy enemies/bosses recognize the common
buster-kind identity for their existing receiving-damage policies. The profile
is retained by each spawned shot, and its entity/assets are explicitly declared
during level precache.

`tools/parity/extract_x3_buster.py` regenerates both the original-code receipt
and `X3BusterAnimationData.g.cs`; `--check` verifies them against the pinned USA
revision. It extracts data and records reviewed assembly spans, without claiming
to transpile arbitrary code. Reproduce with:

```text
python tools/parity/extract_x3_buster.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
python tools/parity/capture_pause_menu.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --bizhawk "C:/Program Files/BizHawk/EmuHawk.exe" --output <empty-directory> --state <naturally-initialized-native-state> --wait-frames 0 --probe-buster
```

The muted capture clears only armor/chip inventory before ordinary Shot input.
It samples the first eight weapon slots at `$10D8`, actual image field
`+17`, and the player's gun-bearing image at `$09EF`. The test fixture contains
**158 original states** across five projectile lifetimes in three charging
cases. Tests compare initial integer gun placement, position, dispatcher state,
velocity, animation countdown/flags/image/script and initialized collision
pointer. The full-shot initializer deliberately leaves velocity/animation from
the previous slot; those unwritten initial fields are excluded. Native image
comparison masks its high bit. The capture manifest retains the ROM revision,
input-state, generated Lua and CSV hashes.

This is **not complete X3 buster parity**. The adapter currently projects the
existing weapon sheet and representative gun-bearing images for the host's
movement states. Its walking/jump subframe pose clock, native OAM and full-shot
visual trail (`$01:9105`, effect34) still need integration. The optional native
pool's fractional-slot reuse and complete movement-state admission also
remain pending. The fixture proves the isolated idle-shot controller; it does
not prove an entire level, moving-player placement or contact against an
original-game enemy. Focused source-backed tests cover reflection/contact and
controller serialization; hosted tests cover factory/audio/identity and motion.
The milestone passes 106 focused engine tests (including the existing X2
buster and armor regressions), 18 capture-tool tests and both source-receipt
checks. Demo and Sandbox builds pass. This does not replace the broader suite's
baseline limitations recorded below.

## Native X3 charge input and dash lemon

`X3BusterChargeControl` translates the basic input dispatcher at
`$04:AB61..ACB7`, including the separate palette update at `$04:AF13`. The native
counter is **+57**; **+58 is the phase**, not the counter. First held input enters
phase02 with counter zero, then subsequent held updates increment the byte.
Counter `14` enters phase04 (semi charge) and `50` enters phase06 (full basic
charge). Thus a 20-update hold still releases without a semi charge, while 21
updates release one; an 80-update hold releases semi, while 81 releases full.
This avoids the old generic delay until the firing pose stopped. Built-in and
data-only X3 profiles now declare counter thresholds 20/80. Custom, X1 and X2
input behavior is retained.

The palette clock advances before the charged-shot-count/control/death gates.
Native +7D is the charged projectile count at `$0A55`: while nonzero, it freezes
charge dispatch and retains the counter, but does not stop palette updates.
The adapter uses the existing charged-shot ownership flag and admission gates;
native-release rejection clears charge without leaving a future phantom shot.
The basic full-charge phase survives byte-counter overflow, as the dispatcher
does not return to the lower phases when the counter wraps. Charge audio now
requests X3 Common02 at the native threshold and stops only its matching source
on release/cancellation; the visual charging effect suppresses its old X1 audio
path for this profile. Missing native audio falls back to the existing cached
charge clip, and cancellation stops only the matching native/fallback source.
Native palette timing is simulated independently of the
existing visual palette/effect projection.

The state uses an optional `xsharp-player-buster:v1` scalar extension. New saves
retain the charge counter, phase and palette clock without inserting serialized
fields into Player. Missing extensions clear the new controller for X3 and
preserve the serialized generic charge fields for Custom/X1/X2. The charging
effect also accepts level2 before resources/spawn and rejects invalid levels;
its initial requested level is preserved on spawn.

`x3-buster-charge.csv` retains 1,562 original updates: **957 basic-charge updates
are compared**, and 605 separately equipped-arm updates are retained for the
next upgraded-shot controller. Each basic update compares counter, phase and
palette state, checks projectile creation/classification, and round-trips its
scalar snapshot. Hosted Player input tests independently exercise the 20/21 and
80/81 release boundaries. The upgraded cases explicitly equip arm bit02; normal
cases clear it, and chips remain disabled. Original states are never forced into
an upgraded attack while the arm part is missing.

The reviewed dash-shot dispatcher `$01:8AE9` uses weapon06, which starts at
`0600/256` speed without acceleration. Its reflection initializes upward speed
`0300/256`, then subtracts gravity `0040/256` before each movement, unlike the
ordinary lemon's constant reflected vertical speed. The engine now preserves
the dash-shot identity for its configured damage/receiver policy and ownership
count. `x3-dash-buster.csv` compares 30 additional original flight/animation
updates, including initial placement through the native image lookup. Reflection
has source-backed controller coverage; the dash trace does not contain a live
enemy ricochet. Capture manifests retain raw/subset hashes, Lua hashes and the
initialized source-state fingerprints.

For the upcoming Neon Jump work, `$04:ADEB` classifies horizontal air-dash states
54/56 and upward states68/6A among the release branches that can enter `$04:A873`
(state4A) from an upgraded stored charge. This is a reviewed state-transition
lead, **not yet a verified explanation or implementation of Neon Jump**. The
same-frame Jump path and both upgraded projectile controllers still need to be
translated and captured with the matching arm/boots equipment present.

This milestone passes 126 focused engine tests, 19 capture-tool tests, both
source-receipt checks and Demo/Sandbox builds. The upgraded-arm capture rows are
research evidence; their presence does not imply implemented arm-upgrade parity.

## X3 upgraded-arm projectile controllers

The next simulation layer is implemented in `X3ArmOrbControl` and
`X3CrossShotControl`. These are reusable headless controllers; **Player input
and native presentation do not activate these arm upgrades yet**. The charge
continuation, firing poses and engine adapters remain required before treating
the equipped arms as a finished ability.

Weapon1D dispatches at `$01:C0E8`. Variant0 is the core; variants3,2,1 are
allocated in that order. The core starts at `0080/256` speed, initially adds
`0008/256`, then changes acceleration to `0040/256` when its 16-update timer
expires. Movement happens before clamping the stored speed at `0500/256`.
The orbiters use six-byte entries at `$06:BB37`: duration, render class, signed
X speed and signed Y speed. Their seed cursors are different, but the zero
duration sentinel loops each cursor to zero. Every update adds only the core's
**integer** X displacement, retaining each slot's fractions. The initial offsets
at BB22 are applied without a direction mirror. Orbiting pieces are damage
disabled. A nonlethal/reflected core hit detaches variants2/3 with signed
acceleration; variant1 drains its trail instead. The 30-update drain is retained
after the orbiters stop moving, rather than deleting them immediately.

`$01:C42F` tests a flying basic full charge (id03, routine02/06, state02) against
the core. It copies only that projectile's integer coordinates, retaining the
core's fractions, and displaces the consumed shot outside camera bounds. Sprite84
selector0 then supplies the fusion clock. Its nonzero flag emits five pieces,
once, at `$01:C49D`. Weapon1F/variant0 is the center; weapon20/variants4..1 are the
four rays. Signed acceleration, the velocity cap **before** acceleration, source
animation and the ten-update removal delay are implemented. Sprite58 supplies
the ray/orb scripts. Sprite84 has two reviewed selectors; following a guessed
third selector enters unrelated data and is deliberately excluded.

The fusion scan's end address `$1318` proves that X3's weapon slots span
`$10D8..12D8`: **nine 64-byte slots**. The first arm probe sampled only eight and
missed the center piece in slot8. The corrected probe captures all nine. Its
`x3-arm-orbs.csv` fixture retains 1,277 rows; tests compare **819 core/orbiter
states and 325 fused-shot states**, including fusion eligibility, position,
stored velocity, state/routine, flags, pattern/animation clocks and cleanup.
Core animation bytes are intentionally uninitialized until fusion/impact and
are excluded before that point. The native counter starts at 38 in this input
state; the center's periodic trail request is compared using that independent
seed. Snapshot tests also resume orbiters and fused shots without a device.

Reproduce with `--probe-buster-arms` on the existing private capture host. It
equips native arm bit02 before ordinary charging/second presses and clears the
chips. No player coordinate, camera, stage, collision or palette writes prepare
the scene. The capture manifest pins the source-state, generated Lua and raw CSV
hashes. The source extractor now retains the dispatchers, orbit tables, collision
and animation metadata. Private WRAM trail-history rendering, original slot
allocation in the host, live enemy impact comparisons and OAM composition remain
outside this controller milestone.

Static review also refines the Neon Jump lead: ground-charge states4A/4C test
fresh Jump at `$04:942C/94A9`, call `$04:986B`, and request air-charge4E/50. That
helper stores the animation subphase in +90, sets +2F to08, gravity to40 and
upward speed to0553. An upgraded release from air-dash54/56 can enter the ground
charge state through ADEB/A873, providing a reviewed route to this impulse.
This is direct code evidence; controller-only Neon Jump captures and its Player
integration remain pending. Both the ground-charge handlers and impulse helper
are retained in the ROM receipt for that next step.

This controller milestone passes 137 focused engine tests, 20 capture-tool tests
and source-receipt verification. Demo and Sandbox builds pass. The 1,144 compared
projectile states prove the scoped model behavior, not an equipped Player's
complete upgraded firing sequence or its graphics.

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
