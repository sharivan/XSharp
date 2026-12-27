# Player weapon implementation order

The user requested the following order on2026-12-04. Implement and validate
weapons incrementally; completing all of them in one change is not required.
This priority list does not remove other weapons from the active goal.

| Priority | Game | Weapon |
| --- | --- | --- |
| 1 | X2 | Spin Wheel |
| 2 | X2 | Strike Chain |
| 3 | X2 | Speed Burner |
| 4 | X2 | Crystal Hunter |
| 5 | X3 | Tornado Fang |
| 6 | X3 | Frost Shield |
| 7 | X3 | Gravity Well |
| 8 | X3 | Triad Thunder |
| 9 | X1 | Shotgun Ice |
| 10 | X1 | Boomerang Cutter |
| 11 | X1 | Rolling Shield |
| 12 | X1 | Chameleon Sting |

"Gravity Wheel" in the request is interpreted as X3's Gravity Well. These are
requested priorities, not claims that native firing controllers already exist.
Inventory/menu entries alone do not constitute an implemented weapon.

Deliver each weapon's ordinary and charged behavior, native graphics/palettes,
audio, damage-column binding and relevant terrain/actor interactions, with
explicit validation limits. Preserve optional per-game asset assemblies and
device-independent control logic. Registration, inventory/energy, native menu
selection and console/startup controls must use the shared weapon system.
All required resources must be prepared during level precache.

Native lag/slot limits are optional and disabled by default; accurate physics
and entity controllers should also work without those console limits. See
[the reference and timing policy](native-precision-policy.md).

Reuse existing source analysis and extracted data before starting a new live
original-game experiment. Use small functional tests during delivery; deeper
original-game comparisons can follow without presenting an unverified controller
as complete parity. Merge consistent milestones locally; no push is authorized
by this priority update.

## Spin Wheel progress

See [weapon testing](../player-weapon-testing.md) for console discovery/grants,
selection/energy and startup environment options shared by Demo and Sandbox.

The source extractor now emits27 native-color frames,20 animation selectors,
raw assembly/data and palette bindings. Ordinary and charged gameplay is
registered as `spin_wheel` when X2 assets are mounted: terrain fall/drill/roll,
dust, shared charge input, fractional costs and native receiver damage columns
are connected. All assets are prepared during level loading. Native sound names
and their matching manifests regenerate from the sound catalog.

Milestone97d98885 is merged locally into master/player-armors. Validation:
6,486 engine tests pass with34 existing skips;111 focused engine cases,
87 extractor cases,14 audio naming cases and4 sound evidence cases pass. Muted
D3D9 runs cover actual terrain/enemy contacts, eight fragments, energy, no late
assets, full-state and XSharp BK2 continuation, both with and without the optional
nine-weapon limit. The actual frames were inspected. Original-game movie parity,
exact terrain probes, source slot fractions/pools, full native gun placement and
wheel-specific breakable terrain remain separate fidelity work. See
[the source and regeneration notes](../parity/x2-spin-wheel/README.md).

## Shotgun Ice in the Penguin stage

Rebuild the engine and X1 package. Set `XSHARP_WEAPONS=shotgun_ice`,
`XSHARP_WEAPON=shotgun_ice` and `XSHARP_ARMOR_ARMS=x1` before launch.
Tap Shot for the ordinary projectile. Hold for at least 179 updates and
release on open ground to form the sled. Jump onto it after it settles.
See [the input, timing and test notes](../parity/x1-shotgun-ice/README.md)
for the remaining presentation and parity gaps.

## Inventory and menu follow-ups

`XSHARP_WEAPONS` accepts `all`, `x1`/`x2`/`x3` groups and lists of registered
weapon IDs. Giga Crush, Item Tracer and Hyper Charge are armor-owned actions,
excluded from grants and `weapon_list`; use `armor_ability_list` and equip their
required parts. Their shared resource/selection plumbing remains compatible
with older configs, without permitting an equipment bypass. Grants are additive rather
than permanent restrictions. Native menus retain their fixed slots. Open the pause menu and press R
(right weapon switch), then choose Weapons for the scrolling cross-game list.
Move with Up/Down and confirm with Shot or Jump. An asterisk marks the active
weapon. With cheats enabled, a plus marks a weapon granted on selection.
Equipment actions still require their armor parts. Only registered content
from mounted packages can appear.

## Boomerang Cutter on contact

X1 resolves damage against the enemy's health before subtraction.
The result at `$84:9E69..9E9D` applies independently to each blade.

| Result | Action | Next weapon visit |
| --- | --- | --- |
| Defeat, including exact HP | 6 | Continue the current leg and velocity. A normal blade marks the contact at `$82:8421`, disabling its catch refund. |
| Survival or a zero-damage hit | 8 | Retire before moving, collecting an item or meeting X. |
| Reflection | 4 | Play the reflection cue and retire before the next motion. |

`tools/parity/test_x1_cutter_impact.py` executes the X1 receiver with damage
6 and 10 on either side of the HP boundary. `X1CutterImpactTests` checks
ordinary and charged blades, motion, catch and energy.

## Chameleon Sting

Use `XSHARP_WEAPONS=chameleon_sting`, `XSHARP_WEAPON=chameleon_sting` and
`XSHARP_ARMOR_ARMS=x1`. Regenerate the X1 US 1.0 data in an empty directory.

```powershell
dotnet run --project EnemyExtractor -- --rom "$env:XSHARP_TEST_ROM_X1" --player-weapon x1-chameleon-sting --output sting-export
```

The profile belongs in XSharp.Assets.X1/Profiles. Place ChameleonStingX1.json
under XSharp.Assets.X1/Weapons and the generated table under
XSharp/Engine/Players. The extractor regression checks those three files
and rejects a generated PNG. The runtime uses nine existing crops from
Sprites.X.Weapons.png. See the [X1 Sting graphics audit](../parity/x1-chameleon-sting/README.md).

* Selection $04 dispatches actors $08 and $11. $86:BA96 and $86:BAA8
  specify half a unit for an ordinary shot and four total for charged
  release. The press that begins charging can also launch an ordinary shot.
* $83:91D2 uses sheet $0F and animation table $AF:ABB2. The initial
  emitter stays at the firing origin. Flag $40 ends damaging contact.
  Flag $20 at tick 20 requests sound $67 and spawns rays 3, 2, 1.
  $86:BEDC supplies contact extents. $86:BEF0 and $86:BEF6 supply
  vertical speeds and launch offsets. $82:820A subtracts Y velocity.
  XSharp uses positive-down velocities 0, -3, +3 and horizontal speed 6.
  Each ray draws at its split position on the first action visit and
  starts moving on the next. The emitter still queues image 9 on tick 22.
* $83:9B7D initializes a 480-update countdown. $83:9BDE changes the
  blink pair at 360 and 120 remaining. $83:9C02 uses $86:BFA8 for the
  intervals. Release restores the selected weapon palette. $83:9C22
  first requests cloak row 1 on active update 6, then advances every six
  updates through rows 2, 3, 4, 5, 6, 7 and 0. The engine
  stores the timer on the weapon and reconnects the player after loading
  the entity pool. Removing the effect leaves independent immunity intact.
* The initialized cloak adds one slot at `$83:9B97`. This lets X fire one
  normal emitter while protected. Split rays still consume the quota.
  A second charged release becomes an ordinary shot before the cost lookup
  at `$81:9895`. The last palette visit retains the slot until the cloak
  retires at `$83:9BC2`. `X1StingAdmissionTests` covers admission with
  both allocation policies, energy limits and a full projectile pool.

The cross-game regression runs with God Mode off during the cloak test.
It checks costs, three ray velocities, damage immunity, cancellation on
weapon change, restoration with 347 updates left and expiration.
The dedicated Sting smoke checks indexed texture contents and the
uninterrupted firing and palette sequence. Full-scene visual parity,
scripted interruptions and enemy-specific reactions remain unverified.

## Rolling Shield

The X1 package registers `rolling_shield` during level precache. Set
`XSHARP_WEAPONS=rolling_shield`, `XSHARP_WEAPON=rolling_shield` and
`XSHARP_ARMOR_ARMS=x1` in the Sandbox launch profile. Regenerate the source
inputs from X1 US 1.0 into an empty output directory.

```powershell
dotnet run --project EnemyExtractor -- --rom "$env:XSHARP_TEST_ROM_X1" --player-weapon x1-rolling-shield --output shield-export
```

Copy the profile to XSharp.Assets.X1/Profiles, the atlas PNG and JSON to
XSharp.Assets.X1/Weapons and the generated C# table to XSharp/Engine/Players.
The extractor test compares these four outputs with the checked-in versions.

* Weapon byte $06 selects actors $09 and $12 via $80:F6A5.
  $86:BA98 and $86:BAAA supply one base unit and one additional charge
  unit. Starting a hold can also emit a separate normal shot.
* $83:92EC dispatches the orb. $83:9518 uses the gun pose table at
  $86:BE39. Initial speed is four pixels per update with gravity 64/256
  and a four-pixel fall cap. $83:93BB and $83:93F0 count lateral hits
  in +$3A, reversing horizontal velocity on the first and retiring on the
  second. Contact and terrain use separate extents ($86:BF02 and $86:BF0C).
* $83:9C53 dispatches the equipped shield. $83:9DC5 follows the owner's
  integer coordinates after the view test. The active phase blinks every
  other X1 logic tick and requests cue $64 every 16 logic ticks.
  $83:9D20 starts the palette timer. $83:9DA2 selects a new row every
  two updates. The descriptor offsets are $0186, $0188, $018A, $018C
  and $0184. The exporter resolves them through $86:8133 and stores
  the five 16-color rows from $85:BF00..BF9F in PulsePalettes.
  The base row is already on the sheet. The other four are cached
  during level load. Older packages without these rows use the base
  color scheme throughout. Dissipation restores the base colors at $83:9D6A.
  Animation selectors come from $AF:C289 and $AF:DDC4. $86:BB14 supplies
  launch and charge sounds. Player colors come from $85:CD20.

The stock procedural descriptor now selects the existing common weapons
sheet. [Rolling Shield presentation](../parity/x1-rolling-shield-presentation.md)
describes the original pieces, slot timing, effects and package fallback.
The exact owner cancellation
conditions, enemy-specific shield survival, interaction with enemy projectiles,
slope transitions and frame parity against an emulator still need validation.
The controller tests cover both directions, bounce count, fall cap and shield
transitions. The Penguin integration test exercises both shots and checks the
energy spent on press and release separately. It also saves during
the active pulse and checks 13 subsequent palette names, visibility
flags and animation frames against an uninterrupted run.

## Strike Chain controller

Next ordinary actor0C resolves through80:F995 to01:9816; charged actor15
through80:F9C2 to01:A6A4. Selection0C routes through06:AF61/AF6C; its ordinary
base cost at06:AF34 is0080 and its additional charged cost at06:AF4A is zero.
Both forms pay the base. Actor-side impact debits remain separate. See
[energy arithmetic](../player-weapon-energy.md). Both forms use sprite47,
DMA table05:A068 and the eleven-selector animation table2F:EEF4.

Initial code review identifies ordinary launch speed0400, charged0600,
ordinary/charged extension timers10/12 hexadecimal, common terrain and rope
helpers01:9A4D..9C79, player-pull paths and a charged attachment/emission path.
These findings are recorded in
[the preliminary source receipt](../parity/x2-strike-chain/source.json).
EnemyExtractor now supports `--player-weapon x2-strike-chain` in its console
and public packet API. All24 native-color frames and11 animation scripts
extract with no missing tiles; repeated packets are byte-identical. The88-case
extractor suite passes with the local ROM. Spin Wheel runtime artwork and
generated animation data remain byte-identical after this extension. See
`parity/x2-strike-chain/extractor-source.json` for the reusable extraction receipt.

The `strike_chain` controller is registered with the optional X2 assets. The
device-independent state machine and runtime adapter cover ordinary/charged
launch and return, wall pulling, collectible retrieval, target damage columns,
impact energy, animation scripts and nine independently animated rope links.
The optional small-object pool can shorten the rope under allocation pressure.
See [source and validation limits](../parity/x2-strike-chain/README.md).

## Speed Burner controller

`speed_burner` is registered with the optional X2 assets. Its source-based
ordinary fireball, falling/rolling ground flames, hit script and underwater
non-damaging conversion are connected. The charged form owns finite ground/air
movement, follows native X-only integration and duration, and uses a separate
native aura atlas, palette clock and alternating enemy-contact gate. Native
audio names and their manifests regenerate from the AudioExtractor catalog.
Muted D3D9 checks pass real input/energy, terrain/enemy contacts, charged player
animation, full-state/BK2 continuation and no late assets in both allocation modes.

The small06 dry trail now shares the resident sprite25 atlas, consumes five
native RNG draws and matches154 recorded source actor updates. Submerged
plumes/large31 vapor now match60/400 original records, with their own scripts,
source graphics, two pool capacities and conditional hosted save/movie tests.
Native recovery/waterline/terrain/muzzle adapters remain open,
and original-game movie parity. Source packets include the relevant assembly
and graphics-program evidence. See
[Speed Burner sources and validation](../parity/x2-speed-burner/README.md).

## Native energy discounts

The common X1/X2/X3 emission routines were rechecked against their ROMs. X1 has
no armor discount in that path. X2/X3 halve the additional charge cost with their
helmet, and halve the base with matching head+body. The cost tables contain
additional charge prices, so Spin Wheel's previous flat two-point charged price
was corrected to base0100+extra0200. `nativeEnergyCosts` explicitly opts authored
weapon definitions into the policy; custom prices/callbacks remain supported.
The retained sources and equipment/admission tests are described in
[player-weapon-energy.md](../player-weapon-energy.md).

## Tornado Fang controller

Tornado Fang now has a functional registered controller with its own X3 data-only
assets, ordinary/split and held/detached charged forms, native audio and player
palette. Extraction includes all48 charged phase/pose combinations. Source
analysis distinguishes request04 from a raw debit: sustain repeats the full
discounted charged price every64 updates. See [the implementation and explicit
remaining fidelity work](../parity/x3-tornado-fang/README.md).

## Deferred Electric Spark investigation

Electric Spark was being investigated before this priority update. It remains
after the list above. No firing controller, assets or registration were shipped.
The read-only X1 USA investigation identified the ordinary actor0C directory
entry at `$80:F6BD` -> `$83:965B`, charged actor15 at `$80:F6CF` -> `$83:A0DA`,
sprite assembly47 and animation selectors0..3. The player request mapping is
`$81:94CE..952F`; ordinary actors use selected-weapon/2+6 and charged actors add9.
These addresses are investigation leads, not a completed port or runtime proof.
Preserve the supported ROM revision from `EnemyExtractor/RomImage.cs` when
revisiting them; do not substitute the charged Rolling Shield actor12.

## Armor ability classification and charge audio

Giga Crush requires the X2 body, Item Tracer the X2 helmet, and Hyper Charge the
X3 enhanced arms. Definition assets now identify these as `armor-ability` with
explicit equipment requirements rather than independent weapon grants. Unequip
hides/deselects an action but retains its resource for re-equipping. `all` and
game-specific grants never refill these resources. Dedicated console commands
and `XSHARP_ARMOR_ABILITY` expose them for testing.

The maximum-buster-charge audio fade defaults to1.75 seconds (105 accepted
60-Hz updates). Archived settings still override defaults. Validation:6,492
engine tests pass with34 existing skips; the focused equipment cases cover
atomic groups/lists, equipment removal/reselection and retained energy. These
are engine tests, not new original-game frame-parity claims.

## Frost Shield and Gravity Well source identity

The source-only packet initially labeled Frost Shield was corrected before
gameplay registration. Native selection 0C is Gravity Well (actors 0C/15,
sprite 0F). Frost Shield is selection 0E (actors 0D/16, sprite 10).
Separate extractor keys retain both reviews. Frost Shield now includes all
63 OAM images and 20 animation selectors. See
[the corrected packet](../parity/x3-frost-shield/README.md) and
[the preserved Gravity Well source](../parity/x3-gravity-well/README.md).
Frost Shield and Gravity Well register independently when their X3 profiles
are available. Gravity Well uses the native projectile controller and the
reviewed enemy reactions. See its packet for cast timing and remaining
presentation and parity gaps.

## Triad Thunder

With the X3 package mounted, use `XSHARP_WEAPONS=triad_thunder` to unlock
the weapon. Select it and tap Shot to launch the three nodes. Hold Shot
for repeated discharges. With upgraded arms, release at full charge to
trigger the field and two ground discharges. See the
[controller notes and test instructions](../parity/x3-triad-thunder/README.md).
