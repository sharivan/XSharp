# X1 Spark Mandrill encounter

X1 USA `449A00631208FBCC8D58209E66D0D488674B7FB1`. Stages and native event numbers are decimal. IDs and subtypes are hex. See the [packaged checks](../review/spark-mandrill/README.md) for the tested scope.

## Admission, camera and room exit

- **06** has type 3 body #94 `31/00` at (7632,840). Checkpoint 2 restores player (7296,768) and camera (7168,768). Second door #92 at (7416,871) locks [7424,7680]. Event #93 selects object tiles 7.
- **11** has body #36 `31/04` at (1488,584). Door #34 at (1272,679) locks [1280,1536] via `BossDoor.LockDestination`. Event #35 switches tiles 4 to 5. Preserve 04 as placement metadata. Select `SparkMandrillEncounter.FortressRefight` by stage.
- Both `boss_spark_mandrill` and the historical `boss_spirk_mandrill` route through the X1 module. The fortress actor spawns by camera column. `StartBossBattle` checks `IsDoorRematchAt` at the destination and calls `TryBeginPlacedBoss` before the ordinary boss path.
- $88:9BF2 calls $84:AAD3. Stage 6 checks bit 6 at $1F92. Map campaign completion to `StageCleared` and release a skipped room's door lock. The fortress bypasses that gate. For a live body, let the room owner start the introduction once.
- Advance on admission (59 remaining). Use $0B9C parity for fill at $88:9D15, mirror HP to `HealthHUD` and respect the 30-update ready delay. On `UnlockPlayer`, call `OnStartBattle` and release input and invincibility.
- After shared defeat ($88:A334) dispatch `NotifyDefeated` once. Verify `OnRematchDefeated` releases ownership without campaign victory. Free the enemy slot for `ClearGate` #37 at (1528,664). Check map replacements 54/138/174 at delays 60/10/10, camera right 1792 and checkpoint 3 at (1600,512).

## Weapon receiver and player contact

- At $88:9D55 enable contact damage 6. Use `OwnsWeaponCollisionPass` and run the host hook after motion before `ResolveHit`. Scan eight slots from $1228 in order. Stop on the first eligible overlap, including zero damage. Preserve the weapon response and debit HP once.
- $86:CF75 maps assembly frames to nine boxes at $86:CF94. Frames 0–2 use center (-3,3) and radii (15,23). Mirror once in `Entity.Hitbox`. Separate terrain at $86:CFB8 from running-punch terrain at $86:CFD1.
- Process `CheckPunchContact` before body contact. The fist at $86:CFD6 uses center (-24,-4) and radii (24,7) against the player only. Test inclusive edges per $84:9C0E.
- For native X1 `INativeWeaponAttack` columns use row 10 ($86:F08B). Lemon/dash deal 1/2, semi/full 2/3, ordinary/charged ice 3/4. Recovery row 5 ($86:EF9B) still admits $1B. Let `HitTimer` count from 59 without a second `Boss.OnDamaged` timer.
- Verify columns 1–3 interrupt a running dash but spare a simultaneous wall impact. Ice columns $0E/$17 freeze, with ordinary flash suppressed ($88:9E11). Lethal damage suppresses body contact.

## Children, effects and audio

- Reserve left then right at $88:9EA5/$88:9ED0 using `SnesObjectPoolController.GetOrCreate` for eight 64-byte slots at $1428. Keep retained fractions and an owner reference. Queue 44 after the first success and before the second attempt. Zero capacity still requests shake 10.
- Run `SparkMandrillSparkControl.Advance` independently. Check `State` to distinguish initialization from retirement on false. On true use assembly $91, selector 12, centered 10×10 box ($86:C3C9) and damage 4. Suppress extra engine physics.
- At thaw ($88:A2EF), emit small effect 06 in descending variants 15 to 0 using the $1928 pool. Stop on failure. Request 4C even at zero capacity, so detect the transition separately from `IceFragmentCount`.
- Route the shake axes separately ($84:A311/$84:A333). Use X1 Common via `PrecacheNativeSoundContext` and `PlayNativeSound`. Queue 4D on landings, 13 on damage and 0C on HP increments. Avoid duplicate generic fill playback.
- `PrecacheNativeMusic` and `PlayNativeMusic` resolve 2E/1E under $1F26 ($88:9C1E/$88:9D66), then 1C for fortress return ($88:A343). Audit both request events during zero/partial allocation, lethal discharge and restore at the final spark update.
