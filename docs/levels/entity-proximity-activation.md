# Original event activation and proximity placement

Source receipts: [event-activation-source.json](../parity/event-activation-source.json).
Regenerate/check them with `python tools/parity/extract_event_activation_source.py [--check]`.
These are pinned USA ROM code spans, not a claim of complete scene replay parity.

## Camera streaming is not a player-radius check

The three games share the entering-column arithmetic reviewed at X1 `$00:DC61`,
X2 `$00:DC59`, and X3 `$00:DE43`. Horizontal camera movement within a 32-pixel
column does not rescan visible objects. Crossing into another column scans the
new left column when moving left, or camera X +256 when moving right. It tests
event Y relative to camera Y -32 over an unsigned, upper-exclusive288-pixel span.
Vertical camera movement scans ten columns starting at camera X -32 over a
32-pixel strip at camera Y -32 (up) or camera Y +240 (down).

`CameraEventScanner` preserves this16-bit arithmetic and rejects native columns
outside0..8191. Initial host viewport population is an explicit bootstrap scan;
its reset/load timing is not certified against all native checkpoints. Widescreen
streaming and camera jumps crossing several columns are separate policies, not
reasons to silently rescan the entire viewport each update.

The core's `CameraEventSpawner` scans proximity placements by default,
including ordinary sprites and logical entities. An explicitly authored
`SpawnOnCameraColumn = false` keeps the camera-area touch behavior.
Neither mode schedules entities with `SpawnOnNear = false`.
The spawner is a saved simulation
entity, requires no audio/graphics assets, and initializes through the existing
deferred spawn lifecycle. It restores authored placement coordinates before
testing approach and activation. A still-visible dead placement is not repeatedly
activated merely because a cooldown expired.

In X1 Rev 1, $00:DC92 compares the camera top with its previous value.
The upward branch sets the strip top to camera Y minus 32 and its height
to 32. $00:DD13 checks event Y against that strip before $00:DD26
checks the event record and $00:DD48 selects the allocation pool.
The boots capsule is an ordinary event in that pass. At Penguin cave input
1726 the camera top is 658 and Y 624 is outside [626,658). At 1727 the
top reaches 655 and [623,655) admits the event. Slot $0E68 initializes
on 1728. The old 16-pixel touch margin admitted it on 1743. See the
[capture and replay procedure](../parity/penguin-stage-cave/README.md).

`Sprite.Place` previously spawned immediately inside the camera area without
checking the approach restriction. Initial placement now consults the same
proximity admission policy, while column-streamed placements wait for their
scanner. Otherwise an initial Gun Volt inside that area could bypass both the
native player-side gate and column activation before the spawner ran.

X2's existing `X2ActorDispatcher` continues to own original enemy-slot allocation
and streaming for its reviewed adapters. This change removes its artificial
four-update respawn delay and restores integer placement coordinates before
initialization. Native slot fractions remain the allocator's responsibility.
It does not replace that dispatcher with a second core activation path.

## Removal and event ownership are distinct

On successful X2 allocation, `$00:DD5E` writes01 into the RAM event record and
`$00:DD90` stores its address at actor+0C. The event scanner ignores nonzero records.
`$00:DB4B` clears that event byte before removing the actor; `$00:DB5C` only removes
the actor. Thus destruction is not universally permission to respawn. X1 has the
same distinction at `$82:8387` versus `$82:8398`.

The engine represents distance retirement with `KilledOnOffscreen` independently
of `Respawnable`. `RetireForProximity` releases the live instance while retaining
its placement. A destroyed non-respawnable instance is removed until a level
reload; it is not a permanent campaign collectible. Hearts, tanks and capsule
rewards have a different GameManager-owned lifetime.

Distance retirement also applies to temporary effects and projectiles.
Without a placement or an explicit respawn policy they release their
factory index at the end of removal. An origin supplied at construction
does not constitute a placement. The separate X2 dispatcher retains
Aclanda bodies and native Scriver placements even when the shared camera
scanner is disabled. The `OffscreenRemoval` tests exercise both shot slot
modes, a removed placement, a reusable entity and a non-respawnable
placement returning after the camera leaves its column.

| Reviewed actor | Native rule | Engine representation |
| --- | --- | --- |
| X2 Aclanda body | `$29:AF19..AF28` usesDB4B at camera distance; `$29:B110..B150` usesDB5C after destruction | Non-respawnable after destruction, retained on distance retirement |
| X1 Gun Volt | `$82:DA58..DA6C` rejects event X below player X unless native bit80 is set; equal X is admitted | Existing `SpawnOnlyOnDirection`, interpreted against player X by `CanSpawnFromProximity` |
| X1 Gun Volt | `$82:DA13..DA24` skips distance removal for bit80; ordinary removal uses8387; destruction jumps8398 | Existing `KillOnOffscreen`, native64-pixel retirement margins, existing `Respawnable=false` for combat removal |

With original X1 slots enabled, Gun Volt reserves an enemy record during the
camera scan. The first actor update checks the player's integer X before
contacts and combat. A rejected approach releases the slot and rearms the
placement. An event that missed the last slot during that scan still waits for
another entering band. Ordinary unlimited placements keep their scan-time
approach check. See the [X1 proximity review](../parity/native-code/x1/x1-proximity.md)
and [slot and restoration tests](../../XSharp.Tests/X1GunVoltProximityTests.cs).

Approach restrictions are specific to each actor. Aclanda's facing40 is likewise
an actor-specific rule. The imported supported body placements use only00/40;
the linked head is created by its controller, not exposed as a packed subtype.

## Semantic import and editor properties

Regenerated packages use `enemy_gunvolt` with existing `KillOnOffscreen` and
`SpawnOnlyOnDirection` properties and
`enemy_aclanda` with `FacesRight`. Neither actor exposes a `subid`/`Subtype`
property. The editor recognizes those classes and converts old `original_object`
placements into the semantic properties. Raw event IDs/subtypes stay in
`events/native.json` for provenance; the legacy native-factory boundary still
decodes old packages. Do not add a packed property to a new controller merely to
forward bytes from the importer.

Gun Volt does not need a new compound `PersistentPresence` property: native bit80
sets `KillOnOffscreen=false` and `SpawnOnlyOnDirection=BOTH`; ordinary placements
use true and `RIGHT | BOTH_VERTICAL`. Both use `Respawnable=false`. Distance
retirement remains distinct from combat destruction, so the first two settings
must not be conflated with `Respawnable`. A protected retirement-phase hook keeps
Gun Volt's source ordering (AI before camera retirement) without adding another
public configuration field.

Other actors with historical generic subtype adapters still require individual
semantic migration. In particular, a shared global `subtype bit80 means no
respawn` rule would be incorrect. Cannon Driver already has documented
subtype-specific retirement differences; those are not automatically solved by
the Aclanda change.

## Bosses and outstanding audit

Current Chill Penguin and the common `CreateBoss` path assign `Engine.Boss`
without `Place`, leaving `SpawnOnNear` false. The boss-door encounter calls
`StartBossBattle` and explicitly schedules `Boss.Spawn`. Merely moving the camera
near such a boss must not start the encounter. Minibosses may use placement or an
encounter controller and need their own source policy; do not infer activation
from the type name alone.

This milestone covers the shared arithmetic and the two user-named actor cases.
The remaining audit must classify all imported actors' retirement services,
controller-owned spawning, approach gates and semantic options; update the
importer and regenerate affected packages as each policy is reviewed. Native
slot pressure, complete native event ordering across mixed adapter families,
bootstrap timing and original frame-by-frame activation remain distinct checks.
No new BizHawk capture was needed for these source-backed branches.

Ray Bit's five Penguin placements now also use the existing entering-column
scanner. The exporter emits `enemy_raybit` with `SpawnOnNear`,
`SpawnOnCameraColumn` and `Respawnable` enabled, without packed id/subid fields.
The legacy factory applies the same admission policy. A retained native window
protects allocation205, first active206 and fatal retirement216 for the first
placement; the source event inventory and all five exported coordinates/options
are checked during regeneration. This does not certify the remaining actors'
proximity/slot ordering. See the Penguin Ray Bit evidence for the bounded scope.

Validation includes column-boundary and stationary-camera tests, both Gun Volt
approach sides/equality/bit80, its distance retirement, Aclanda destruction versus
camera re-entry and restoration of the original placement, shared X2 scanner
agreement and save restoration without an extra viewport scan. Level regeneration
also compares every semantic placement's coordinates and option against the raw
source event inventory.
