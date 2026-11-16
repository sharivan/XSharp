# X1 Ride Armor and Armor Soldier

The optional `XSharp.Objects.X1` module now provides the standard armor pilotable by X.
`XSharp.Enemies.X1` supplies the independent Armor Soldier controller. Vile, X2 Rabbit
and X3 vehicles are outside this implementation. The engine only knows `IPlayerVehicle`;
neutral objects do not reference any enemy or boss assembly.

## Original source and state ownership

The [source record](x1-ride-armor-source.json) pins X1 USA SHA1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. Its bus-addressed byte spans and SHA256
hashes can be consumed without an emulator, graphics/audio device or running engine.
The MarkAlarm reference disassembly was compared with the local ROM; the register
records the matched instruction-byte count and zero differences for those instructions.
This supports source identification, not a claim that all adapted behavior is frame-identical.

| Owner | Entry | Purpose |
| --- | --- | --- |
| Fixed vehicle slot 7E:0E18 | 83:8000..898D | X's standard Ride Armor |
| Common event 2F | 83:C5AB..CE02 | Soldier and occupied enemy armor |
| Enemy projectile 15 | 81:B379..B3D8 | Foot soldier's straight shot |
| Dynamic player tile upload | 84:8FCA..9085 | Raw, per-frame rider graphics |

Event `2F/01` belongs to neutral objects; `2F/00` starts with a 3-HP soldier and
creates the neutral armor when the fixed slot is available. High-bit subtypes
start occupied with 16 HP. If a vehicle slot already exists, the original zero
subtype also starts occupied. Exact-subtype registration takes precedence over
the hostile whole-event factory, regardless of module registration order.
Placed future events are not considered active fixed slots.

The foot soldier waits until X is within 96 pixels, then waits 60 updates and jumps
into the armor with velocity 0100/0500 and animation 1A. When X steals it first,
the soldier switches to animation 1B gun control with a 60-update recovery. The
orb uses selector 19 of assembly 4F (8x8 frame 55), horizontal speed 0300, 42-update
lifetime, HP 1 and damage 1. It never uses a full-body frame or an invented arc.

Occupied armor has idle, walk, jump, fall, landing, punch, air-punch, dash,
dash-punch and dash-end controls. Source distance gates are 112/53/80 pixels;
idle delay and jump choice use the engine's native RNG algorithm. Recoil runs
after the AI and must not freeze its timers. Foot body damage is 2, occupied
body damage is 1 and the independently animated fist causes 3. Destruction waits
30 updates and does **not** allocate another live pilot.

## Player controls and damage

Jump into the open cockpit to board. Left/right walks; jump changes height with
button release; shot punches; dash or a double tap dashes. Up + a fresh jump ejects
X. Holding jump through a dash produces a dash jump. The controller uses signed
8.8 integers independently of rendering/audio:

| Parameter | Native value |
| --- | --- |
| Walk | 0178 (1.46875 pixels/update) |
| Dash | 0400 (4 pixels/update) |
| Initial jump, upward positive | 0553 |
| Gravity | 0040 |
| Downward terminal speed | 0580 |
| Double-tap window | 12 updates |
| Dash countdown | 40, decremented **after** motion; BMI ends it (65 uninterrupted moves) |
| Armor HP | 16 |
| Damage immunity | 79 (121 updates); movement stun ends earlier |
| Ejection speed | 0178, or 0375 after dash; vertical 0553 |
| Ejection immunity for X | 40 (64 updates) |

The body absorbs damage independently of X's health. At zero HP the armor enters
its timed overheat phase instead of immediately dying. The countdown stores the
old interval before decrementing it: **30 + 30 + 29 + ... + 2 = 494 updates**,
followed by ejection and a 30-update destruction delay. The fixed slot also
releases its rider on removal: camera-relative horizontal limits are -128..383,
the top margin is -128, and 83:87F3 removes the vehicle when its top passes below
the visible floor (origin Y reaches camera top +256). This order matters; using
30 + 29 + ... + 1 incorrectly shortens it. The player's weapon 19/1A uses
86:C02A/C02E/C032, selected by animation bits 30. The NPC's smaller fists use
86:CF45; these tables must not be interchanged. Player fist centers/half extents
are (-7,7)/(21,15), (-32,2)/(21,15) and (-40,4)/(21,19), mirrored horizontally.
The weapon copies integer coordinates, excluding body subpixels. Source class-3
fist damage is 5 (ordinary) or 10 (dash); victim immunity controls repeated hits.
There is no artificial once-per-swing target list. The igloo's class 11 accepts
four successive ordinary hits (16 -> 11 -> 6 -> 1 -> 0 HP), with its death/map
rewrite deferred to the following update. It clears three six-map rows and
replaces the base with maps 029A..029F (87:E472 / 84:C078).

Terrain probes use center (0,1), half extents (15,32) and side inset 10 from
86:BB47; body damage uses center (0,3). The controller forces floor contact on
landing entry before testing support. Empty, idle, jump and fall do not advance
the body's animation clock. The empty cockpit holds frame 26. Up+jump first
requests dismount; release occurs on the next update. Airborne ejection leaves
the body falling instead of giving the empty armor the rider's upward impulse.
Mounted X receives only the body's integer X/Y, retaining his own subpixels and
stored velocities (83:8747).
Ejection resumes the player's variable-height ascent controller with an already
launched impulse. Holding jump continues ascent; releasing cuts upward speed.
It must not run ground-jump preparation or launch a second impulse. The neutral
player/vehicle API preserves this behavior across the existing physics profiles.

## Graphics, replay and reusable extraction

Armor uses assembly 4A, compressed graphics 49 and palette E6. Penguin uses green
palette 194. X's rider uses assembly 6A and palette 00; **compressed graphics ID 00
is not the player's graphics**. Table 85:A8A5 describes raw per-frame transfers
from 8C:D960..DFFF. The extractor's `X1DynamicSpriteTiles` reads those bounded DMA
records and retains preceding resident tiles when a frame requests no upload.
Static export replays the canonical forward frame descriptors: punch frames
4/5 and 8/9 must retain the respective attack uploads from 3 and 7, not idle.
The rider renders behind the vehicle, allowing the cockpit/body to occlude
elbows and punch windup parts. Flattening the body and rider in the opposite
order exposes those parts even when each individual sheet is correct.
The fixed vehicle dispatch at 80:D229 precedes the player at 80:D22C. Rider
control 81:8E75 initializes a changed selector and advances the animation on
that same update; doing this when the engine reads player input instead delays
the visible punch by a frame. The comparison CSV retains both rider pose indices
alongside the body poses.
`X1DynamicTileTable` in the [art recipes](x1-art-recipes.json) selects that path;
all output is ordinary embedded PNG/JSON with native animation sidecars.

```powershell
dotnet run --project EnemyExtractor -- --rom '<X1 USA ROM>' --ids 2F --all-palettes --output '<packets>'
dotnet run --project EnemyExtractor -- --rom '<X1 USA ROM>' --packets '<packets>' --recipe docs/objects/x1-art-recipes.json --output '<art output>'
dotnet run --project EnemyExtractor -- --rom '<X1 USA ROM>' --animation-assembly 4A --animation-count 11 --output RideArmor.animations.json
dotnet run --project EnemyExtractor -- --rom '<X1 USA ROM>' --animation-assembly 4F --animation-count 28 --output ArmorSoldier.animations.json
dotnet run --project EnemyExtractor -- --rom '<X1 USA ROM>' --animation-assembly 6A --animation-count 10 --output RideArmorRider.animations.json
```

The complete objects recipe also needs packets 2B and 3D; select the two Ride Armor
entries when only packet 2F was extracted. Runtime loads none of these ROM files.
Save states retain the control/animation clocks, recoil/overheat counters and both
rider/vehicle references. New player lives clear the old vehicle reference.
Existing demo recording uses the same save-state and input paths.

## Validation and remaining parity boundaries

Focused headless tests cover native movement values, release timing, both dash
inputs, ejection, immunity, overheat/destruction timing, native script bounds,
registration precedence/rollback, soldier setup/boarding request and actual
emission/lifetime of its small projectile. Extractor tests cover dynamic DMA row
placement, frame overrides, zero-upload residency and invalid descriptors.

The DX9 standalone imported-Penguin smoke (`XSharp.LevelSmoke --penguin 0 --ride-armor`)
exercises automatic mount, raw player input, punch, dash jump, mounted save-state
continuation, ejection, armor-only damage, overheat removal, NPC boarding, occupied
destruction without a duplicate pilot, stolen-armor gunner selection and rider
restoration when the vehicle falls below the camera.
`--capture=<absolute.png>` captures the mounted presentation for inspection.
The smoke also checks four successive igloo hits, deferred death and all 24
map cells of the broken-igloo patch in the imported level.

## Recorded Penguin movie investigation

The user's `Penguin Stage (ride armor).bk2` contains 1,695 inputs and starts from
a native save state. Actual playback was captured with BizHawk 2.11 / BSNESv115+,
using the matching **USA Rev 1** ROM, SHA1
`C65216760BA99178100A10D98457CF11496C2097`. This differs from the USA 1.0 ROM
used for the embedded engine assets and source record. Source bus addresses in
the tables above refer to USA 1.0; Rev 1 code/data pointers can move. For example,
the broken-igloo script moves from 84:C078 to 84:C082; the twelve player-fist
box bytes at 86:C02A and the animation advance code at 84:8EEA match both ROMs.

The capture contains 1,696 low-WRAM records (0000..1FFF), a CSV and selected
screenshots; hashes and exact source events are retained in the JSON source
record. The original movie and user's emulator configuration were preserved.
The reusable [capture script](../../tools/parity/capture_x1_ride_armor_movie.py)
and [comparison host](../../tools/XSharp.RideArmorParity/README.md) follow the
same isolated configuration/Lua method used by the Sponge X2 investigation.

Observed events: boarding starts at frame 213; dash starts at 301; jump is
requested at 304; the first igloo takes damage at 368..371 and disappears at 372;
airborne dismount is requested at 1538 and releases X at 1539. Gameplay counter
7E:0B9C holds at video frame **373**, despite `emu.islagged()` reporting false;
7E:0B9E and RNG continue changing. Treating every non-lag video frame as one
actor update is therefore incorrect. This observation does not add a native
lag/entity limit to default engine behavior.

The stored controller regression covers frames 258..410, supplying previous
native contacts and the native gameplay clock explicitly. All its states and
body frames match. This isolates control/animation logic; it does **not** certify
autonomous physics. In the independent DX9 replay of that interval, 110/153
player positions matched exactly, with matching player/body positions through
301, but terrain first differs at 303 and landing state at 344. The igloo is
removed at 372, matching the native movie. The longer mounted-start replay
still diverges and loses the rider at 1186 instead of 1539. Its one-time
initial-state adapter does not translate all native actor history; checkpoint
warmup and revision differences are declared in the report. Whole-movie parity
remains unverified and must not be inferred from the assisted regression.

This is a direct C# adaptation with integration tests, not an exhaustive native
replay certification. Swept terrain/corner probes, activation/culling order,
weapon-specific interactions, exact cosmetic debris/sounds and their RNG call
schedule still use engine adapters or need further native-runtime comparison.
The reusable source record is mirrored into MegaEDXCore/Research and
HunterBaseStudio/docs/research; importers must preserve event subtype bytes and
must not classify every event 2F as a hostile actor.

Movie-investigation validation on 2026-11-10: 265 focused
content/projectile/source tests passed, including the ROM source check (not
skipped) and assisted movie regression; another 101 physics/ladder/demo/session
regressions passed (suite counts can overlap). The extended DX9 smoke completed all
reported lifecycle/igloo checks, and both diagnostic hosts compiled. The factored
Python capture launcher passed syntax and command-line help checks; the already
completed native capture was reused. Fresh core compilation can report the
existing unused `Sprite.MoveEvent` warning (CS0067).

![Mounted X and green Ride Armor in the standalone Penguin DX9 smoke](images/x1-ride-armor-dx9.png)

The subsequent rider-render/ejection regression fix passed 56 extractor tests,
266 focused content/source tests and 300 physics/demo/session tests (overlapping
selections). The DX9 smoke checks occlusion order before/after save-state restore
and holding/releasing jump after ejection. An original-ROM source test verifies
retained punch tiles; a production-rider test verifies entry-frame advancement.
In the movie replay, rider pose indices match the original at 368..372 without
cadence assistance and throughout 368..392 with the explicitly declared native
clock assistance. Whole-scene replay parity remains outside these checks.

![Corrected cockpit occlusion and retained rider graphics during punch, independent DX9 replay frame 371](images/x1-ride-armor-punch-dx9.png)

## Mounted fist target and destruction correction

Armor Soldier fists now target `Player.MountedVehicle` when occupied. The pilot is
intentionally invulnerable inside the cockpit; targeting only the pilot discarded
the entire attack. The same native three-phase fist box causes 3 damage to a
standing player or to the occupied vehicle, subject to the recipient's immunity.
The protected pilot retains its health. These checks share the ground, air and
dash-punch collision helper ($83:CB6C..CBA4).

Death control $83:CAAB..CAF4 initializes before decrementing its 30-update armored
countdown. It allocates ten fragments (small-object 2B subtypes 8..17), two body
halves (18/19) and eight chips (14..17 repeating). Table $86:E025 maps them to
assembly 4F scripts 0E..17 and 1C/1D; the extracted script metadata now includes
the formerly missing 1C/1D entries. They reuse the original existing sprite frames,
use separate $86:CF51/CF59 and CF61/CF69 launch tables and gravity $30 before motion.
They are visual debris with no attack damage. The adapted presentation alternates
entity groups and has a finite offscreen lifetime; exact SNES slot-derived flicker
and exhausted small-slot allocation remain outside this correction's certification.

During the countdown, $84:A4C6 requests $93..96 and places a small explosion inside
(-16..15,-32..31) every eighth global update. The final central explosion still
uses $23. Bursts now use the original assembly 08 frame geometry, common graphics
0A at tile bias 128, palette 1C and script 05, instead of recentering the old
38x48 atlas cells. The first native 16x16 frame pivots at (8,16), and the
visible sequence lasts 22 updates. The standalone
[x1-armor-soldier-explosion-art-recipe.json](x1-armor-soldier-explosion-art-recipe.json)
reproduces the ROM-derived presentation. No live pilot is released. The former implementation simply hid the
actor for 30 updates and created one generic explosion.

The $21 call at $83:CC56 belongs to mechanical breakup, not foot-gunner shooting.
Its semantic filename and usage were corrected; see
[the naming correction](../native-audio-name-corrections.md). The source packet
includes the newly reviewed spans, hashes and supported ROM revision.

Headless regressions cover both fist facings, damage to an occupied vehicle with a
protected pilot, 20 harmless original fragments, their initial ballistic update,
the three scattered bursts before final destruction, and absence of breakup audio
from normal gunner shots. This does not replace a new emulator/movie visual replay.
