# Active runtime regression work

These user requests steer the active armor goal; they are not cancelled by its
original objective. Work serially, preserve local user launch settings, commit
validated milestones separately and merge locally without pushing.

## X2 Lift Platform arrow and helpers

- Arrow inversion fixed on `fix/platform-arrow-facing`: native flag0 selects
  unmirrored Right,40 mirrors Left. Five production-actor cases cover all native
  initial route variants; all failed before and pass after the change.
- The user's follow-up identifies the Gator stage and requests the active flame
  on the side opposite motion. This is still open. Original main entry is
  `$29:B7F6`; helper allocation `$29:B824..B87C` creates three small-pool actors10,
  initially subtypes27/28/29. `$29:BA18..BA43` writes requests from06:DBCD.
- Native helper pairs per route kind: Up=`00/01,03/00,03/00`,
  Right=`01/01,03/01,03/00`, Down=`02/01,03/00,03/00`,
  Left=`01/01,03/00,03/01`; final pair00/00 in each8-byte row is unused here.
  Parent position sync is29:B9D3..B9EA. Do not guess child selector clocks or draw
  the full platform frame as its flame. Existing art has the helper images.

## Persistent collectibles and usable sub-tanks

The user reports missing tank/charge display in pause, no full-HP pickup storage,
and hearts/sub-tanks reappearing after respawns/death. Capsule and other permanent
rewards must also be session-owned through GameManager.

- Confirmed source limitation: `SubTanks.cs` and native menu reserve projection
  use `CampaignContext`; Demo/LevelTest managers own only `SessionContext`.
  Consequently their tank acquisition is recorded only in CollectedItems, with
  no actual tank bank, fill or menu slot. Correct shared player inventory rather
  than pretending a one-stage sandbox is a full campaign.
- Existing `Item.OnSpawn/OnStartTouch` attempts permanent-ID bookkeeping. Its ID
  currently includes the spawn-time Origin, so investigate moving pickups and
  spawn-parameter restoration before assuming persistence is correct.
- Confirmed additional lifecycle issue: `Item.OnSpawn` calls `Kill` for an
  already-collected ID, but `Entity.Kill` rejects an entity while `Spawning` and
  not yet `Alive`. `CompleteEntitySpawn` then runs `PostSpawn` unconditionally.
  Correct cancellation, render registration and cleanup together; merely
  changing the Kill guard can still resurrect the entity in PostSpawn. This
  correction has not been included in the proximity-activation milestone.
- Verify death, checkpoint reload, camera re-entry, F8 level changes, full save
  restoration and menu use. Keep acquired item identities stable. GameManager,
  not item sprites, must own lifetime progression. Native profile fill/use rules
  and reserve slots already have scoped tests; preserve them when widening the
  context support. This investigation is not yet complete.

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
