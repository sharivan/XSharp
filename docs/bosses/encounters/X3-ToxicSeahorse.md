# Toxic Seahorse | X3 USA · $57

Static host integration notes for the supplied revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. Map indexes are zero-based.

The [stage integration](../review/toxic-seahorse/README.md) covers the ordinary
room. This study also records the separate requirements of the rematch.

## Room admission

- `X3/04.xlevel` native event #131 → entity #96 ($3C:E062), type 3/$57/00 at (6304,1152). Bind `original_object` via `X3BossesModule.Register` and `BaseEngine.CreateBoss<T>` for the normal room. Start `LevelSmoke` at checkpoint 2, X (6016,1024), camera (5888,1024), teleport delay 18.
- Pass #128 (object tiles 10 → 11), then door #129/$85 at (6136,1191). `BossDoor.LockDestination` adds 8 ($81:E199), requesting [6144,6400) × [1024,1248). Closing schedules spawn. Seed the controller at the placement for facing. `Enter` moves it to (6344,992).
- `X3/12.xlevel` #67 → entity #42 ($3C:FA71) shares (2944,1152) with $56/$59/$54. Door #54 stops at X=2560. The camera transfer and selector remain unbound. Require stage $0C, $1FE0 = $07 and $09DA clear before `TryBeginPlacedEncounter(true)` on `BeginRoom`.
- $13:E4D1..E594 gates `EntryReady` on $0040 clear and $0A03 bit 2, independently of the door's input lock. Normal clear ($1FBC bit 6) also writes $FF and increments $1F36 at $13:E9BF. Handle this exit explicitly to release the player.
- Mirror controller HP with `InitializeHealth`. Use `BeginFight` to call `OnStartBattle` once. Hand `BeginDefeat` to the common defeat sequence.

## Damage and receiver changes

- $13:E641 runs flash expiry before the action and $04:CB74 afterward. Resolve the first eligible overlap against the post-action receiver. Follow `Crablaster.OwnsWeaponCollisionPass` and X3 `INativeWeaponAttack.NativeWeaponIndex`. Add a callback before `ResolveHit` to avoid stale `AcceptedDamage` and double HP debit.
- Row $15 ($06:E7BD) gives normal/semi/charged/dash buster 1/1/2/1, saber melee/beam/attached 16/8/4. Stagger columns $0D/$16/$21 deal 3/5/1 ($13:E660). The first two are Frost Shield.
- $13:E685 switches to row $01 for 60 updates. Liquid ($13:E7B5..E891) changes touch damage 2 → 4 and row $15 → $0D until palette restoration. Both temporary rows block HP loss. $80 invokes the projectile response at $04:CFEC.

## Terrain and liquid

- Foreground openings are [6160,6384) × [1056,1216) and [2832,3056) × [1056,1216) on rematch. $06:ECE0 centers both boxes at (0,−2), half-extents (30,27). Test feet at Y+25, X and X±30, sides at Y−2, Y−25 and Y+21.
- The flat floor corrects center Y to 1190 ($04:BE95..BEA1), preserving fractions. Probe the proposed move via `ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)` inside `ResolveTerrain`. `Result.ProbeTerrain` arrives too late to supply that step's `Contact` and `ResolvedOrigin`. Floor $04 wins over sides $01/$02.
- $04:C620..C626 clears flight on floor correction. `Stagger` now consumes this contact and starts the 50-update countdown on the next update ($13:E973..E980). Supply the floor bit on the correction tick, even at a wall.
- Keep the actor alive through the +256 Y displacement for 120 updates ($13:E80B..E838). Preserve the page and fraction when replacing X's low byte ($06:ECEA). Poll palette every fourth update. $02:E016 succeeds only if channels already matched before adjustment. Persist palette progress across saves.

## Hostile $23 and cues

- $13:E9DC..EA66 requests subtype 0 or paired subtype 4. Feed `FreeProjectiles`, consume non-null `FirstShot` then `SecondShot`, and tag children with `INativeProjectileContact`. Flight needs a separate controller. Retire children on owner mode 4 ($39:A61C).
- $39:A590/A661 gives the single orb 16 HP and damage 4. After 12 script advances it waits for owner substep 6 or stagger, then launches at ±2. Side/ceiling hits emit two/four subtype-2 droplets ($39:A6A8..A737).
- Paired orbs start at ±4 ($39:A738..A95E). First rebound for index 0 uses horizontal magnitude 336/256 and upward 1152/256. Index 1 retargets X at 384/256.
- Audit X3 `NativeSoundRequested` for $15 fill, $21 hit, $42 landing, $70 dissolve, $71 return and $74 pair even with zero slots. Emit `Sound` and `HitSound` independently. Skip duplicate `Boss.StartHealthFilling`. Audio contexts, effect $10 ($39:A9AD), child timing and slot residue remain open.
