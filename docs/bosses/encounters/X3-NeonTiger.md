# Neon Tiger | X3 USA · $56

See the [stage 08 runtime and regression](../review/neon-tiger/README.md) for the subsequent implementation. The original controller and room review follows.

Static integration notes for revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. Map indexes are zero-based.

## Normal room

- `X3/08.xlevel` native #107 → entity #90, type 3/$56/00 at (7632,1408). Register `original_object` through `X3BossesModule.Register`. Use `BaseEngine.CreateBoss<T>` for the normal door so `StartBossBattle` schedules the single registered actor. Avoid a second camera spawn.
- Start `LevelSmoke` at checkpoint 2, X (7296,1280), camera (7168,1280), teleport delay 18. Doors #98/#105 at X=7160/7416 request scroll 7168/7424 via `BossDoor.LockDestination` ($81:E199..E1C8). At second closure verify [7424,7680) × [1280,1504).
- Seed `NeonTigerControl` at the placement for facing. $13:DD31 requires $0040 clear and $0A03 bit $04 before entry at (7632,1248). The door's input lock persists through introduction. Mirror HP via `InitializeHealth` and call `OnStartBattle` on the transition to combat.
- Normal clear tests $1FC4 bit $40. $13:E3A2 writes $FF and increments $1F36. Handle the cleared-room exit explicitly to release the player.

## Rematch portal

- `X3/12.xlevel` native #28, item $0D subtype 4 at (1192,1186), lacks an imported portal entity. Clear mask $06:D84D is $08. $01:EC4C..ECCB waits for ground, fixes both X scroll limits to $1E5D, and runs two 24-update phases.
- $06:D86D selects checkpoint 6, $06:D879 selects encounter $0B in $1FE0 and $1F36 becomes $80. The package exposes only checkpoints 0–2. Native record $06:AF2C gives X (2864,1024), camera (2816,1024), both X limits 2816. Add a separate transfer before admission.
- #61 / entity #39 shares (2944,1152) with #62, #63 and #67. Require stage $0C, selection $0B and $09DA clear ($13:DCE0..DD31) before `TryBeginPlacedEncounter(true)`. Verify entry (3024,992), rejection of slot $07 and completion bit $08 in $1FDA.

## Weapon and terrain passes

- $13:DE40..DEBF checks hits after the action. Add a callback there following `OverdriveOstrich.ResolveContacts`. Resolve against the current `Receiver` and debit HP once. $04:CEDC indexes $06:E4A5. Row $19 ($06:E855) gives columns $00–$05 values 1/1/16/2/8/4. Columns $0A/$13 deal 2/4 and trigger recoil.
- Guard ($13:DF00) selects $0D when $0A0B = 0 and $0A55 ≠ 0. Charge saves $01. Neither row permits positive damage. $80 invokes a projectile reaction at $04:CFEC. $02:DF64 restores the saved receiver before action on expiry. Use 60 updates after a hit, 240 at recoil start, 90 on landing. Avoid stacking `Boss.OnDamaged`'s 68.
- $06:ECA1 gives centered half-extents (20,24) for contact and (14,24) for terrain. Apply damage 3 only on `CheckPlayerContact`. Scene $35 opens [7440,7664) × [1312,1472), with left-door cells $3D. Rematch scene $0E opens [2832,3056) × [1056,1216).
- Resolve the proposed move inside `Move`, horizontal then vertical ($04:C0F7). $13:E2C4..E2FF suppresses ordinary floor tolerance in flight. Even legs require sides, odd legs vertical contact. Test wall contact before script 7 ends. Commit RNG only on `ConsumedRandom`.

## Children and audio

- $13:E401..E492 requests hostile $25 via $02:D8DE, eight 64-byte slots at $1318. Feed `PoolFull`. Spawn only a returned `Projectile`. Advance each `NeonTigerProjectile` with its owner, expose `INativeProjectileContact` and release the slot on `Removed`.
- Rays ($06:EF9A) use centered half-extents (8,8), damage 2. Ground claws ($06:EFA4) use center (−26,−2), half-extents (30,40). Air claws ($06:EFAE) use (−26,−8), (28,46). Mirror X once. Claws deal 8 during owner marker $40 ($08:AB64..AB97).
- Send X3 `Sound` and `HitSound` separately. $72 follows ray allocation, $73 precedes claw allocation. Both survive failure. Expect $70 landing and a single $15 fill or $21 hit cue. Entry $59 ($00:850F) and gated music $27/$1A ($00:84BC) need host binding. Playback, child scheduling, save continuity and native portal timing need live checks.
