# X2 Magna Centipede integration

Use USA revision `637079014421563283CDED6AEAA0604597B2E33C` and `XSharp.LevelSandbox/Assets/Levels/X2/`. Addresses and IDs are hex. Map record indices and stage numbers are decimal. This is a static integration plan for `MagnaCentipedeControl`.

## Claim the placed encounter

- `events/native.json` gives type 3 event 34 variant 0 in `05.xlevel` #118 ($29:E918) at (7616,1466) and `12.xlevel` #18 ($29:FDB7) at (704,1210). Register it in `X2BossesModule.Register` with the 35 placement pattern, `SpawnOnCameraColumn` and `Place(respawnable: false)`.
- Stage 05 doors #111 and #117 ($29:E8E4/E910) at X 7160 and 7416 request X+8 via $81:E0BD/E0EC. Checkpoint 3 camera (7168,1296) moves to (7424,1296). `CameraEventSpawner.Scan` and `CameraEventScanner.Step` can spawn the actor already at camera X 7360.
- Wait for `BossDoor.LockDestination` to settle and `!player.CrossingBossDoor`. The second door can leave input locked when `BaseEngine.StartBossBattle` finds no Boss. Allow that lock when calling `TryBeginPlacedEncounter(false)`. Release it through the battle start path. Avoid registering Boss early and scheduling a second spawn.
- Stage 12 #14 ($29:FD99), type 1/40 selector 6 at (584,922), is missing from exported entities. $2A:F185 checks $1FD9 mask 10 before creating pad 0/0D. #11 is the all-clear service ($2A:EFC1). $2A:F02D..F0E3 requests checkpoint 6. Only checkpoint 0 is packaged.
- For the rematch, provide $86:AC82 spawn (560,1024), camera (512,1024). On return use $86:ABE7 checkpoint 1 spawn (512,768), camera (384,768). Verify the active destination before claiming the boss.
- Consume the first step from `Begin(x,y,stage,defeated)`, including sound 70. $04:AB83 and $08:E2DF bypass $1FC7 bit 6 in stage 12. Honor `SkipEncounter` before locking the player. Feed the floored live camera origin to each step for teleport targeting at $04:B136.
- $04:B1D2..B1F9 sets $1FC7=$40 and advances $1F36 on ordinary clear. Rematch calls $08:E2F1 and sets bit 4 of $1FD9. Notify defeat once. `BaseEngine.OnRematchDefeated` releases locks but needs separate progress and transport handling.

## Resolve damage after movement

- At `$04:ACAE..AD55`, the order is terrain, tail alignment, weapon scan `$08:D79A`, hit timer, then player contact `$08:D752`. A lethal hit ends this pass. Grab and teleport skip contact.
- Use `OwnsWeaponCollisionPass` and a resolver like `OverdriveOstrich.ResolveContacts`, reversing its player-first order. Add a post-action hook to `Advance` before it consumes `HitHealth`. Supply remaining HP and `Weapon` only for accepted hits. A precomputed overlap at the previous body position can miss a crossing.
- `$04:AC0C..AC39` and descriptor `$06:CEC8` give contact 4, a centered 22×40 combat box and separate terrain radii 35×20. Use distinct `GetHitbox` and `GetCollisionBox` overrides.
- For X2 `INativeWeaponAttack` with `UsesOriginalWeaponDamage` and index below 38, resolve row 06 through `$06:F3A4` at `$06:F4EE`. Relative to `OverdriveOstrich.Response(6,index)`, hex columns 07 reflect, 0C and 15 give 2, and 12, 1F, 20, 22 give 4.
- `$04:ACFB..AD42` selects row 05 at `$06:F430` for 90 ticks, or 120 on tail break by 1B or 20. Include the hit tick. Row 05 still accepts 04 for 8 and 1D for 1, and reflects 07. Keep teleport's separate weapon gate from `$04:B0DF` to `$04:B1BD`.

## Link children and audio

- Bind each child to the placed body with `Engine.Entities.GetReferenceTo`. `$04:B2F2` creates role 1. `$04:B205..B223` follows the owner, hides on bit 6 and retires on `$1F55`. `BreakTail` requests four 2B debris effects at `$04:B4B1`.
- `$04:B404` requests projectile 14 in descending roles 2..0. `$04:CE79..CF37` gives speed $400, ten ticks before steering and turns of four angular units for 90 ticks. $04:CE82..CF2B sets HP 2 and contact 3 in a centered 8x8 box. This projectile skips the weapon pass.
- `$04:B452` requests projectile 16 in roles 3..0. Share delay `(frame & 63) + 60` and return bits across that volley. `$04:D286` sets FF and `$04:D4A6` clears each returning bit. Report `TailVolleyComplete` only at F0. Test one rejected role. $04:D018..D0C7 gives contact 3, a centered 4x4 box and HP 6, disabled then re-enabled with HP 1. Use row 00 and weapons before contact.
- `$04:ABCF` selects `Overlay-5B`. Precache it alongside Common. Preserve the body's 7B and 51 cues before allocation. Add child 52 at `$04:D22E` and 53 at `$04:D277` and `$04:D2AB`. Route spatial calls via the owner or child and centered calls separately.
- `$04:B2EB` also issues 21 on lethal contact. The controller sets `HitSound` for both lethal and nonlethal hits. Emit one impact per request even when `BeginDefeat` is also true.

## Terrain and capture

- The imported 16 px tiles leave open X 7440..7663, Y 1328..1487 in stage 05 and X 528..751, Y 1040..1231 in stage 12. Check the lower-left door ($3D) in 05 separately from the $3B walls. Sample the map at runtime so door edits take effect.
- Model `$08:CD5E` with `OverdriveOstrich.MaterialAt` as the coordinate convention. Read `Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)`. Terrain inset is 5. Add a way to commit corrected 16.8 coordinates to `X256/Y256`, then publish via `PlaceWithoutCollision`. Supply the previous ground and ceiling flags to the next action. Test both flags together at `$04:B164`.
- `$04:B22F..B28D` starts the pull at the player and targets the saved `PullX/PullY`. Advance by four pixels, include horizontal resistance from `$04:B580` and send `CaptiveArrived` inside eight pixels. After animation advance use `$06:CEF6` with the marker's low nibble for the mirrored grip, skipping bit 4.
- Count fresh button edges once per update before input suppression at `$04:B668`. Preserve the previous input lock. `$04:B28E` throws at ±4 with initial vertical speed zero and screen gravity 0.25. Call `NotifyThrowReleased` when `($0A03 & 7) == 0` or 60 ticks. Clean up on tail break, death and room exit even without a `Release` request.
- `$04:B6A2..B70A` reapplies cumulative drain effects. First reset charge-related state, then set `$0A3F`, then constrain fast horizontal movement outside [-$300,$300), then cap upward speeds of at least $500 to $380. Confirm the player field mappings before wiring these writes. Restore the affected controls on defeat.

Extend `X2OstrichEncounterTests` patterns with two package-backed admissions, a save during a partial tail return, a mid-grab lethal hit and a replay across the teleport collision gate. The existing controller cases exercise supplied inputs only.
