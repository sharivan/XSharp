# X2 Crystal Snail integration

Static review of the supplied X2 USA image and XSharp.LevelSandbox/Assets/Levels/X2 packages.
Addresses are hexadecimal bank and offset. Stage numbers and map coordinates are decimal. See the [stage 06 report](../review/crystal-snail/README.md) for current integration tests.

## Placement, camera and room service

- Register OriginalGame.X2 event $1D, variant 0 in XSharp.Bosses.X2/Module.cs. The type 3 entries in events/native.json are 06 #125 (5584,512) and 12 #2 (208,1056). Ignore type 2 #103 in 06 despite its ID.
- The ordinary route uses CreateBoss<CrystalSnail> and defers admission to the door. A future stage 12 host needs Input.Rematch and a separate room ownership check. CrystalSnailControl has no Initialize, so create a fresh control on spawn.
- In 06, doors at X 5112 and 5368 straddle checkpoint 3. BossDoor.LockDestination shifts left scroll through 5120 and 5376 and preserves the vertical cap 736. Wait for the second crossing to finish before sampling Engine.Camera.LeftTop.
- In 12, the starting camera (0,768) shares the placement column. Require the rematch transfer into the target room before admission. No boss_door in this package will do that automatically.
- $07:B4A3 masks camera coordinates with $1F00 and adds 208 to X. The two entry positions are (5584,512) and (208,1024). Using the rematch event's Y directly starts 32 px too low.
- $08:E2DF selects stage $0C. $07:B3EF reads $1FBB bit 6 on regular entry, while $07:B41E independently waits for $0040 == 0. Map AlreadyCleared to stage 6 ownership and keep RoomBusy independent of Player.CrossingBossDoor.
- Reserve the encounter before BeginRoom. Project control health with InitializeHealth and HealthHUD.Visible. BeginFight should call Boss.OnStartBattle once. Boss.OnThink already calls NotifyDefeated at explosion completion, so guard against a duplicate event on DefeatFinished.
- At $07:BD52 regular victory sets $1FBB to $40. Rematch goes through $08:E2F1 and sets $1FD9 bit $20. Keep AwardCrystalHunter and FinishRematch separate. BaseEngine.OnRematchDefeated unlocks the player but supplies no return transfer.

## Damage ordering

- $07:B5DF..B623 runs behavior first. Add a post-route contact callback to CrystalSnailControl.Fight before it consumes Damage. Follow OverdriveOstrich.ResolveContacts and OwnsWeaponCollisionPass so neither the engine nor the controller debits HP twice.
- Process attached armor first with row 0. The 16-bit BIT $39 reads bit 6 of $3A and selects between $06:C628 and C614. Omit armor when Separated and omit the exposed receiver when Sheltered. Keep armor push separate from damage.
- Combat box tuples are (center X,Y, half width,height). C628 gives (6,-4,11,16), C614 (0,0,12,16), C61E (-3,4,12,18). The exposed terrain box at C61E + 5 is (0,0,18,22). Check mirroring on facing changes.
- $08:DA9B indexes $06:F3A4 with INativeWeaponAttack.NativeWeaponIndex. Ordinary row 7 ($06:F514) gives $0D → 3 and $16 → 4. Either dislodges attached armor on an accepted body hit. Row 0 ($06:F456) reflects every index.
- HurtTicks selects row 5 ($06:F430). $04 still deals 8, $1D deals 1, $07 reflects, others deal zero. Bypass Boss.OnDamaged's blanket invulnerability and keep reflection distinct from zero damage.
- $07:B666..B68D decrements the newly assigned 60 or 120 ticks on the hit update. Test that edge and $07:C007's two-point wall impact competing with a shot.

## Child and audio services

- $07:BAA2 queues $42 before $07:BEC7 requests projectile $0B. Process Burst.First, Second and Third in order, keeping the cue and stopping at the first unavailable slot. See OverdriveBlade.Launch, Engine.Entities.Create and INativeProjectileContact.
- $07:BF9D records detached shell $0D at $1F56. Keep an EntityReference through $07:BFF9 and feed its integer X and landed flag back via Input.Detached. Resolve allocation failure before allowing pursuit to read an absent shell. SeekShell requires a landed shell on even frames.
- $07:BF68 requests effect $10/$0F for 90 ticks via $00:DA97. $07:C021 requests $10/$10 on even frames and issues $0B every 32 before allocation. Keep effect allocation independent of shot capacity.
- $07:BB3C / BF57 pair StartSlowTime with $44 and projectile $0C. BF19 issues $45 on SlowPulse. Both sound commands bypass Cue and SecondCue. Preserve those two output cues in order as well.
- $00:8549 queues centered audio and $00:851E computes pan. Both join at $00:8550. PrecacheNativeSoundContext and PlayNativeSound in Engine/NativeSounds.cs expose delivery via NativeSoundRequested. Verify the bank before selecting an overlay.

## Terrain and scheduling

- Read ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData as in OverdriveOstrich.MaterialAt. The 16 px cells in scene 65 of 06 bound empty space to X [5392,5616), Y [528,704). The left wall changes from $3B to $3D for Y [656,704).
- Scene 68 of 12 bounds empty space to X [16,240), Y [1056,1216) with $3B walls. Both entries begin within ceiling cells. Respect SweepTerrain and the entry delay. Verify the closed-door material after crossing.
- Return corrected Motion on the following update. The initial drop brakes naturally when the upward high byte reaches zero. The terrain helper retains the incoming speed for each bounce. Sweep the final Dive position even on a transition tick.
- Schedule SlowWorld only when requested on an odd frame after decrement with SlowTicks remaining. Engine/NativeCrystalHunter.cs models the player's charged effect. The room owner exposes the next player and weapon hold through ICrystalTimeSource. The boss continues to advance while the latch is active.
