# Bubble Crab | X2 stage and rematch integration

Static review of the supplied US image (SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`) and Sandbox X2 packages. Addresses, IDs and cues use hex. Coordinates, row numbers, weapon columns and damage use decimal.

The [stage 03 integration](../review/bubble-crab/README.md) uses the existing second door. The rematch routing below is still provisional.

## Room admission and cleanup

- Both `events/native.json` and `entities/entities.json` identify primary 1E/00. Stage 03 #155 (`29:E286`) is (3968,663), after checkpoint #153 and door #154 (type 0, 07/85). Stage 12 #7 (`29:FD64`) is (384,1175), after #6 (type 1, 20/00). Keep the door logic on the ordinary route.
- In `X2BossesModule.Register`, the regular route calls `CreateBoss<BubbleCrab>` for variant zero. Stage 12 needs a separate teleporter route. Use `BubbleCrabControl.Start` with retained fractions. `07:C0BF` and `08:E2DF` test stage 12 and ordinary clear bit 40 at 1FBD. Resolve a cleared regular room before claiming battle ownership. Only the regular route requests 1F18=1 and `00:AD18`.
- Supply the live `Engine.Camera.LeftTop`. `07:C143..C168` uses the masked camera page, giving (4048,512) or (464,1088) on the expected pages. Event positions are activation points. `CameraBoundsController` distinguishes effective and requested bounds. Do not substitute a pending constraint for the current camera or equate it with the unverified 0040 wait byte.
- Allocate the linked 1E/02 barrier on `InitializeBarrier` (`07:C183..C197`). Use its own turn for `AdvanceBarrier`. Retain the reference through save/load. Mirror the body's HP and call `OnStartBattle()` on `ReleasePlayer`. Avoid starting another base fill or music timer.
- `07:CA51..CA6C`  After shared defeat, route `FinishStage` to 1FBD=FF and increment 1F36. `FinishRematch` calls `08:E2F1` and sets bit 2 of 1FD9. The engine's generic rematch handler only releases the player and clears the active boss.

## Terrain, water and decisions

- Both foreground archives have a floor at local Y=192 and 16-pixel side walls. Stage 03 page (3840,512) has a 16-pixel ceiling and a 3D door at X=3840..3855, Y=640..687. Stage 12 page (256,1024) has a 32-pixel ceiling followed by a 3F strip at X=272..495, Y=1056..1071. Include this strip in ascent tests.
- The terrain halves of `06:C644/C64E` are identical even when guard expands. Center (−2,0), radii (16,16), inset 12, mirror X when facing right. Flat resting origins are Y=687 and 1199. Sample `ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)`. Follow `08:CD5E` and the fraction handling in `OverdriveTerrain`, with Crab's dimensions. Return unsigned 16.8 positions and independent right/left/floor/ceiling bits 1/2/4/8 to `IHost.Resolve`.
- Neither interior has water tiles. `EntryEffect` requests small actor 1C/04 at `07:C19F..C1B1`. `00:F763 → 04:D924` selects `04:D971` for subtype 04. It starts at camera top + 240. `04:D9AA..DA2D` consumes `06:EA09` records and `EA49/EA53` target/speed tables, writing the moving line to 1F40. Check 7F:CD91 for retirement. The other 1C roles are visual.
- Feed this line to `Input.Waterline`. `07:C2A8` compares after motion. Integer Y greater than the line selects gravity 48 next turn, otherwise 96. Test equality and ±1 independently of `Sprite.Underwater`.
- At camera X=3840, the anchor is 3856. X=4048 is the first outer-right position and can index 16 via carry (`07:C38D`, `06:C658`). Preserve the second draw for `06:C678` even when the barrier must form first. Guard proximity is strictly under 24 pixels horizontally.

## Damage and defense

- `07:C29F..C33E` offers body contact before weapons. The active barrier has a separate receiver. `BodyProtected` skips body weapon hits only. Keep the first eligible overlap in native slot order using `OwnsWeaponCollisionPass`, `Weapon.CanHit` and `INativeWeaponAttack.NativeWeaponIndex`. Return null for reflection or zero damage. Feed remaining HP once on acceptance.
- Combat centers and radii facing left are (−2,0) ±(16,16) for normal, (−3,−13) ±(22,29) for guard and (0,0) ±(28,28) for barrier (`06:C644/C64E/C6A0`). Mirror X when facing right. Use inclusive integer edges (`08:D865`). Body contact deals 3 and barrier 2.
- `08:DA9B` via `06:F3A4`  Body row 8 at `06:F53A` defaults to 1. Columns 3,5,6,29 deal 2. Columns 4,10,19,36,37 deal 16,3,4,7,127. Spin Wheel 10 alone selects LongDash after hurt. Crystal Hunter 7 reflects on all three rows.
- Hurt row 5 at `06:F430` zeros other attacks except Shoryuken 4 for 8 and purple buster 29 for 1. The 60 counter reaches 59 on the accepted turn (`07:CA70`). Avoid blanket `Boss.OnDamaged` invincibility.
- Barrier row 11 at `06:F5AC` defaults to 3. Columns 1,5,6 deal 6. Columns 2,3,4,10,19,35,36 deal 12,9,16,127,127,7,127. Column 37 reflects. Either Spin Wheel breaks 35 HP immediately. Let the 12 burst turns finish before releasing protection.

## Children and audio

- Projectile 09 (`00:FAC5 → 07:E5D0`) has three roles. For 00, initialize at owner X±14 with 12 HP, damage 2, selector 18. The marker adds (±14,−6), selects 19 and launches with horizontal ±768, upward −256, adding 16 upward per movement turn. Feed `ShotDetached` from the child's secondary state. Preserve the failed-allocation path.
- Spread 09/04 (`07:E6CE`) has 3 HP, damage 2 and selector 13. Use each `RequestSpreadShot` vector, reflecting each impacted axis independently.
- Summon 25 (`04:A9CE`) retires if 09/06 allocation fails. Success increments 7F:CD90. The linked bubble (`07:E792`, selector 14, 3 HP, damage 2) follows the summon, releases protection on break or clear and decrements the count on removal. Use that count for `ActiveSummons`.
- `07:C0DC` requests overlay 5D and conditional track 27. Precache the confirmed catalog context before routing `Engine.PlayNativeSound`. Map challenge/health/hit/shot/barrier/guard to 75/15/21/3F/71/72 at `07:C21E/C271/C317/C7EA/CA21/CAF3`. Health uses channel 0. Respect the guard frame gate and successful shot allocation.

The packaged smoke checks stage 03, the waterline, damage and a save during burst. Terrain tests also probe the rematch floor. Live dispatch order, the 0040 gate, barrier visuals, summon trajectories, overlay naming and full-scene parity remain unverified.
