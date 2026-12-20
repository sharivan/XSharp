# X1 Armored Armadillo integration

The [packaged encounter tests](../review/armored-armadillo/README.md) record which parts of this source contract have been exercised.

## Room admission, events and camera

- Type 3 ID `14/00`, flags 4, reaches `$83:B144` via `$80:FA2B`. Registration lives in `X1BossesModule.Register`. The sandbox's `original_object` path uses `BaseEngine.AddObjectEvent` and checks content before `AddArmoredArmadillo`. The legacy `boss_armored_armadillo` alias also uses the content registry.
- `03.xlevel` event 118 places the body at (5328,2568). Checkpoint 2 starts X at (4992,2560) with camera (4864,2560) between doors 109 and 114. Door 114 at (5112,2663) locks camera left to 5120. Event 115 changes object tiles to 8 both ways.
- `11.xlevel` event 7 places it at (464,520). Door 4 at (248,663) locks camera left to 256. Event 5 limits camera bottom to 736. Event 6 at X=256 selects object tiles 1 forward, 0 backward. Both placements start 208 pixels right of the locked left edge.
- Both entry doors have `secondDoor=true`. Resolve the room before `BossDoor.OnEndClosing`. The legacy factory immediately overwrites `Engine.Boss` and binds stage victory. The live fortress actor claims the room with `IsDoorRematchAt` and `TryBeginPlacedBoss` before the ordinary spawn.
- `$83:B151..B2E7/$84:AAD3` require `ArmoredArmadilloInput.Refight` on 11. A cleared 03 returns `Retired` before combat. Avoid acquiring a permanent lock there. Count admission in the 60 updates and use gameplay parity for `OddGameplayTick`. Mirror controller HP to the HUD without starting a second fill timer.
- After rematch defeat, notify the host once. Gate 8 at (504,648) needs an enemy or regular slot present before its first empty check. `ClearGate.OnThink` then waits 60/10/10 ticks without rechecking, extends `CameraRight` to 768 and records checkpoint 1. Re-entry at that checkpoint sets the left limit to 512. Event 9 changes tiles to 2.

## Weapons, contact and immunity

- Body damage is 6 (`$83:B1F1`). Select `GetHitbox()` by `RoundBounds`. Round `$86:C945` uses center (0,0), half-extents (15,13). Upright `$86:C94F` uses (0,-1), (16,19). `Ball` clears one update before the opening bounds change at `$83:B5A9`. Touching edges count at `$84:9C0E`.
- Own the pass through `Enemy.OwnsWeaponCollisionPass`. At `$84:9B43` the first eligible overlap wins, even on reflection or immunity. Use `CheckOriginalWeapons(stopAfterContact: true)` for this receiver. For `HitFromRight` use negative attack X velocity or, at zero velocity, attacker X at least boss X (`$84:9EA4`).
- Filter `INativeWeaponAttack` by X1 and `UsesOriginalWeaponDamage`. At `$84:9E10/$86:EF37`, protected row `$86:EFB9` reflects except columns `1B/1C` for 127/16. Exposed `$86:F0A9` gives 127/1. Pass those as `Piercing` with `OtherDamage`. A blanket `HitResponse.REFLECT` would bypass the exceptions.
- Only columns `01..03` qualify for a guarded Buster counter (`$83:B343`). Route lemons `00/06` as `Other` with exposed damage 1/2. Electric Spark `0C/15` deals 3/6 and can trigger armor loss. No dedicated X1 Electric Spark class was identified.
- `$83:B30D` decrements immunity before contact. Keep HP and the 60/180 timers in `Step` and avoid a second debit or `Boss.OnDamaged`'s 68-frame default. Use `ClaimedThreat` even when the guard roll fails.

## Children and sound

- Supply `FreeShotSlots` from `SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool`. Reserve each `Shot(i)` in order. `$83:B7DB..B803` attempts directions 8 down to 1. A failed slot truncates the burst.
- Shot `04` moves on initialization (`$83:B93B..B9C7`). Resolve contact at the moved position with centered half-extents (6,4) from `$86:C959`. Straight/radial damage is 4/6. Release the slot when `ArmoredArmadilloShot.Advance` returns null.
- `$83:B6D2..B731` attempts small effect `10/0F` only after successful projectile allocation. Request sound `33` on `Fired && !Radial` even when no slot is free. Counter setup and release request `4E/02` (`$83:B7A0/$83:B811`).
- Roll and ricochet impacts request `48` (`$83:B4A7/$83:B541/$83:B54A`). At `$83:BB38..BBD1`, draw one shared nibble before four fragment attempts, two more per success, then attempt `22/00` only after four successes. Preserve that order before the wall decision.
- On `ShedArmor`, attempt effect `2B` variants `22` down to `1E` until failure (`$83:BACA..BB37`). Check `FindFreeX1SmallEffectSlot` and `EmitX1SmallEffect`. `ArmadilloFragment` handles the muzzle flash and the two groups of 2B variants used here. Damage and shock marker request `13/47` at `$83:B39C/$83:B8E3..B8F8`.
- Extend `X1ArmoredArmadilloControlTests` with rematch gate occupancy, opening hitbox timing, exhausted shots and `NativeSoundRequested` assertions. Static review leaves live collisions, room traversal and the reported optional skip unverified.
