# Original stage objects and vehicles

The [inventory](implementation-progress.json) tracks 17 event IDs separately
from the common enemy roster. Eleven have a controller for at least one reviewed
placement. Six still lack the named object or player vehicle. All 17 lack
full native runtime verification. Unnamed events and other subtypes still
need review.

IDs below are hexadecimal. The JSON stores decimal `EventId` values and
retains [catalog labels](../../EnemyExtractor/Data/catalog.json) where
available. X1 `3D` takes its name from the elevator implementation.

| Game | Implemented for reviewed placements | Pending object or player vehicle |
| --- | --- | --- |
| X1 | `16`, `2B`, `2F/01`, `3D` | None in this sample |
| X2 | `1C`, `2C`, `62` | `2F/01`, `40`, `51` |
| X3 | `26`, `2F`, `31`, `39` | `05`, `19`, `37` |

The optional [X1](../../XSharp.Objects.X1/Module.cs) and
[X2](../../XSharp.Objects.X2/Module.cs) modules share `XSharp.Objects.Common`.
The content registry checks exact subtypes before whole-event factories.
For X1, `X1ObjectAliasTests` checks that `func_bk_elevator` and
`vehicle_minecart` resolve to the same classes as numeric placements, including
the core fallbacks when the module is absent. The reviewed X3 controllers
live in the engine.

## Boomer Kuwanger elevator, X1 object 3D

`BoomerKuwangerElevator` replaces the empty `BKElevator` fallback with a
160-pixel solid floor. A rider starts a 60-update delay before the ascent.
The default route starts at (0580, 1180) and stops at Y=0ACF. Speed changes
at Y=1040, 0F80 and 0C80. The engine carries the rider through solid-sprite
contact.

The inventory pins X1 USA routine `$87:ADD8..AF5C`. The shape at `$86:D19E`
has half extents 80 by 19. The upward velocity table at `$86:D1A2` contains
0100, 0180, 0200, 0100 and 0000 in 8.8 units. The art recipe uses assembly
7B, resource 72, palette 014C and level 7, load set 3. Treating tiles 48..53
as transparent padding remains an assumption.

`ReviewedNativeSoundTests` uses a shortened route and forces the final
position. It checks boarding command 5E, motor command 5F after 64 movement
updates and again 16 updates later, then a single arrival command 5D.
The complete ascent, camera limits, shake and rider pushout remain unverified.

## Lift Platform, X2 object 62

The optional X2 module supports five routes. Subtypes 00 through 04 select
down/up, right/left, left/right, a four-direction loop and up/down.
Vertical speed is 1.25 pixels per update and horizontal speed is 1.5.
A new boarding contact advances the route and starts an eight-update
downward response. The next direction determines the return phase.

The [source record](x2-lift-platform-source.json) covers the route requests
and distance checks. The horizontal arrow uses the flip bit at `$06:DBED`.
Three animated thrusters follow the body. Horizontal travel activates the
opposite side's jet, and hidden thrusters keep advancing their clocks.
Before movement the default placement checks the camera-relative rectangle
`[-64, 320) × [-64, 288)`. Retirement removes all three helpers. When the
camera column returns, the original placement resets its route and creates
fresh helpers.

`LiftPlatformFacingTests` and `LiftPlatformRespawnTests` cover initial routes,
helper animation, bounds and re-entry. The [host checks](x2-lift-platform.md)
also cover restoration of helper clocks and parent links. Native effect-slot
pressure and whole-scene update order remain open.

## Mine Cart, X1 object 2B

The optional X1 module replaces the empty core `MineCart`. First contact
aligns the rider's feet. Continued contact carries the rider by the cart's
resolved displacement. The slope and acceleration tables come from
`$86:BB9A` and `$86:CE55`. Speed is capped at five pixels per update.
Airborne motion uses 13/256 gravity, a three-pixel downward cap,
eight-position launch history and quarter-speed landing rebound. Ordinary walls reverse movement,
breakable terrain removes the affected placed cells, and collision type 34
starts the crash animation and sends the wreck into free flight.

Original control entry is X1 USA `$88:97BA`. The pinned packet is
`x1/2b-mine-cart`, assembly 43/resource 46/palette E2. Its tiles need no assumed
padding. The body-shape pointer is `$86:CE43`. Rolling frames 0/1 use the
original three-tick timing.

The two rectangles at `$86:CE43` have different uses. The deck has half
extents 24 by 11. The terrain probes use half extents 15 by 12 around
(0,+4), with a 12-pixel inset on the leading side. See `$84:92AC` and
`$84:9242`. The center resolves slopes before lateral block probes. The
former shared rectangle stopped the first cart at X=301. The second cart
uses the integer word history at `$88:9A97` and the advanced cursor plus
one word at `$88:98E7` to clear the gap without hitting the ceiling.

At the third shaft, `$88:9A67` allows real wall rebounds. The adapter
requires a newly crossed exposed top for lateral landings so the shaft wall
cannot teleport the cart back onto a ledge. This guard is an engine-side
collision adaptation. `$88:982C` adds cart motion to a continuing rider.
A separate sweep of the player against the low exit ceiling previously
stranded the rider behind the cart. Object 1B allocated at `$88:9BC5`
dispatches through `$80:F768` to `$81:A751`, copying the parent's position,
speed and flags. The cart activates this attack on boarding and retains it
when the rider jumps off. Its rectangle at `$86:C036` has the same 24 by
11 half extents as the deck. XSharp reuses the cart contact callbacks for
this physical attack. A target can reject damage or resolve column 1B of
its own row. The common and standard rows both supply 127. This does not
reserve a separate SNES shot slot or reproduce its allocation fallback.

The leading wall handler at `$88:9A67` distinguishes type 34 from an
ordinary rebound. It emits up to eight stationary dust effects (09/00),
then dispatches `$88:9A29` for the explosion, sound 23 and animation 3.
The script at `$AF:C194` holds image 0 for two updates and 7 for five.
The routine sees the terminal flag on the update after image 8 appears.
It then emits up to eight pieces and starts moving the wreck at one
pixel per tick in the original direction, with upward speed 4 and
gravity 64/256. The crash phase submits the wreck on alternating ticks.

The pieces use the existing cart atlas, frames 9 through 12, through
the shared terrain fragment controller. The [source receipt](../parity/x1-terrain-debris-source.json)
includes the selectors and velocity tables. Run
`python tools/parity/extract_x1_terrain.py --rom <X1-USA> --check` to
verify them. `MineCartCombatTests` covers continued overlap, protection,
attack identity, crash poses, slot pressure, RNG draw count and launch.

`MineCartRailTests` covers the first incline, a real wall, a shaft and
jump detachment. The player and cart tests in `MineCartMomentumTests.cs`
cover reboarding, airborne motion in both directions, steering, landing and
the source instructions for the [momentum transfer](../physics-moving-support.md#mine-cart-momentum).
LevelSmoke `--mine-cart` positions X on each of the three X1/03 carts and
moves the camera with it. It verifies rider contact, rolling pose, direction
outside the shaft and capped velocity through the tested track sections.
The test listens to each cart's own damage event and requires lethal
front contacts with Flammingle (first), Dig Labour and Metal Wing (second),
and Batton Bone and Dig Labour (third). A nearby death from another actor
cannot satisfy this check.
At the first endpoint it also presses jump without steering and verifies
the airborne pose, upward movement and four ticks of inherited speed.
It follows the last cart to the type 34 strip at X=7872, checking the
dust, wreck poses and movement, and the fragment images and visibility.
Unassisted camera tracking, exact native weapon-slot ordering and
frame-by-frame movie parity remain unverified.

## Standard Ride Armor, X1 event 2F/01

The [Ride Armor and Armor Soldier record](x1-ride-armor.md) documents the player
vehicle, native controller separation, pilot boarding/stealing, dynamic rider
graphics, reusable source spans and focused headless/DX9 validation.
The [Penguin stage comparison](../parity/penguin-stage-ride-armor/README.md)
uses recorded update timing. `RideArmorMovieTests` also supplies contact
assistance for the opening. Neither establishes an unassisted traversal.

## Other X1 and X2 placements

- X1 `16` uses the core `HoverPlatform` with a Turn Cannon. `ImportedFacingTests`
  checks the initial direction bit for three subtypes. Turning and carrying
  still need a complete native comparison.
- X2 `2C` uses `Probe8201U`. The subtype selects the axis and travel distance.
  The [Wire Sponge comparison](../physics-moving-support.md#wire-sponge-probe8201u)
  used controlled placement. `MovingSupportPhysicsTests` exercises fractional
  support in both update orders. [Barite Laser attachment](../enemies/native/review/X2-BariteLaser.md)
  remains open.
- X2 `2F` shares its ID with [Rideroid G](../enemies/native/review/X2-RideroidG.md).
  The [enemy roster](../../XSharp.Enemies.X2/Roster.cs) skips subtype 01.
  The pilot and the playable Rabbit have separate controllers and damage handling.
- X2 `1C` drives the [Wire Sponge background and five moving supports](../levels/x2-event-review.md#moving-background-and-platforms-type-3-actor-1c).
  The optional enemy module handles the six invisible actors. The map supplies the art.
- X2 [Ice Block `40`](../enemies/native/review/X2-IceBlock.md) and the
  [Wheel Gator barrier `42`](../enemies/native/review/X2-WheelGatorBarrier.md)
  share a weapon row. [Crystal Block `51`](../enemies/native/review/X2-CrystalBlock.md)
  handles the four falling and sliding routes.
  The [breakable block review](../parity/x2-spin-wheel/drillable-blocks.md#family-audit)
  distinguishes them from the drilling targets `64` and `66`.

## X3 event routing

The [numeric dispatcher](../../XSharp/Engine/BaseEngine.cs) checks the game,
stage and subtype. Modern stations keep their editable map properties.
Older X3 event 2F records use the same entity with a stage-specific deck.

| ID and catalog label | Runtime behavior and scope |
| --- | --- |
| `26` Ride Armor Platform | `VerticalLift` supports riders and vehicles. Subtypes 00..03 allow return travel after an endpoint wait. Subtype 84 descends once and requires an open route and two through seven stages credited by clearance or weapon ownership. |
| `2F` Ride Armor | The exporter creates [`func_ride_armor_station`](../levels/native-spatial-triggers.md#x3-ride-armor-station-placement-audit) with separate camera and deck coordinates. The station deploys an unlocked model or switches the current one. The [legacy importer](../../XSharp/Engine/NativeRideArmor.cs) retains the event column and resolves the deck and selector offset for all ten source placements. |
| `31` Elevator | Stage 09 subtypes 00 and 01 select the [two shafts](../levels/native-stage-variants.md). Triad Thunder powers the two-deck `VileLift`. Boarding starts a 96-update delay before a one-way ascent. |
| `39` Boulder | Stage 09 subtypes 00..02 select `VileFloor` sections of 8, 10 and 8 blocks. The floor replaces map cells and releases blocks from left to right. |
| `05`, `19`, `37` | No dedicated controllers were found for the two other Lift Platform labels or the remaining Elevator label. |

`X3LiftImportTests` covers lift restoration, shaft behavior, floor trigger
boundaries and map replacement sequences. `X3LiftMotorTests` checks motor slot
allocation and retirement. The [vehicle contact tests](../parity/x23-movies/README.md#x3-lift-contact-with-a-vehicle)
use X1 armor. Post-carry terrain resolution, encounter timing and falling
block allocation under pressure remain unverified.

The [level export tests](../../tools/levels/test_regenerate_levels.py) check
station placement. [Legacy loading tests](../../XSharp.Tests/X3LegacyRideArmorStationTests.cs)
cover explicit and inherited game names, the event column before activation
and the deck after spawn. The ROM check compares the compatibility rows with
the two source tables. `RideArmorStationTests` checks selection and beam logic.
LevelSmoke `--ride-armor-station` exercises deployment. Other vehicle
interactions and custom station locations need separate checks.
