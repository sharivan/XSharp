# X2 Morph Moth integration

Use the USA revision `637079014421563283CDED6AEAA0604597B2E33C` and `XSharp.LevelSandbox/Assets/Levels/X2/`. Addresses and IDs are hex. Map record indices and stage numbers are decimal. This is a static integration plan for `MorphMothControl`.

## Choose one room and one owner

- `events/native.json` places type 3 event 3B, variant 0 at `01.xlevel` #158 ($1480,$0710) and `12.xlevel` #22 ($0480,$0510). Use these positions in package tests. Controller fixture coordinates are synthetic.
- Register 3B in `X2BossesModule.Register`. Use `Engine.Entities.Create<T>`, `SpawnOnCameraColumn` and `Place(respawnable: false)` like `OverdriveOstrich`. Create the 4B successor from `ReplaceWithMoth` only. Preserve the encounter owner, health gauge and the single defeat callback.
- In stage 01, doors #150 and #157 at ($12F8,$07A7) and ($13F8,$07A7) target camera left $1300 then $1400. `$81:E0BD/E0EC` wait for equality. Checkpoint 4 starts at ($1300,$0700). Wait through `Player.CrossingBossDoor` before `TryBeginPlacedEncounter(false)`. `BossDoor.OnEndClosing` can leave input locked when `BaseEngine.StartBossBattle` finds no Boss. Accept that door lock and release it via `Boss.OnStartBattle`. An early Boss assignment risks a second spawn.
- Stage 12 has a hub checkpoint and no boss doors. Route the active destination before `TryBeginPlacedEncounter(true)`. The type 1 event 40 transport selectors 1..9 still need a host service. Loading the hub alone must leave the fight inactive.
- Supply `Initialize` whole pixels and the ordinary stage 1 completion state from `CampaignContext.DefeatedMavericks` and `HasNativeStageExitWeapon`. `$03:AAA5..AAD8` tests stage 12 before $1FBF bit 6. `$03:AADD` waits on $0040. Use `Inputs.Loading` for that gate and leave the stage 01 load request out of the rematch.
- `$29:8D76..94` commits $1FBF=$FF and $1F36=1 normally. In a rematch, `$08:E2F1` sets $1FB4=1 and $1F36=$80, then the caller sets bit 0 of $1FD9. `BaseEngine.OnRematchDefeated` only clears the boss and locks. Handle progress and hub return separately.

## Resolve the receiver before contact

- `$03:ABCD` and `$29:890C` test weapons after the action, then player contact. Add an ordered hit resolver inside `Advance`. Use `OwnsWeaponCollisionPass`, `Weapon.CanHit/Hit`, `OnTakeDamage` and `GetWeaponDamage` from the Ostrich adapter with this ordering. Feed one accepted damage amount to the controller. Synchronize engine HP once.
- `$08:DA9B` maps row 16 via $06:F3A4 to $06:F6DB. For an X2 `INativeWeaponAttack` in native mode, use the 38-entry index. Default damage is 1. Hex indices 03 and 16 give 2, 04 gives 16, 07 reflects, 0E/17/23 give 3/6/3, 24 gives 7 and 25 gives 127.
- Set `Weakness` only for 0E, 17 or 23 (`$03:B623`, `$29:8924`). `$03:B4F8` ties cocoon burn recovery to the script and slice 5. The adult countdown decrements before collisions at `$29:8D96`. Expose receiver state independently of visible blinking.
- Reuse `OverdriveOstrich.Response` for row 00 (reflect all) and 05 (04 gives 8, 1D gives 1, 07 reflects). `$03:AD63` switches to 00 for roll, `$03:AE66` restores 16 and `$03:ABEE` returns to 00 during transformation. The 60-update recovery still permits specific weapons.
- `$06:D300 + 10 * Shape` gives centered cocoon radii 10..17. Contact damage changes from 4 to 8. The adult descriptors $06:D5FD/D607/D611/D61B give (center X,Y,radius X,Y) of (-4,7,11,22), (-4,8,11,16), (0,7,25,10), (-4,2,14,31). Mirror X per `$08:D865`. Terrain starts at offset +5.

## Link the cocoon and open the roof

- `AddLink` ($03:B330) creates effect 2D. $03:B497 selects the last live link of twelve. Feed `AnchorX/Y` and signed `ReleaseHorizontal/Upward` using the high angle byte and lengths $0800/$0400 at $03:B3FF/B432. `X2Cx4Geometry` is internal to Enemies.X2. Expose a shared projection helper.
- `RequestThread` ($03:AE33/B0DF) needs actor 13 in the $00:DA7D pool. $1F55 gates readiness and $1F56 supplies `ThreadLength`. Clear link references at $03:B463. Ground contact after motion matters at $03:B0AD. Retain the 12 HP minimum at $03:B05D and transfer HP once at $03:B29E.
- `RoofPair` ($03:B16C, $06:D360/D380) runs eight steps i=0..7. Patch ($1478−16i,$0708) and ($1488+16i,$0708) in 01. Subtract $1000 X and $0200 Y in 12. $2A:A811 writes two cells vertically per side. Call `Layout.SetMapLocal` with `GetMapByID` to preserve shared templates.
- Stage 01 left selectors are 2,1, five zeros,5 and right selectors seven zeros,6. $04:DE24 maps 0/1/2 to 000/048/049 repeated vertically, 5 to 285+2AF and 6 to 161+162. Stage 12 uses seven zeros then 1 left or 2 right. Map 0 to 000 twice, 1 to 10D+10E and 2 to 0EF+10F.
- Check the 14 middle columns open through the $3B divider. Stage 01 divider/floor/upper ceiling rows are $700/$7C0/$600. In 12 they are $500/$5C0/$410. Resolve `Contacts` and `CorrectedX/Y` after motion ($08:CD5E). Only on Sweep wall impact sample `TileBelow` at (X,Y+48) via `ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)`. At $29:8A90, values ≥$33 bypass the draw. Consume randomness on `ReadRandom`.

## Service offspring and sound

- `Shed` ($03:B2D1) and `SpinShot` ($03:AF45) use projectile 22 variants 0 and 2. Share the eight $00:DB1C slots with `Scatter`. Skip failed allocations. $29:C7BA gives 3 HP, contact 2 and centered radii 4. Spin uses polar magnitudes $C0/$800 for offset/speed. $29:C879 checks owner overlap before motion and subtracts 4 from scale when ≥$0A00. Feed this back via `Inputs.Scale`.
- `Scatter` ($29:8A11/8DE9) requests 23 every eight frames. $29:C8B0/C8FE falls two pixels per update with a centered 10x10 box, contact 2, no weapon scan and effect 10 variant 23 every 16 ticks. Use `INativeProjectileContact`. Ray damage instead comes from `HitPlayer(2)`. Respect $0A62 at $29:8C64 and the angle rejection at $29:8E45.
- `SplitShell` ($03:B23B) requests two 37/2 effects. Wings 10/21 use service 1E at $29:8878. Sync pose at $29:8DB9 and remove at $29:8D61. Track effects independently from projectile slots.
- Map `Begin` and `StartFight` to music 27 and 1A ($03:AAC5/AB9A). Precache Common and Overlay-5A ($03:AABF). Mirror `OverdriveOstrich.PlayCue` through `Engine.PlayNativeSound` with deduplication disabled for 15,21,22,23,5F,70..74. Route 15 to channel 0. Preserve repeated impact 22 and the post-increment 71 gate at $03:B025.

Extend `X2MorphMothControlTests` with package-backed roof edits in both rooms, a rejected child allocation, interrupted thread release and one defeat notification across both forms. Bank availability, transport and live collision parity remain unverified.
