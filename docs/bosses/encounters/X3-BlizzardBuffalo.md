# X3 Blizzard Buffalo encounter integration

The optional X3 module now handles event `$52/00` in the stage 02 package.
The [body](../../../XSharp.Bosses.X3/BlizzardBuffalo.cs) uses the existing
[controller](../../../XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs).
The second door admits it on the next scheduled update. Its own sequence
requests songs 27 and 1A. No extra X1 introduction delay or track precedes entry.
The exported event and camera lock already carry the required geometry.
Rebuilding the map needs no edits to the package.

[Review notes](../review/X3-BlizzardBuffalo-details.md) cover contact, terrain,
capture, projectile receivers, visual effects, shake and sound banks. The
[controller review](../review/X3-BlizzardBuffalo.md) identifies the source
routines in US revision `B226F7EC59283B05C1E276E2F433893F45027CAC`.

## Packaged regression

Run `XSharp.LevelSmoke X3/02.xlevel 2 --blizzard-buffalo` with the Sandbox
content and asset arguments used in `tools/Test-Regressions.ps1`. The test
walks from the second checkpoint through the door. It checks the scrolling
limits, boss entry, 32 HP over 66 updates, first rush and recovery. It
restores a save during the rush and compares the remaining motion,
controller, pose, HUD, player, camera and RNG samples. A separate branch
selects a grab, saves while X is held and checks release on God Mode.
A volley branch verifies that an overlapping shard takes three HP of
damage before the shot reaches the body. At 16 HP a separate save lets
the test position X and force the low-health beam choice. It checks two
32 → 29 → 32 cycles on the emitter, beam growth, freeze, forced teardown
and return to the saved fight. Native sound requests cover fill, impact
and throw. Music requests cover the introduction and battle.

The victory probe places normal X3 shots inside the exposed body with
God Mode protecting X. It checks live ice, HP and a single victory notification.
It uses controlled inputs and snapshots. Full original movie parity and
live rendering remain unverified. The supplied sheet reuses three body
cuts and one movement effect. The beam uses a repeated sprite strip.
The common explosion sequence and stereo panning still need comparison.

Stage 12 remains separate. Its other door cannot own this fight. Until
the teleporter handoff has been established, its event stays dormant.
The notes below record the original integration requirements.

## Map admission and camera

- In `XSharp.LevelSandbox/Assets/Levels/X3`, `02.xlevel` record 124 places type 3, `$52/00`, flags 4 at (6048,880). `12.xlevel` record 75 places the same role at (3456,1152). Both `events/native.json` entries have matching `original_object` entities.
- `LevelEntityLoader.cs` routes both through `BaseEngine.AddObjectEvent` and `Content.TryCreate`. The module accepts variant zero and defers the fortress encounter.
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
- `$04:C0F7/C1E5` probes the moving side at Y offsets 0, −24, +24 before vertical correction. Resolve the proposed position for `SideContact` and `ResolvedOrigin`. The host supplies a synchronous resolver inside `Probe` so contact is available before this update makes its wall decision.
- `$03:CC42..CC67` branches to the wall probe on zero player HP. `GrabRun` skips capture and still probes for a wall in the same update. See `GrabRunSkipsCaptureButStillProbesTerrainWhenPlayerIsDefeated`.
- At `$03:CF4D` turn both actors on the outer half (split X 6144 or 3584). Apply `HeldPlayer` before terrain correction. Respect `Capture`, `TurnPlayer` and `Release` even if stagger interrupts a carry. Check five struggle samples in the 30-count window against simultaneous wall impact.
- Use `Boss.TryBeginPlacedEncounter` for one admitted room owner. Drive the HUD from controller HP, `LockPlayer` and `UnlockPlayer` through the introduction and `OnStartBattle`. Keep the controller's music requests separate from the default boss soundtrack.
- `Remove` covers rejection. `StartDefeat` needs an external completion path because `Phase.Defeated` returns immediately. `$03:CD8F..CDAD` distinguishes stage clear from refight return through `$04:D8E1` and `$1FDA` bit 1. Test exactly one progression notification in either case.
