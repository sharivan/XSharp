# X3 Blizzard Buffalo encounter integration

Static review of the supplied US revision `B226F7EC59283B05C1E276E2F433893F45027CAC` and local map packages. Extends `docs/bosses/review/X3-BlizzardBuffalo.md`. The current `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs` models body dispatch. Event `$52` still needs a runtime adapter. No gameplay validation.

## Map admission and camera

- In `XSharp.LevelSandbox/Assets/Levels/X3`, `02.xlevel` record 124 places type 3, `$52/00`, flags 4 at (6048,880). `12.xlevel` record 75 places the same role at (3456,1152). Both `events/native.json` entries have matching `original_object` entities.
- `LevelEntityLoader.cs` routes both through `BaseEngine.AddObjectEvent` and `Content.TryCreate`. Add `OriginalGame.X3, 0x52` to `X3BossesModule.Register`, accepting variant zero. Pass the original placement and `engine.CurrentStage == 12` to `BlizzardBuffaloControl`.
- Stage 02 checkpoint 2 starts at camera (5632,768), between doors 111 and 121. The second door at (5880,919) carries subtype `$86`. Match `BossDoor.LockDestination` to `$81:E199/E1C8`, which sets both horizontal limits to 5888 and waits for scroll equality.
- Feed `Engine.Camera.LeftTop` and player world coordinates to `Advance`. With settled camera (5888,768), `$03:C914..C93E` gives (6208,911), then `$03:C980..C999` brakes at X 6080 after 64 unobstructed movements. Preserve the stored speed while stopped.
- `$03:C8A1` tests `$1FC8` bit 6 for ordinary clear ownership. The refight waits for `$09DA` to clear. Translate `RequestRematchSetup` to setup 05 at `$03:C8E6` via `$00:B1DC`, then await `$40` at `$03:C8F0`.
- Stage 12's second door at (2552,1079) serves another room. Activate only the selected teleporter destination. The exact rematch viewport and activation order remain unresolved. Adjacent `$58` at (3200,1152) is a separate encounter.

## Weapon and body contact

- `$03:C9F7` runs `$02:DF64` before dispatch and `$04:CB74` after it. Gate weapon scans on visibility, HP and the `$30` flag. Columns `$0C/$15` terminate the scan at `$04:CBA2`. Decrement the flash timer once per combat dispatch.
- Map `INativeWeaponAttack.NativeWeaponIndex` through `Boss.GetWeaponDamage` and `Enemy.OnTakeDamagePost` to one `AcceptedHit(HealthAfter, WeaponColumn)`. Integrate accepted hits after motion. The current caller must precompute the hit, so add a post-motion hook before `ApplyHit` if collision uses corrected bounds.
- `$04:CEDC` indexes `$06:E4A5`. Rows `$13/$01/$0D` resolve to `$06:E771/E641/E667`. Normal weakness columns `$08/$11/$1E` give 3/3/4, saber columns `$02/$04/$05` give 16/8/4. Preserve zero and the `$80` special response at `$04:CFEC` separately.
- Surviving hits select row 1 for 60 updates at `$03:CA8A`. Stagger completion reloads 90 at `$03:CD3A`. Beam transitions overwrite both the current and saved receiver. Consult `Receiver` even during `FlashTicks`. Test the last protected and first vulnerable updates with actual weapon arbitration.
- `$03:C93E` installs `$06:EA8D`, center (0,0), half extents (34,32). `$04:CC5C` includes exact edge contact with facing-adjusted centers. Use it for `GrabContact` at `$03:CC53` before wall correction. Keep ordinary damage at `$04:CB31` separate.

## Shards, beam and audio

- Bridge `Result.RequestHelper` to effect `$1C/00` at `$03:CDB1`. `RequestTrail` follows `$03:CDE0` every fifth movement update. Create projectile `$20` only for `Shot.Allocated`, retaining the parent link from `$03:CE9B`.
- `$08:9D00` sets shard horizontal velocity to `6 × (playerX − launchX + AimOffset)` subpixels, upward velocity to `$0600` and gravity to `$40` before movement. Use the actual player X when the child initializes.
- `$08:9DB7..9E39` tests floor before walls. Shift by eight pixels down or toward the contacted side, then switch selector 5→6 or 7→8 at the end marker. `$08:9E3C` requests five `$2B` fragments. Call `RetireShard()` once at `$08:9F5E`. Exclude beams and forced cleanup at `$08:9F56`.
- `$08:9D47` starts beam selector `$0C` and helper `$1C/02`. Its end starts `$0D` with cue `$72`. Advance the leading edge by four pixels per update. Start the trailing edge when the parent's `$1F56` leaves 2.
- `$08:9F91..A0D6` clips a 48-row window to `$1700..18FF` or rematch `$0D00..0EFF`. Request `$1C/04` on qualifying player contact. Clear the window on interruption and retirement.
- Use `Enemy.PlayNativeSound`. Match player-relative `$01:8000` for `DamageCue` `$21` and `$49/$71`. Match centered `$01:802B` for fill `$15`, throw `$70`, fragmentation `$2C` and beam `$72`. Keep the throw cue on allocation failure.

## Terrain, capture and completion

- Raw foreground collision `$3B` starts at Y 944 in the stage 02 interior and 1216 in the rematch sample. Entry centers Y 911 and 1183 leave one pixel above the floor. Query `Engine.World.ForegroundLayout.GetMapFrom` with `Consts.WORLD_OFFSET` as in `OverdriveOstrich.MaterialAt`.
- `$04:C0F7/C1E5` probes the moving side at Y offsets 0, −24, +24 before vertical correction. Resolve the proposed position for `SideContact` and `ResolvedOrigin`. The current `ProbeTerrain` result arrives after `Advance` consumed both values. A synchronous resolver at `Probe` would avoid a one-update lag.
- `$03:CC42..CC67` branches to the wall probe on zero player HP. `GrabRun` skips capture and still probes for a wall in the same update. See `GrabRunSkipsCaptureButStillProbesTerrainWhenPlayerIsDefeated`.
- At `$03:CF4D` turn both actors on the outer half (split X 6144 or 3584). Apply `HeldPlayer` before terrain correction. Respect `Capture`, `TurnPlayer` and `Release` even if stagger interrupts a carry. Check five struggle samples in the 30-count window against simultaneous wall impact.
- Use `Boss.TryBeginPlacedEncounter` for one admitted room owner. Drive the HUD from controller HP, `LockPlayer` and `UnlockPlayer` through the introduction and `OnStartBattle`. Keep the controller's music requests separate from the default boss soundtrack.
- `Remove` covers rejection. `StartDefeat` needs an external completion path because `Phase.Defeated` returns immediately. `$03:CD8F..CDAD` distinguishes stage clear from refight return through `$04:D8E1` and `$1FDA` bit 1. Test exactly one progression notification in either case.
