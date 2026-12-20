# Storm Eagle | X1 room and actor integration

Static review against the supplied US image (SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`) and the Sandbox X1 packages. Addresses and IDs use hex. Coordinates, row numbers and damage use decimal unless prefixed.

## Packaged encounters

`LevelEntityLoader` routes native type 2 event 20 to `logic_storm_eagle_room` when the X1 boss module is installed. Both regenerated packages already retain the event. No manual placement or level patch is required. The adapter starts a single boss directly after the room hold. The regular campaign clear check runs before taking the lock. The refight writes checkpoint 2 on completion.

## Source notes for the room event

- `events/native.json` and the table at `85:82C2` agree. Stage 05 #105 at `85:94CC` is (7040,160). Stage 10 #56 at `85:A21B` is (4224,624). Both are type 2, ID 20, subtype 0, flags 4. Neither package has an ordinary body placement in `entities/entities.json`.
- Add a room-event path before the player crosses. The empty core `StormEagle` and a type-3 factory alone cannot see this event. Keep the adapter with `X1BossesModule`. `RegisterX1ActorImporter` is for prepared snapshot actors. Resolve the empty class name explicitly.
- `87:FD4F..FDBA`  Use `StormEagleRoomControl.Initialize(entranceX, refight)`. A first sample already past the boundary retires it. On a later strict crossing process both `HoldPlayer` and `SpawnBoss` flags, even when returned together. Keep the pending room hold through camera alignment or a full enemy pool. Only a successful 52 allocation clears the native 1F49 latch.
- `84:AAD3`  Refight starts at stage 9. Check regular clear bit 40 at 1F90 before taking ownership. A cleared regular body increments 1F23 and exits. Use `TryBeginPlacedEncounter(refight)` once the live body can own the fight. Calling the engine's delayed boss spawn too would duplicate admission.
- Use `BaseEngine.SetCameraConstraints` with `CameraConstraintRequest`. Initial left is 7008 or 4192. Fix top at 47 in 05 only. On `ChangeCameraBounds` at full HP apply left ranges 6656..7168 or 3840..4352 (`87:D96A`). The request's right world edge equals maximum left plus viewport width. Select only changed edges and retain vertical refight bounds.
- Mirror the controller's HP ticks via `InitializeHealth` and release via `OnStartBattle()` on `ReleasePlayer`. Avoid the base fill timer and a second music request. Entry and battle tracks are 2E and 1E. After shared defeat feed `DefeatFinished` once. Refight restores 3328..4608, requests track 1B and writes 1F81=2 (`87:DDE0`). Engine rematch cleanup alone does not restore this state.

## Deck and motion

- Read `ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)` in the landing callback. The 05 package has solid 3B at Y=224 spanning X=6784..7295, shrinking to 6784..7087 at Y=240. Stage 10 has X=3904..4543 at Y=656..687 and four supports below. Keep the actual gaps. The stage prop artwork provides no evidence of a moving battle deck.
- `86:D407` terrain center (0,+2), radii (14,25), side inset 8. `84:91BE/9242/95C4/96B5` probe center then ±14. Entry sets 2F=FF at `87:D8FD..D901`, disabling extra lookahead until landing. The bottom is origin Y+27. Flat contact snaps the integer origin to surface−28, giving 196 or 628, retaining fractions. Return null over open air. Apply terrain only when the controller asks. The dive passes through the deck.
- `87:DABD..DB0E`  Apply `PlayerShiftX` directly once without changing stored velocity. Player Y must be numerically less than boss Y+16. Equal X qualifies only when facing right. A failed wind effect allocation still permits the push.

## Combat after movement

- `87:D8A9`, `84:9C0E`  Contact 4. The D407 combat box is centered at (0,+2) with radii (11,22) for both contact and weapon overlap. Use integer centers and inclusive edges. No confirmed switch to D411 for the dive.
- `87:D9A1..DA1E`  Advance attack first, scan the first eligible overlap among eight 64-byte weapon slots starting at 1228, then test player contact if still alive. The host supplies remaining HP through the post-motion callback before the hit latch. Isolated callers can also use `StormEagleInput.HealthAfterHit`. Use `OwnsWeaponCollisionPass` and suppress duplicate automatic contact.
- `84:9E10` via `86:EF37`  Override `GetWeaponDamage` for original X1 `INativeWeaponAttack` columns 0..29 (decimal). Row 7 at `86:F031` defaults to 1. Columns 2,3,5,6,16,18..23 deal 2. Columns 4,8,17,27 deal 32,3,0,127 respectively. Normal/dash/semi/full buster give 1/2/1/2. Chameleon Sting gives 3/0 and Hadouken 32.
- Row 5 at `86:EF9B` zeros every column except 27 (127, identity unconfirmed). Use `ReceiverRow` before the controller decrements 60 to 59. Generic `Boss.OnDamaged` blanket invulnerability would hide the exception. Feed remaining HP only for an accepted hit, with zero reserved for defeat.

## Children and sound

- Use `SnesObjectPoolController.GetOrCreate`, `TryReserveUntilDeath` and `slot.ApplyFractions` as in `BeeBladerShot.Fire`. Take integer XY and facing from the emitted request. Do not replay failed markers.
- Tornado 24 (`87:89BF..8A3D`) uses 1428, stride 64, count 8. Assembly 8A selector 0. Store ±4 horizontal speed, contact 0. Flag 10 starts movement with timer 55 hex. The box at `86:C3A7 + (flags & 31)` pushes X by ±4. Play 5A on child initialization, independent of the boss marker.
- Egg 55 (`87:E23A..E2B8`) uses 0E68, stride 64, count 15. Start with (±2,0), gravity 0.25, selector 7. Floor bit 04 hatches four 56 attempts in variant order 3..0, stopping at failure. Each starts with selector 9, 1 HP, contact 1 and diagonal components ±361/256. Retarget once after 16 ticks (`87:E2B9..E308`, `86:EE37`).
- Wind 29 (`87:DE63`) uses 1928, stride 32, count 31. The puff uses the shared expanding smoke sequence. On successful allocation it draws a random distance along the facing direction. Each active update reduces horizontal speed by 32/256 and adds upward speed of 16/256 until the terminal marker. Keep `StormEagleStep.Sound` (0C, 58, 59) and `HitCue` (13) independent. Audit `Weapon.OnHit` for duplicate playback before using `Engine.PlayNativeSound`.

## Automated coverage

`tools/Test-Regressions.ps1` runs `EagleSmoke` on X1/05 and X1/10 from checkpoint 1 with strict X1 physics and original slots. The test stages the approach near the event, walks X across the boundary, holds every enemy slot through camera alignment, saves and reloads the pending room, then frees the test slots. It checks admission, landing at 196 or 628, 47 landing updates, 63 gauge updates with 32 cues, expanded bounds and another 30 updates to player control.

After observing the push, the test places X back on deck with the boss in view. Separate seeded branches exercise the egg and four hatchlings, the tornado and the dive. The hatchling replay compares the state after 18 updates across a save and restore. The tornado holds its origin through update 56 and moves four pixels on update 57. Direct hit probes exercise row 7, cooldown row 5 and lethal damage. The test checks one defeat event and, in the refight, checkpoint 2, player release and the return music request.

These are staged simulations with output muted. The original frame order for concurrent slots, effect clipping, all live collision routes, the audible mix and uninterrupted traversal still require comparison. Neither route qualifies as a verified movie.
