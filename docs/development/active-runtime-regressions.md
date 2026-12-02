# Active runtime regression work

These user requests steer the active armor goal; they are not cancelled by its
original objective. Work serially, preserve local user launch settings, commit
validated milestones separately and merge locally without pushing.

## X2 Lift Platform arrow and helpers

- Follow-up2026-12-02: the common imported-object base now enables the existing
  `KillOnOffscreen` property, retaining explicit persistent-controller opt-outs.
  LiftPlatform ports29:B8AA's pre-movement00:D813 bounds and uses the existing
  proximity-retirement lifecycle. Entering camera columns reactivate its original
  placement with a reset route and three new thrusters.19 focused cases and the
  full5404-case engine suite pass (34 existing skips). Source/cleanup receipts
  regenerate with `tools/parity/extract_lift_platform_source.py`. See
  `docs/objects/x2-lift-platform.md`; whole-scene SNES scheduling is a separate audit.
  The updated muted D3D9 Gator host also passes real distance retirement,
  column re-entry, fresh helpers, save/restore and unchanged asset-cache counts.

- Arrow inversion fixed on `fix/platform-arrow-facing`: native flag0 selects
  unmirrored Right,40 mirrors Left. Five production-actor cases cover all native
  initial route variants; all failed before and pass after the change.
- The user's follow-up identifies the Gator stage and requests the active flame
  on the side opposite motion. Implemented from parent requests and stage-effect10;
  ten route/arrow/helper tests and the muted DX9 Gator snapshot/cleanup smoke pass.
  See [platform presentation](../objects/x2-lift-platform.md). Original main entry is
  `$29:B7F6`; helper allocation `$29:B824..B87C` creates three small-pool actors10,
  initially subtypes27/28/29. `$29:BA18..BA43` writes requests from06:DBCD.
- Native helper pairs per route kind: Up=`00/01,03/00,03/00`,
  Right=`01/01,03/01,03/00`, Down=`02/01,03/00,03/00`,
  Left=`01/01,03/00,03/01`; final pair00/00 in each8-byte row is unused here.
  Parent position sync is29:B9D3..B9EA. Child clocks now use sheet7E scripts and
  existing helper art; the body frame is never drawn as a flame. Whole-scene
  scheduler/pool parity remains separate from this presentation correction.

## Persistent collectibles and usable sub-tanks

The user reports missing tank/charge display in pause, no full-HP pickup storage,
and hearts/sub-tanks reappearing after respawns/death. Capsule and other permanent
rewards must also be session-owned through GameManager.

- Fixed the campaign-only inventory limitation: reserve ownership/energy and
  hearts now belong to `SessionContext`. Demo and sandbox managers share reward
  acquisition, HP capacity restoration, full-HP drop storage, menu projection,
  use and save/load. They remain sessions without implicit campaign progression.
  [Session player inventory](../session-player-inventory.md) records the API and
  passing native/custom menu and actual drop collection smokes.
- Permanent-ID bookkeeping now uses the authored placement, rejects already
  collected hearts/tanks before proximity activation and safely cancels explicit
  forced spawns. `Entity.Kill` accepts `Spawning`; initialization avoids
  resurrection through `PostSpawn`, hides the render entry and excludes cancelled
  controllers while retaining deferred cleanup. See
  [spawn initialization](../entity-spawn-timing.md). Six cases failed before and
  pass after; a native Dodge Blaster without an attachment wall also now cancels
  correctly. Session reserve-bank/menu support below remains a separate issue.
- Level reload/full snapshot collectible suppression passed on packaged X2/02.
  All three native menus and custom drop/transfer paths passed using ordinary
  sessions. Capsule world presentation remains part of the main armor goal;
  its independent reward ownership is already covered separately.

## Controller connection and disconnection

Implemented on `feature/controller-hotplug`: shared attached-device discovery,
automatic reacquisition/failover, one console and HUD notice per inventory edge,
safe sparse input arrays and handle lifetime independent of graphics resets.
Detection runs before console/pause/movie gates. All three visual hosts use the
same DirectInput provider. See [controller hotplug](../controller-hotplug.md) for
API, behavior and validation:24 focused cases,46 combined regressions, muted DX9
host smoke with synthetic connection/removal/reconnect and successful DX11/OpenGL
builds. Physical USB/Bluetooth plug/unplug is not certified by simulated tests.

## General enemy/object respawn

The user clarified that this means proximity activation specifically: entry
timing, approach side, proximity versus encounter-triggered activation, and
whether combat destruction rearms a placement. Aclanda and Gun Volt are the
named reference cases. Packed subtypes must be decoded at the import boundary
into meaningful entity properties, not added as runtime `subid` fields.

The first source-backed milestone is documented in
[entity proximity activation](../levels/entity-proximity-activation.md): Aclanda
retirement versus destruction, Gun Volt's approach gate and existing offscreen/
direction options, entering-column activation and original placement restoration. The
shared trilogy source receipt and tests do not certify every actor's lifecycle.
The [regeneration pipeline](../../tools/levels/README.md) supports all41 levels
and ordered per-stage scripts/hooks, validates semantic placements against raw
native records and incorporates Penguin's Lua/music from editable source.

The user reports unexpected spawn positions and apparently late respawns.
Investigate original event activation margins, camera columns/direction, object
pool capacity, killed versus offscreen retirement, retained native event flags,
and restoration of authored spawn parameters. Audit both enemy and object paths.
Prefer existing ROM/source/capture receipts and inspect current checkout first;
use BizHawk only for an unresolved timing/activation boundary. Do not certify
frame parity from a generic camera-distance heuristic. Other imported actors'
retirement policies, approach gates and semantic option migrations remain open.
