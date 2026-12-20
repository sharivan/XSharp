# X1 Sting Chameleon encounter

X1 USA `449A00631208FBCC8D58209E66D0D488674B7FB1`. Stages and native event numbers are decimal. IDs and subtypes are hex.

## Integration status

The [packaged encounter](../review/X1-StingChameleon.md) uses the optional X1
module for event 0A and the editor alias. The following checklist records
the original static review. The weapon scan runs after motion and the first
reveal tick suppresses it. The projectile pass consumes the preceding batch
on the next update. The room tests cover entrance, partial gameplay branches
and exit. The horizontal scanline distortion remains open.

## Admission, camera and room exit

- Both Sandbox packages use type 3 `0A/00`. In **02**, doors #68 and #72 are at (7672,407) and (7928,407). Body #74 is at (8144,320). Keep the RT-55J arena at event #23 separate.
- In **11**, door #21 at (760,407) leads to body #23 at (976,320). Select `Input.Refight` by stage. `BossDoor.LockDestination` gives horizontal bounds [7936,8192] and [768,1024] respectively. Supply live integer camera coordinates to `Step` for jumps and pursuit.
- Register a room-specific adapter in `X1BossesModule.Register` and preserve the `boss_sting_chameleon` alias. Resolve the active room before `BossDoor.OnEndClosing`. Otherwise later factories can replace `Engine.Boss` with D-Rex.
- $84:AAD3 checks reward bit 6 below stage 9. Handle `AlreadyCleared` and immediate `Removed` before claiming the room. Release any door lock. For a live actor, use `TryBeginPlacedEncounter(refight)` once and bypass the 64-update delayed spawn.
- Mirror `StingChameleonControl.Health` through `InitializeHealth` during fill. Show `HealthHUD`. On `ReleasePlayer`, call `EndPlacedIntroduction` and unlock input on the first decrement to 29 ($88:86F1).
- Feed `DefeatComplete` once after $84:A66D. On `EndRefight`, retire the body and release its enemy slot. Stage 11 gate #24 at (1016,392) needs an empty room. Verify `ClearGate.OnThink` restores camera right 1280 and records checkpoint 2, camera (1024,256).

## Weapon receiver and player contact

- $88:870A runs the action before the weapon scan. Introduce a post-action hook in `Step` and set `OwnsWeaponCollisionPass`. Preserve the projectile's ordinary impact on zero damage. Suppress weapon checks while hidden and on the first revealed update, even when `BodyContact` resumes.
- Resolve assembly $23 at $AF:B44B. $86:C71F maps frames to boxes at $86:C751. Frame 0 uses center (0,1) and radii (11,14). Frame 4 uses (7,-5) and (11,17). Return local coordinates from `GetHitbox` for a single mirror.
- Resolve native X1 `INativeWeaponAttack` columns in `GetWeaponDamage`. Row 6 at $86:F013 gives semi/full charge 1/2 and ordinary/charged cutters 3/4. Both cutter columns $0D/$16 set `BoomerangCutter`. Give lethal hits priority and debit HP once.
- $88:877B leaves 59 ticks on hit. The controller permits the resolved value 127 during recovery for column `1B` ($86:EFB6). Preserve the visibility guard and avoid restarting the timer in `Boss.OnDamaged`.
- Body and tongue deal 4. Use phase and `TongueContact` to select the fixed ground box at $86:C77B or one of eight aerial boxes at $86:C77F. Keep targeting probes at $86:C79F separate. Test mirrored inclusive edges ($84:9C0E).

## Children, effects and audio

- Pass available capacity from the eight $1428 slots ($82:8358). Consume each `Result.Shots` once. Run `ShotBatch.Spawn` on the child's update after checking owner HP.
- Rain attempts a spike on tick 1 and every eighth tick. $87:835F requests effect 8 and two random bytes. Expose the second draw already consumed by `Spawn` for 7A/7B. Failed allocation consumes neither.
- $88:8EB9 fires from Y + 48 in descending order. Emit 79 once at the marker even if the first slot fails ($88:8F25). Both children deal 2. Spike and dart radii are (3,5) and (1,1) at $86:C2B3/B7. Preserve the first four mirrored dart poses.
- Pass predicted post-move visibility to `Shot.Step`. Honor its contact result even if `Removed` became true that update ($87:83E4). Test owner death before initialization and the last contact before retirement.
- Precache X1 Common and call `PlayNativeSound` for 76 on appearance and cloak changes, 7C on tongue start, 0C on fill and 13 on damage. Preserve odd-tick color progression ($88:8D2F) separately from `Hidden`.
- Use `PrecacheNativeMusic` and `PlayNativeMusic` for 2E ($88:8598), 1E ($88:86EC) and refight return 1C ($88:8D00). Honor $1F26 on the first two. Audit requests with `NativeMusicRequested` and `NativeSoundRequested`.
