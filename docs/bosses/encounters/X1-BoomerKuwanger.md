# X1 Boomer Kuwanger integration

This design record describes the pre-integration host. See [the implemented paths and remaining checks](../review/boomer-kuwanger/README.md).

## Room admission, events and camera

- In the X1 sandbox packages, type 3 ID `05/00` (flags 4) dispatches via `$80:F9E0` to `$87:8A7E`. Keep the adapter in the same assembly as the internal controller and register it in `X1BossesModule.Register`. `LevelEntityLoader` sends `original_object` through `BaseEngine.AddObjectEvent`, which checks content before the empty `AddBoomerKuwanger` target.
- `07.xlevel` event 81 places the body at (1920,40). Checkpoint 2 starts X at (1664,0) with camera (1536,0). Door 77 at (1784,87) starts a battle on close. Event 80 at X=1792 selects object tile set 10 both ways.
- `09.xlevel` event 93 places it at (4224,296). Door 91 at (4088,343) has `secondDoor=false`, so `BossDoor.OnEndClosing` releases player control. Event 92 selects tile set 7 forward, 6 backward. Explicitly acquire the rematch and player lock here.
- `BossDoor.LockDestination` and `$81:E79F/$81:E7BA` give camera left 1792 or 4096. Preserve the Y constraints. Pass `Engine.Camera.Left.Floor()` to `KuwangerInput.CameraLeft`. Arrival at `$87:8AE7` resets X to 1808 or 4112.
- `$84:AAD3` checks bit `40` at `$1F94` for stage 07. Set `Fortress` for 09 to bypass it. Coordinate the controller's 60 admission ticks with the separate `Boss.IntroSpawnDelay` on stage 07.
- Use `Boss.TryBeginPlacedEncounter(true)` for the live refight actor. Prevent the door path from also scheduling a spawn. The host suspends Bosspider and restores it in `OnRematchDefeated` before the later door at (5624,407).
- Gate 94 at (4344,392) needs a live or spawning enemy or occupied regular slot before its first empty check. `ClearGate.OnThink` never rechecks during its 60/10/10 row countdown. It extends `CameraRight` to 5376 without a checkpoint.

## Weapons, contact and immunity

- `$87:8AC1/$87:8AFE` select body damage 4 and `$86:C58D`, centered at (0,+4) with half-extents (10,18). Suppress player contact during invisibility and flicker per `$87:8CC9`. Set `CanHitHidden` from equipped Homing Torpedo (`$0BDB == 2`).
- `$87:8C3A..8C52` uses `$84:9E10/$86:EF37`. Row `0D` at `$86:F0E5` gives 1/2/3/3 for columns `00..03` and 32/3/4 for `04/07/10`. Immune row `05` at `$86:EF9B` gives zero except 127 for `1B`. During immunity the controller accepts the resolved value 127 before considering a new hurt reaction. Reserve that value for column `1B` and preserve it before limiting HP.
- Preserve custom damage. Resolve X1 native columns through `INativeWeaponAttack.NativeWeaponIndex` after checking `WeaponGame` and `UsesOriginalWeaponDamage`. Own the weapon pass via `Enemy.OwnsWeaponCollisionPass` and feed the accepted result to `Advance` once.
- `$87:8C58..8CA8` consumes the first of 60 immunity ticks immediately. Set `ExtendedHurt` only for `07/10` (24 updates versus 16). Avoid a second health debit or a second timer from `Boss.OnDamaged`.

## Children and sound

- Phase `StartDash` requests sound `53` at `$87:8D13`. Six advances later `RequestTrail` attempts effect `34` at `$87:8D79`. Keep the link only on success. End it on dash exit or accepted hit, including the allocation tick (`$87:8DB5/$87:8C73`).
- Supply `HornSlotFree` at `$87:8E15`. Reserve one projectile slot on `SpawnHorn` for `1B`. The first `AdvanceHorn` aims without moving. Check player contact immediately at 1/256-pixel `HornX/HornY` with damage 2 and centered half-extents (5,5) per `$83:AB92..ABBD/$86:C319`.
- `$83:AB58` checks owner health. `$83:AC55` retires the caught horn before the body clears `HornAway`. Track this independently. Selector `16` at `$AF:D40D` loops every 16 advances. Its previous end marker requests `51` at `$83:AB64..AB6A`.
- Warp departure and arrival both request `50` (`$87:8E8A/$87:8EE1`). Grab, hit and health increment request `52/13/0C` (`$87:8F7E/$87:8C97/$87:8BDC`). Check `Engine.PlayNativeSound` via `NativeSoundRequested` and avoid a second HUD cue.
- Extend `X1BoomerKuwangerControlTests` with both door paths, an occupied gate before admission, hidden weapon exceptions, catch timing and trail cleanup on a same-update hit. The projectile clock now runs in `KuwangerChildren`. The owner consumes the catch after its action. Natural traversal and sound playback remain unverified.
