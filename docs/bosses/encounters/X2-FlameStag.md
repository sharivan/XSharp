# X2 Flame Stag integration

## Ordinary X2 defeat palette

The regular encounter calls the shared task at `$00:93A8` with `$1F72` clear.
The timeline below comes from the X2 CPU tests reviewed at research commit
`3710007c`. A count measures requested waits since the task first ran.
The boss adapter sees the completed step after the base increment, so its
counter is one higher. Rendering the same step again consumes no time.

| Count | Tile words 0–127 | Object words 192–255 | Status at end |
| --- | --- | --- | --- |
| 0–62 | Raise blue every two counts starting at 2 | Same | 1 |
| 70, 80, 90 | Two counts of white each | Same | 1 |
| 94–154 | Raise green every two counts | Hold | 2 |
| 162, 172, 182 | Two counts of white each | Same | 2 |
| 186–246 | Raise red every two counts | Darken all channels to black | 3 |
| 308–368 | Hold white | Raise all channels to white | 4 |
| 488 | Last hold | Stop drawing body and request cue 29 | 5 |
| 489–520 | Restore from saved colors plus 31 down to 0 | Same | FF |

Selected instructions and data flow

```asm
00:93A8  STZ $0058      ; Clear the shared status on entry
00:93B7  MVN $00,$7F    ; Save $0300..03FF at $7F:A400
00:93C3  MVN $00,$7F    ; Save $0480..04FF at $7F:A500
00:93D0  JSR $816B      ; Wait two counts per ramp step
00:93E1  JSR $9545      ; Saturate each five-bit channel
00:93FC  JSR $95FA      ; First group of three pulses
00:9424  JSR $95FA      ; Second group
00:9453  JSR $95A3      ; Clamp the actor subtraction to zero
00:949C  INC $0058      ; Release $2A:C02C at status five
00:94AC  JSR $951D      ; Restart each restoration step from the snapshot
00:94CF  SBC #$0421     ; Subtract one from each component of the delta
00:94DB  STA $0058      ; Publish FF after applying the zero delta
```

XSharp keeps the two tile planes in separate textures and filters the four
participating object banks plus the boss atlas. The unmodified palettes
remain available to menus and HUDs. The optional `X2DefeatTiles` array in
the palette save extension carries both pre-effect tile ranges through
reload or device recreation. Older states fall back to the restored live
colors. The body uses its existing indexed atlas.

`X2DefeatPaletteTests.cs` compares the direct calculation to incremental
channel updates for 32 starting colors at each of 521 counts. The DX9
Flame Stag test checks a 32 by 32 grid inside the arena at 20 distinct
counts plus a repeated sample across a save restoration. These are
regional color checks. Pixel parity with the console remains unverified.
The alternate task at `$2A:D8B2` with nonzero `$1F72` can exit at status
four on count 246 and needs its own caller before enabling that route.

Static review of the supplied X2 USA image and XSharp.LevelSandbox/Assets/Levels/X2 packages.
Addresses are hexadecimal bank and offset. Stage numbers and map coordinates are decimal. This pre-integration survey is complemented by the [stage 04 implementation and validation](../review/flame-stag/README.md).

## Placement and room ownership

- Register OriginalGame.X2 event $38 variant 0 via X2BossesModule.Register. Only two of the 13 events/native.json lists place it, 04 #103 (3456,408) and 12 #23 (1408,1176). Keep event $33 separate.
- Use CreateBoss for the ordinary stage. Reserve Boss.TryBeginPlacedEncounter(rematch) for a teleporter-owned rematch. BaseEngine.TryBeginPlacedBoss selects OnRematchDefeated or OnBossDefeated. Avoid duplicating the placed body when the door opens.
- In 04, doors at (3064,407) and (3320,407) flank checkpoint 2. Its camera starts at (3072,256). BossDoor.LockDestination shifts the horizontal bounds and preserves vertical scrolling. Read ArenaTop from Engine.MinCameraPos.Y ($1E78) on each update. The scrolling view origin $1E60 serves the visibility check.
- Event 104 maps to trigger_camera_lock in entities/entities.json. The serialized boudingBox starts at (3328,624), size 256×32. BaseEngine.SetCameraConstraints receives X 3328..3584 and Y 256..768. Distinguish these world bounds from a camera-origin clamp.
- In 12 the only checkpoint starts at camera (0,768), with bounds X 0..256 and Y 256..992. There is no boss_door or camera lock. The host must transfer to the rematch room before activation.
- $04:BEB4 checks stage $1FAD, player state $09DA and $1FC9 bit 6 via the $08:E2DF rematch gate. $04:BEE7 invokes $00:AD18 with $1F18 = 5 outside rematch. $04:BEF8 waits on $0040. Keep PlayerBusy, AlreadyCleared and Loading independent.
- Project HealthTick through InitializeHealth and HealthHUD.Visible. UnlockPlayer should call Boss.OnStartBattle once. Lethal damage can signal ReleasePlayer and LockPlayer together. Drop capture first and keep defeat ownership until the clear signal.
- Instantiate FlameStagControl with the stage byte. Step.Load starts Powered in the rematch and positions the body from PlayerX and PlayerY minus 128. Verify the last position write after $04:BF41 before deriving any correction from the placement.

## Contact and weapon arbitration

- $04:C0B6 calls $08:D752 before the weapon scan at $04:C0C6. Zero player HP suppresses that scan. Supply AcceptedContact even when contact damage is zero during the grab.
- Add contact resolution inside FlameStagControl.Fight after behavior selects Collider and WeaponDamageRow. A precomputed AcceptedHit can use stale geometry or miss the $04:C65E first-volley flash reset.
- Use Enemy.OwnsWeaponCollisionPass and OverdriveOstrich.ResolveContacts as the host pattern. $08:D79A scans weapon slots from $10D8 by $40. Verify simultaneous-hit order against this scan before relying on entity iteration order.
- $08:DA9B indexes $06:F3A4. Receiver 14 ($06:F61D) deals 1,1,2,2 for columns $00,$01,$03,$06. $08 and $11 deal 2 and cause recoil. Pass remaining HP to Hit, alongside native weapon index and direction.
- Receiver 5 ($06:F430) still accepts $04 for 8 and $1D for 1. Both rows reject $07 at $08:DB7D with cue $2A. Override GetWeaponDamage and Boss.OnDamaged so generic invulnerability cannot discard the special row.
- $04:CAC1 tests bit 1 of $09CC for flicker before decrementing Flash. Test 1 → 0 and defer OnBreak to the control's Defeat handshake. Bridge $0058 to DefeatEffectStatus and avoid a duplicate NotifyDefeated from Boss.OnThink.
- $06:D044/D04E/D058/D062 use (center X,Y, half width,height) for Standing (0,5,17,22), Air (0,-3,13,12), Dash (0,8,13,12) and Carry (0,-2,25,29). Keep GetHitbox independent of GetCollisionBox.

## Children, capacity and sounds

- $80:FA6B → $80:FB1A → $07:E838 dispatches projectile $1A. Subtypes $00/$02/$04/$06/$08 select DashFlame, RisingFlame, FirstShot, SecondShot and GrabFlame at E84B/E901/E977/EAA2/EBD4. See CannonDriverLightProjectile for INativeProjectileContact.
- $00:DB1C scans eight projectile slots from $1318. Feed AttackSlotsFull from that pool. $00:DAE5 uses fifteen enemy slots from $0D18 for linked $38 actors. Keep trail and shot allocation failures independent.
- $04:C923 follows the head flame owner through +$33 and offsets $06:D0CC. Store an EntityReference and honor SuppressHeadFlame. $04:CA0C selects group $59, pose 6 for the trail and attempts effect $26 at CA65.
- $7F:CD93 counts trails and both volley roles ($04:CA15, $07:E991/EABE). Derive TrailActive from all three. Remove each reference exactly once, including offscreen retirement or owner death.
- $00:851E cues are HealthTick $15 ($04:C060), PlayHit $21 (C0CE), PlayRush $74 (C49B/C5EF/C756), PlayShot $73 (C65A/C6B1), PlayCarry $75 (C7F8). $04:C87D issues $22 on the five-damage slam. $2A:C047 issues $29 at defeat status 5.
- Use PrecacheNativeSoundContext and PlayNativeSound in Engine/NativeSounds.cs. Check NativeSoundRequested for generic $20 and boss $21 ordering and verify the overlay for $73..$75 separately.

## Grab and terrain boundaries

- ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData gives interior X [3344,3568) and a $3B floor at Y 688 in 04. The left wall is $3D at Y [384,432). In 12 the interior is [1312,1504) and the $3B floor is Y 1472.
- All four terrain records have offset (0,5), radii (10,19) and inset 6. $08:CE4C resolves X first at X ±10 using Y +5, -8, +18. $08:CDE2 tests Y +24 at center, then X -10 and +10. Preserve Q8 fractions in Contact.
- $04:C848..C891 calls $08:CB5C at the moved center plus (0,40) before the 12 px fall clamp and floor correction. Test the raw nonzero material. FlameStagControl.Slam needs this post-move probe in place of an early SolidBelowGrab sample.
- Assert player release across Y 647 → 648 in 04 and 1431 → 1432 in 12. The four-pixel NPC lookahead admits descending contact at Y 660 and 1444. The body settles at Y 663 and 1447. Keep ReleasePlayer, SlamDamage and Shake independent and release control on interrupted grabs.
