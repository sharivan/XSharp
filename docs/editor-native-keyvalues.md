# Native placement keyvalues in the editor

The public classname is an authoring identifier such as `enemy_scriver`,
`vehicle_ride_armor` or `trigger_teleport`. It is independent of the C# class,
namespace and assembly. Selecting a named entry places that entity directly;
the author does not select `original_object` and supply a numeric ID.

`LevelProject.EntityClasses` stores the portable definition of the runtime
adapter. Imported per-instance `game/id/subid` data lives in
`ProjectEntity.RuntimeProperties`, outside the editable keyvalues. The compiler
translates public keyvalues and emits the existing runtime adapter. Public
classnames, original properties and opaque adapter data are included in the
package's authoring metadata and restored on editable reimport. Old packages
continue to load. Opening a legacy source project resolves recognized native
placements in memory; saving persists that migration. Unknown placements are
preserved rather than guessed.

## Scriver placements in X2

The exporter writes `enemy_scriver` directly. At $07:905F the initialization
routine merges placement flags into the actor flags. At $07:90A0 it tests
the low nibble to select the initial mode. The proximity branch at $07:90B8
requires absolute horizontal distance below 96 and vertical distance below 32.
The 24 placements in stages 00, 02, 03 and 09 use all four combinations of
`FacesRight` and `WaitForProximity`. The regeneration check compares each
position and both properties with the source events, including duplicates.
Legacy adapters still decode the original byte at the factory boundary.
Noncanonical legacy flags are retained for editor round trips. The controller
and actor only use the two named properties.

## Evidence and supported meanings

The table summarizes ROM-derived controllers and the Scriver checks above.
It does not establish frame parity. Masks refer to the native subtype byte.
For packed adapters, only an explicit property edit rewrites its mask. Other bits
remain untouched. A zero/nonzero selector writes the lowest bit in its mask
when enabled and preserves an imported noncanonical encoding until edited.

| Actors | Public keyvalue | Mask | Meaning and source |
| --- | --- | --- | --- |
| X1 DodgeBlaster, Crusher; X2 BariteLaser, GasPipe, Morgun, PararoidR5, PararoidV1 | `facing` | `40` | Initial engine horizontal facing, Left/Right. Their actor initialization or motion constructors read bit 6. Crusher uses `CrusherMotion.initialRight`; this is not ceiling mounting. |
| X2 Scriver, Aclanda | `FacesRight` | `40` | The exported entity starts facing right when set. |
| X2 Scriver | `WaitForProximity` | `0F` | A nonzero low nibble selects proximity drilling. Zero selects jumping. |
| X1 ArmorSoldier | `starts_armored` | `80` | Armored body versus exposed pilot in `ArmorSoldier`. The neutral player vehicle is a separate `vehicle_ride_armor` classname. |
| X2 GasPipe; X3 Trapper | `upside_down` | `80` | Vertical mounting flip in native initialization. |
| X3 Escanail | `facing` | `F0` | Zero/nonzero initial direction and wall probes in `Escanail.InitializeOriginalControl` / `AtWallEnd`. |
| X2 Refleczer | `facing`, `upside_down` | `01`, `02` | Horizontal and vertical orientation in `Refleczer.InitializeOriginalControl`; additional animation-selection bits remain opaque. |
| X3 NotorBanger | `jump_after_burst` | `01` | Enter the jump/recovery phase after the firing burst. |
| X3 Trapper | `attack_range` | `7F` | Values 0/1/2 select 128/96/64 pixels in the charge detector. Other imported values remain unchanged. |
| X1 MetalWing | `immediate_flight` | `80` | One-tick cruise wait instead of the randomized wait, passed to `MetalWingControl.Step`. |
| X1 SeaAttacker | `extended_rise` | `FF` | Native zero/nonzero choice of rise tables; the logical group emitter selects two fish when enabled, three otherwise. Child bands are named `RiseBand` settings. |
| X1 BallDeVoux | `starts_grounded` | `80` | Mode 6, Airborne=0 instead of mode 2, Airborne=255, in `BallDeVouxMotion`. Other subtype effects on facing are preserved. |
| X1 BattonBone, BattonM501 | `vertical_escape_limit` | `80` | Also escape at 192 pixels of vertical displacement from home, in `BattonControl`. |
| X1 RayField | `beam_pattern` | `0E`, shifted 1 | Original indices 0..4, the last alternating. `RayField.InitializeOriginalControl` rejects larger indices. |
| X1 RayField | `delayed_charge` | `10` | Initial/rearm wait of 20 frames rather than 1. Bit 5's special-event adapter is pending and is not offered as a working keyvalue. |
| X2 BariteLaser | `carrier_mounted`, `stationary_firing_cycle` | `80`, `01` | Attached-carrier state and post-attachment firing cycle. Carrier mounting also requires a valid `Carrier` reference. |
| X3 Helit | `descending_missiles` | `80` | Forwarded to HelitMissile: descend to X's height before horizontal flight. It controls the missile, not the body. The unreviewed body remains idle. |
| X2 LiftPlatform | `route` | `FF` | Routes 0..4: Down/up, Right/left, Left/right, Down/left/up/right, Up/down, from `LiftPlatform.control.json`. Native positive Y velocity means upward motion. |

Actor files are under `XSharp.Enemies.X1/Enemies/Functional`,
`XSharp.Enemies.X2/Enemies` (including `Functional`),
`XSharp.Enemies.X3/Enemies/Functional`, and `XSharp.Objects.X2`.

Subtype meanings belonging only to helper entities are deliberately not offered
on their parent: Tubamail's departure bit is not consumed by TubamailS, and
GarakutaPiece's pair-role bit does not configure the GarakutaRobot body. Future
bindings must trace the value through the actual placed actor and its children.
The editor does not run generic controllers or infer unreviewed behavior.

## Idle-frame presentation

The editor reads existing embedded PNGs and declarative frame data, preserving
the assembly pivot, alpha and nearest-neighbor scaling. It uses each roster's
first declared Idle frame; Ride Armor uses the native idle selector, and Lift
Platform uses the initial route's idle frame. Scriver/Aclanda reuse their native
frame metadata; Aclanda and Axe Max compose body parts at declared offsets.
Chill Penguin Ride Armor uses its existing green palette mapping. No actor is
constructed and no precache, AI, renderer or audio device is initialized.

Legacy native dispatch bindings, first-frame declarations and pickup frames are exported from C# source
as presentation metadata by:

```powershell
python tools/Export-EditorSpriteMetadata.py
```

The script reads literal declarations, never executes their methods, and writes
`XSharpLevelEditor/Assets/Entities/LegacySprites.json` with source/sequence
provenance and `LegacyPlacements.json` from `BaseEngine.AddObjectEvent` with
source/factory provenance. This includes pre-roster actors such as Axe Max,
Bomb Been, Ray Bit and Snow Shooter. Logical entities, tile-based scenery and actor stubs without a
declared sprite retain editor markers. This is a placement preview, not a
simulation of player-relative targeting or of every native animation phase.


Native replacement atlases: Export-EditorSpriteMetadata.py now reads the reviewed
initial animation selector and OAM frame from each registered native art receipt
instead of retaining coordinates from the obsolete hand-cropped PNG. The helper
checks the PNG hash, script coverage and crop bounds before replacing metadata.
Snowball uses selector0/Small and Snow Shooter selector1/Idle. New source ports
should register their own reviewed initial selector in this same exporter.
Unrecognized legacy declarations are preserved and reported during refresh;
this avoids dropping the existing Player preview. See the
[validation receipt](development/editor-native-preview-validation.json).
