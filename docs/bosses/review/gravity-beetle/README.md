# Gravity Beetle research and stage 03 integration

[Room and rematch study](../../encounters/X3-GravityBeetle.md) · [Existing controller](../../../../XSharp.Bosses.X3/Controllers/GravityBeetleControl.cs) · [Progress report](../../../development/goal-status-2026-12-19.md)

## Stage 03 status

The [actor](../../../../XSharp.Bosses.X3/GravityBeetle.cs) now binds event
`$59` through the optional X3 boss module. The stage door admits the dormant
boss. It precaches the body and projectile atlases, native sound contexts,
and introduction and battle music. The body owns the weapon pass. The
projectile actors handle dash capture, bouncing shots and the gravity field.
The archived integration draft is available in commit `3c0666a9`.

The [packaged regression](../../../../tests/XSharp.LevelSmoke/GravityBeetleSmoke.cs)
runs with `--gravity-beetle` at X3/03 checkpoint 2. With X at 6528 the second
door scrolls the camera from (6400,256) to (6656,256). The boss enters at
(6864,224) and lands at Y 423. In the muted headless run, counted from
the checkpoint landing, admission occurred at 294, filling at 477 and
release at 543 after 32 pulses. Save and restore reproduced 36 updates
of the jump. Throws appeared at 704 and 783. The field appeared at 2162
and anchored at 2209. The final hit landed at 4388, the window controller
retired at 4465 and one victory notification arrived at 4991. The actor
and HUD retired. The runtime had no ROM loaded.

These are host observations. The test controls the random seed, uses
GodMode during the attack sequence and places X3 buster shots at the target.
A short jump with GodMode off and contact invincibility on checks the
field. Before the timing fix, at step 2211, the first airborne Y stayed at
425.80078125. The completed sweep now precedes the field on both scheduling
paths. All 13 airborne updates receive exactly one displacement of −1/8
pixel, starting at Y 425.67578125. The next grounded update stays put.
The previous visibility gate applies only to the subsequent contact test. It exercises integration
and snapshot continuity. It cannot establish original movie equivalence.
Stage 12 still needs portal admission and return. Check normal combat
without GodMode, capture against armor, vehicle and ceiling contact, native actions `$2C` and `$74`,
particles, dash dust, panning and visual palette timing separately.
The [field and projectile review](../../../parity/cloud-reviews/x3-gravity-beetle.md) covers the BG1/BG2 window and OBJ row selection.

The body checks `$09DA == $74` at `$13:F4B2`. This action reaches
`$04:86F8` and the escape routine at `$04:8799..87F5`. A capture requests
`$16` and must not trigger that delay. The field latch `$7F:CD90` clears at
`$13:F2AC` and receives 4 at `$13:F732` even on allocation failure.
Losing the field actor does not reopen the attack.

## Gravity Beetle dash palette

The supplied X3 US image (B226F7EC59283B05C1E276E2F433893F45027CAC) has the 16 BGR555 words of row $FA at $0C:EA88. Both atlas manifests match every RGB component when shifted left by three. Leave atlas index zero transparent.

- $13:F5D8, $13:F608 and $13:F668 call $13:F7DA before testing phase transitions. The word at $049E wraps to $0482, with indices 1..14 moving forward one slot. The initial decision does not rotate. The final movement and final stopping dispatches both rotate.
- $13:F67A calls $13:F800, which supplies X = $0180 and count = 16 to $02:E016. This compares $0300+X against $7F:C940+X. Each nonmatching five-bit component moves one unit toward its own target. Only words already equal count toward $000A. The carry clears when the count reaches 16. The update that makes the last correction still holds the dash descriptor and receiver.
- With scripts 8 and 10 contributing 70 and 72 dispatches, travel lengths of 8, 9, 10 and 12 dispatches leave rotations of 0, 1, 2 and 4. Corresponding durations including the equal check are 1, 29, 28 and 27 updates. These examples assume the original row was intact when the dash began.
- $13:F75D and $13:F795 directly copy the whole saved row on interruption recovery and the first defeat update, respectively.

## Art export receipt

The existing EnemyExtractor exported one packet and two art resources from
the supplied X3 revision. The local output contained these four files. The
table records file identity and size. It does not verify rendering. The
images and original input are unnecessary in this documentation directory.

| File | Contents | Bytes | SHA-256 |
| --- | --- | ---: | --- |
| GravityBeetle.json | X3 event 59 (hex) | 7912 | `1283b318b977b8a2d83ca18b742d239fd897e6ddb81d602f29cbb06a76f9cfdf` |
| GravityBeetle.png | 688 x 438 | 23558 | `9845b7c906aa13c0aee14db9138bf4f8dc5950c3b627244e423de6f0a3970d96` |
| GravityBeetleProjectile.json | X3 event 59 (hex) | 4077 | `7a5b7dc4eefc79233f6011dc7ba8566e9c5f10c2afbc093b5d74211ce65f355e` |
| GravityBeetleProjectile.png | 320 x 102 | 1980 | `0f01a6cb3b0152c05c3e83f3ed96323ec9dbac15b8712a217aa21994bf05e623` |

## Gravity Beetle atlas contract

The X3 boss module now embeds both native sheets and manifests listed above. The level package supplies stage graphics separately.

### Integration

- Place the two reviewed PNG and JSON pairs in `XSharp.Bosses.X3/Assets/Enemies/` and include `<EmbeddedResource Include="Assets/Enemies/*" />` there. The logical prefix is `XSharp.Bosses.X3.Assets.Enemies.`. BaseEngine adds the assembly name and `.Assets.` when loading an image. The JSON keys match `RuntimeArtExporter` and the conventions of `XSharp.Enemies.Common/EnemyDefinition.cs`. The boss module can load them without an enemy module dependency.
- Check `GravityBeetleAtlas.Available` before binding sprite sequences. Missing pairs leave `Precache` inert. With all four resources present, precache validates both manifests and registers `X3.GravityBeetle` for the body and `X3.GravityBeetle.Shot` for the projectiles. The two PNGs must be the matching exporter results at native resolution.
- Use the actor origin and apply the facing bit once. The default art faces left. Supply native image numbers and disable automatic animation. Negative or invalid lookups yield an empty cut. `Body` exposes 0–42. Draw the controller's 0–37 poses and skip the hidden value −1. Image 38 belongs to selector 1 and 39–42 to the separate particle effect. `Orb` shares 0–11 with `Field`. Field selector 3 uses nonconsecutive indices up to 13. The remaining images 14–16 are available to other effects. Carry has no drawing.
- Palette cycling, screen effects, collision and animation timing belong to the controllers or host. No alternate actor art is substituted when resources are missing.

### Regeneration metadata

The local X3 USA revision has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. Event $59 at $06:E446 selects group $5B and graphics $59. The graphics descriptor at $06:F8ED points to $22:ACB9 and specifies $1DE0 decoded bytes. The two assemblies reference 194 and 45 distinct tile indices respectively, covering 0–238 without gaps or overlap. All part palette selectors are zero. Stage 03 load 0C at $08:8B06 and rematch 0C load 06 at $08:9053 bind graphics $59 to palette $00FA at $0C:EA88.

`SpriteExtractor.ComposeSheet` places up to eight cells across, with the original minimum part coordinates negated for each hotspot. The $5B directory at $0D:9E7E yields 43 images on an 86 × 73 grid, 688 × 438 pixels overall. Group $5C at $0D:9EFF yields 17 images on a 40 × 34 grid, 320 × 102 pixels overall. Animation directories are $3F:B288 and $3F:B42C.

Use the [RuntimeArtRequest recipe](runtime-art.json) with the same X3 file
for both invocations. Use a fresh packet directory and output directory.

```text
EnemyExtractor --rom <supplied-X3> --ids 59 --all-palettes --output <packets>
EnemyExtractor --rom <supplied-X3> --packets <packets> --recipe docs/bosses/review/gravity-beetle/runtime-art.json --output <output>
```

## Gravity Beetle host integration

Static review of the supplied X3 USA image, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`, event $59. The existing body review covers scripts, attack decisions and release markers.

### Frame contract

* Pass `Input.Draw` for the shared $09D6 generator ($04:BE35). The standalone `RandomSeed` remains untouched with a provider. $13:F868 draws at readiness. $13:F560 draws only when the landing count expires, then draws again only for throw selection. The first draw precedes the active-field check.
* `Input.Terrain` receives the proposed position, stored velocity, dash shape and airborne flag. Return `GravityBeetleTerrain.Contact` in world coordinates. Entry probes start strictly below camera Y + 152 ($13:F372). The launch moves once before any probe ($13:F4F9). The following jumps and airborne stun probe after movement ($13:F512, $13:F744). Ground outranks wall on the landing tick.
* $13:F3EA calls recovery ($02:DF64), action dispatch, weapon scan ($04:CB74), conditional player pass ($04:CB31), then animation. In combat `Tick(input, resolveContacts)` invokes one synchronous callback after the action. Query the current origin, receiver, `Airborne` and `DashShape`. Submit at most one resolved hit with `TakeHit`. Use the remaining-HP overload when the actor has already debited HP. Only test ordinary player overlap if `CheckPlayerContact` remains true. The callback supersedes `Input.Hit`.
* Every alternate response skips the ordinary player pass ($13:F3FD). The branch at $04:CF13 bypasses the HP flag write at $04:CFA1. Normal zero damage permits the player pass but still sets the flag for the next signed HP comparison at $13:F57C. A reflected weakness interrupts without a damage cue. A lethal hit emits `Defeated` once and leaves the exit to the host.
* Receiver $0D begins at windup ($13:F5A2). The dash box starts at $13:F5ED and survives through stopping or interruption. Return to the ordinary box at palette completion ($13:F67A) or interruption recovery ($13:F77D). Only the latter explicitly restores contact damage to three. The wall test at $13:F633 suppresses `DashProbe`. A successful probe at the corrected position requests the capture projectile before regular weapons.

### Body outputs

* Cue $15 accompanies each health increment ($13:F3CD). Release follows on the next full-health pulse. Cue $48 and `Shake` accompany combat landings only ($13:F542..F55C, $04:D5A2, Y axis with duration 20, amplitude 2, interval 1). `DamageCue` $21 is independent and can coincide with a landing or dash ($13:F443).
* During dash movement, cue $73 uses global frame modulo eight. Both paths at $13:F979 and $13:F9A0 draw once on every fourth global frame before any effect slot check. `DashEffect` is the $2B selector 4/5/6/5 ($06:ED2E), or $23 role 2 with the field active. At $13:F9CA, offset the pre-correction `DashOrigin` by +24 Y and by +32 X when the effect flags have bit $40 set or -32 X otherwise. Those flags combine current $11 and saved $38 before adding two. `DashDust` uses a separate local counter ($13:F812). Landing requests paired dust ($13:F83A).
* The host handles music, playback, physical projectiles, pool availability, the field-clear signal and palette completion. No delegates are stored. `X3GravityBeetleHostTests` exercises synchronous ordering, timing, HP flag behavior, independent clocks and snapshot continuation. The CP2 entry test supplies a simulated floor response. Live timing, palette and audiovisual parity require separate verification.

## Gravity Beetle body poses

Place `GravityBeetlePose.cs` beside `Controllers/GravityBeetleControl.cs` and the test file in `XSharp.Tests`. Call `GravityBeetlePose.BodyFrame(control)` after `Tick`. A negative result means the body has no drawing yet. Otherwise use the returned native index in the atlas sequence `Body` and keep automatic animation disabled. Apply `FacingRight` and the actor origin once. The controller already owns the full pose clock.

### Timing

- $13:F2D5..F345 positions the body and selects script 4, image 7 with 255 ticks remaining. This dispatch returns before submitting the actor. Waiting and that first EntryDelay update are hidden. $13:F346..F352 queues the first drawing and advances to 254 ticks. A later wrap during descent remains visible.
- $04:B967 initializes the image. $04:B94A advances after the action, including changes of script. $02:D6B9 queues an object pointer and $03:8EF9..8FD4 reads its current image later. Use the resulting `Pose` directly. `FrameTicks` counts down within each image.
- Script 13 reaches its last image at age 88. The next dispatch enters Filling without restarting the script. Single and double throws enter image 15 at age 72. Double throw reaches image 17 at age 151. The controller acts on each marker on the following update.
- Script 11 displays 27 through 36 twice, two updates per image at ages 18..57. Image 18 has the release marker at 66..71 and appears again without it at 108..113. Use `Output.Shot` for spawning.
- Script 8 reaches image 24 at age 70. Dash starts with image 25, and stopping selects 20 then 19 at age four. Both weakness and defeat select script 12, image 20. $13:F457..F481 advances it once before the defeat handoff. $13:F78A..F7B3 and $02:E0BA..E0FA hold that image through the countdown. The host controls later explosion visibility.

### Evidence and limits

The supplied USA image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. $3F:8111 selects $3F:B288. Static comparison of all 13 body scripts against the controller confirmed 109 steps covering 2,130 ticks, their release and end bits, and every loop target. The 420-byte table SHA-256 is `D0A5A7681343E08D9867A5EFB976D5F74AE6A8BF4B30A66D23A2D4DC8A1CAA41`.

$0D:8111 points to $0D:9E7E. The actor uses image indices 0..37. Script 1 with image 38 is unused by this body. Script 14 uses images 39..42 for a separate field particle at $01:D316..D366. Atlas artwork, palette rotation, effect allocation and explosion timing are separate concerns. No C# execution, emulation or visual comparison was performed.

## Gravity Beetle terrain

Source revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. The stage 03 foreground in `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`, scene 53, is clear at X 6672..6895 and Y 288..447. The left edge has a door ($3D) at Y 368..415. The remaining boundary is solid ($3B). Supply live foreground collision at integer world coordinates.

### Call sites

All four methods take the position after movement and the movement vector in screen coordinates. `Contact.Position` preserves fractions. `Flags` uses 1 right, 2 left, 4 floor and 8 ceiling. Any flag can be set even if the correction is zero. Side resolution precedes the three vertical samples at $04:C0F7. Use the corrected position even on simultaneous contacts.

| Method | Terrain descriptor, half extents and side inset | Caller |
| --- | --- | --- |
| ResolveBody | $06:ED06, 22×24, 8 or $06:ED10, 22×20, 8 | Entry $13:F384, jump $13:F52A, dash $13:F62D, airborne stun $13:F74C |
| ResolveCarry | $06:EF1D, 20×18, 0 | $08:A67C tests ceiling. Set the player's anchor before the correction. |
| ResolveOrb | $06:EF32/EF3C/EF46, 4/8/12 on both axes, inset equals radius | $08:A6AF tests any contact before growth. $08:A762 gives vertical flags priority at corners. |
| ResolveField | $06:EF46, 12×12, 12 | $08:A734 moves only Y and anchors on any contact. $06:EF27 is the stationary field. |

The body callback can use `(p, v, d, j) => GravityBeetleTerrain.ResolveBody(p, v, d, j, MaterialAt)`. Set `jumping` for jump flight and airborne stun. $13:F4FF..F540 sets $2F to disable the four-pixel floor lookahead. Entry starts probing after camera Y + 152. From Y 224 the 66th step proposes 422 and resolves to 423. Horizontal limits are X 6694 and 6873. Dashing uses a centered terrain box despite the shifted combat box.

The helper assumes ordinary fresh projectile slots with $2F clear. The orb owner controls the four-update skip, fifth-bounce cutoff and velocity reversal. The tests use the two actual stage boundaries and synthetic edge cases. No moving-platform, slope, rematch admission, audio or live playback validation is included.

## Gravity Beetle body contact

Place `GravityBeetleContact.cs` beside the updated `GravityBeetleControl`, and `X3GravityBeetleContactTests.cs` in `XSharp.Tests`. The tests expect `DashShape` and `CheckPlayerContact` from the updated body. All rectangles returned by this helper are local. Arguments to overlap tests are world-space boxes.

### Host order

1. Use `Contact.Hitbox(Control.DashShape)` and `Contact.CollisionBox(Control.DashShape)` separately. $13:F5A2 selects receiver 0D for windup. Only $13:F5ED changes the descriptor. Keep it through dash stop and palette recovery, or until the interrupted action executes $13:F75D..F786.
2. Supply `Input.DashProbe = (origin, right) => Contact.CanDashCapture(origin, right, player.Hitbox, wall: false)`. The controller already gives wall flags priority and supplies the corrected origin. This is a direct probe of the player at $13:F639..F64C, separate from passive damage.
3. Use the synchronous `Tick` callback for post-action weapon contact at $13:F3EA. Synchronize position before scanning. At $04:CB74..CBBF, skip inactive, unavailable or already consumed slots. Skip column 12 when `Control.Airborne`. Columns 0C and 15 stop the whole scan even without overlap. Check individual eligible weapon hitbox parts using `Contact.Overlaps`. Keep the first overlap, including a harmless one.
4. `Contact.ResolveHit(Control.Receiver, column)` returns a nullable `ResolvedHit`. A zero response still needs `NotifyBlockedWeapon` and `Control.TakeHit(hit)`. A high-bit response needs `weapon.Reflect()` and `Control.TakeHit(hit)` with zero HP loss and `AlternateResponse` true. Do not skip the latter callback. For positive damage, debit host HP once and mirror via `Control.TakeHit(Health.Floor(), column)`. Use `Output.DamageCue` for the nonlethal reaction. Avoid double delivery from generic weapon touch.
5. Only `Control.CheckPlayerContact` permits the ordinary body pass against the eligible player or ride. $13:F3FB..F409 excludes alternate responses and damage, including lethal results. A plain zero permits this check. $04:CF22..CF5A still consumes the shot and reaches the HP high-bit write at $04:CF9F. $04:CF13..CF21 instead jumps over it on reflection.

### Local evidence

- $06:ED06 has body and terrain radii (22,24). $06:ED10 uses (22,20) with combat center Y +4 and terrain Y +0. $06:ED1A has radius 14 on both axes at (−32,+10) facing left and (+32,+10) facing right. $04:CC5C compares integer centers inclusively.
- $04:CEDC indexes $06:E4A5. Normal row 14 at $06:E797 reflects 0E/17/1E. Recovery row 01 at $06:E641 reflects only 04 and otherwise blocks damage. Dash row 0D at $06:E667 reflects except 08/0C/15/1E. $04:CFEC sends the shot into its alternate state. $13:F482 tests weaknesses 0B/14/1C. Their normal losses are 2/5/3, with a grounded 30-turn stun. A reflected weakness interrupts with no loss, followed by restoring damage 3, receiver 14 and the normal descriptor.
- The saber wave at $04:CF7B reads the next column from the accepted row. In the host `X3SaberWeapon.OnHurt` requests column 05 after `Sprite.ApplyHurt` has already triggered `OnDamaged` and recovery. Resolve that attached payload against the accepted normal row (4 HP), separately from a fresh overlap on row 01. Neither Gravity Well column binds this body through receiver 14.

### Checks and limits

The supplied X3 US revision `B226F7EC59283B05C1E276E2F433893F45027CAC` matched all 114 responses, the five descriptors and three weakness IDs in a static comparison. Set `XSHARP_TEST_ROM_X3` for the optional xUnit source test. Other tests cover edge geometry, scan gates, damage, stun, interruption, windup timing and player-pass suppression. No build, managed tests or live gameplay were run here. Weapon lifetime, saber attachment, palette, player eligibility, slot order and pending host callbacks still require integration testing.

## Gravity Beetle projectile host

- Install both host files beside the body, plus the partial class in `carry/GravityBeetleCarryControl.cs` and the orb, field and terrain controls. The body prepares `GravityBeetleAtlas`, `GravityBeetleProjectile`, Common and `Overlay-5A`. The projectile precaches its separate effect type. Missing optional atlas resources leave the simulations active without an animation.
- Use a per-body `GravityBeetleProjectiles`. Pass `Projectiles.Prepare(input)` into `Control.Tick`, then call `Projectiles.Launch(this, result.Shot)` once. The shared eight-slot count includes pending X3 projectiles. A rejected request is consumed. No projectile infers `FieldCleared` from a failed allocation or an elapsed timer.
- Reserve `Projectiles.Interrupt(this)` for forced removal and the final death hook. During normal defeat, keep the actors alive for their last dispatches. The orb tests player contact after growth using current visibility, then emits Common `23` only on the next visible defeat cleanup. The field requests `72` once and retires on the next dispatch. Each of the five bounces can request `70`. The carry releases synchronously on death. The shield scans only orbs and reads receiver 2 even when their contact damage grows.
- The field applies fractional Y displacement directly after player movement, before contact. This assumes the X3 host has `UpdatePlayerPhysicsBeforeActors` enabled. Wall jump and slide map to native actions `10` and `12`. `Player.IsGroundArmFiring` covers the two equivalent exclusions `4A` and `4C`. No known engine predicate identifies forced action `2C`. God mode and noclip block player interaction.
- The `23/0` effect initializes after the camera pass. With original slots enabled it reserves a separate 32-byte record in the 40-slot pool at `$1818`. Only successful initialization requests `71`. The 80 expansion updates, waiting period and arena center-line closure at `$01:D1F2..D264` keep the slot occupied separately from the field. This host does not render the window or generate its `23/4` particles. Their slot pressure and the exact native audio panning remain unmodeled.
- `X3GravityBeetleProjectileHostTests` covers pending slot admission and release, failed attempts, unchanged input gates and the independent window lifetime across snapshots. Static integration review only. No build, tests or live playback performed.

## Gravity Beetle dash capture

Static review of the supplied X3 US revision B226F7EC59283B05C1E276E2F433893F45027CAC. See docs/bosses/encounters/X3-GravityBeetle.md and the existing GravityBeetleControl dash states.

- $13:F62D checks the wall before the $06:ED1A player probe. $13:F87C reserves a projectile slot and copies the player's integer coordinates for $22/00. Failed allocation still ends the dash. Do not apply ordinary body damage to a successful capture or an already held player.
- $08:A607 sets damage 6, upward speed 6, vertical acceleration 16/256 and the $06:EF1D terrain descriptor (centered 20 by 18 half extents). It calls $04:D034 once. It does not move the player on initialization.
- $08:A66A calls $02:D6F8 to update speed before movement, copies the proposed integer position to the player, then runs $04:C0F7. GravityBeetleTerrain.ResolveCarry handles the probe. Keep the player's own fractional coordinates. Only the carrier gets the ceiling correction.
- With the stage 03 ceiling at Y 288, a carrier starting at (6800,423) reaches Y 302.25 on step 23. The player receives integer Y 302. The corrected projectile center is Y 306.25. $08:A686 releases through $04:D0C0 and requests $04:CD6A damage once before retirement.
- The partial GravityBeetleProjectile needs Owner and MaterialAt from the shared adapter. OnCarrySpawn runs after base.OnPostSpawn so the owner is alive. AdvanceCarry runs in OnThink for DashContact only. Call ReleaseCarry in OnDeath, including interruption. The role stays invisible, has no independent contact hit, and skips normal physics.
- Player.TryCapture and owner-checked SetCapturedPose/ReleaseCapture retain the player's prior settings. Death, replacement, lost ownership, God Mode, NoClip or camouflage abort control. The normal release uses Hurt for armor, recoil and audio. Existing temporary contact invulnerability uses DamageCaptured followed by release and one hurt animation. This fallback applies base armor mitigation but does not reproduce every X3 body-barrier or Hyper Charge effect.
- Run the managed filter FullyQualifiedName~GravityBeetleCarry. X3GravityBeetleCarryTests covers initial movement and both save formats. LadderGapPhysicsTests.GravityBeetleCarry* uses the production player API to check the last anchor, six-point debit, repeated calls, ordinary invincibility, cheats and ownership. The sibling terrain tests use the exported level. No build, runtime test or original-playback validation here.

## Gravity Beetle orb ($22/02)

Static analysis of the supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. World coordinates increase downwards. This is a per-slot simulation independent of the engine and rendering.

### Host contract

- Construct `GravityBeetleOrbControl(shot.Origin, shot.Velocity, facingRight)` for an allocated horizontal or vertical throw. Latch the parent's facing on release, including vertical throws. $13:F8A9..F91D and $13:F949 install the velocity, assembly $5C and receiver 02. $08:A62C initializes HP and contact damage to 2, selecting frame 0 without motion. Unlike the field or dash child, this branch leaves slot bit $40 clear.
- On each subsequent slot dispatch call `Advance(cameraLeftTop, probe, parentDefeated)`. The probe receives the proposed center, incoming velocity and current radius. Wrap `GravityBeetleTerrain.ResolveOrb(proposed, velocity, radius, materialAt)` as `new GravityBeetleOrbControl.Contact(result.Position, result.Flags)`. Do not integrate a second time.
- Use `Origin`, `Velocity`, the unchanged `FacingRight` and native `Frame` (0–11). Route nonzero `Cue` once. Check player damage on **current** `Visible`, including the last visible update before defeat cleanup. $08:A6E6 calls $02:D636, $04:B94A and $04:CB31 in that order. There is no ordinary $04:CB74 weapon pass here.
- Keep a `Retiring` slot until the next dispatch. On `Retired` remove it, requesting $04:D6E0 (cue $23 and effect) once if `Explode` is true. $08:A6F2 tests offscreen loss first, so simultaneous defeat outside the visibility bounds is silent. A visible bounce and defeat can request $70 and the later cleanup effect on successive updates.

### Collision and timing

- $08:A69D moves first. $08:A762 gives floor/ceiling ($04/$08) priority over sides ($01/$02). Reverse Y on a vertical hit and fill zero X with ±3 from the original facing. A side hit reverses X and supplies −3 to a zero Y.
- Each hit plays $70 and skips the next four terrain checks while motion continues. The fifth disables all subsequent checks before the delay can decrement again. Only the first two hits grow the orb and restart its animation.
- $06:EF2C indexes $06:EF32, EF3C and EF46. Both centered boxes use radii 4, 8 and 12 with the same terrain inset. Player damage is 2, 4 and 8. HP remains 2. The three scripts at $3F:B43A, B44E and B462 each loop six two-update records. A newly selected script spends its first tick on the impact update.

Static checks covered all three collision records and all 18 animation records. The proposed xUnit suite covers reflected velocities, corner priority, corrected positions, cadence, growth, visibility, deferred cleanup and mid-flight snapshot continuation. No build, test run, emulator or stage playback was performed. Actual material sampling, slot allocation, player immunity, sound and presentation belong to the host.

## Gravity Beetle field projectile

Static review of the supplied US X3 image, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. Projectile `$22` dispatches through `$80:F91C`, `$80:F9E3` and `$08:A5BE`. This control owns subtype `$04`. The room, body, resource allocation, visual effect, player mutation and damage services stay external.

### Dispatch and anchoring

- `$13:F920..F978` requests a field at the body integer position minus 32 pixels in Y. Pass the successful `GravityBeetleControl.Projectile` to `Initialize` unchanged, plus the owner's facing. A failed allocation leaves the body's attack latch set without creating a field. Creating a fallback pull source would give the player unsupported motion.
- On the first `Advance`, `$08:A64A` selects script 3 and returns before movement or animation. Group `$5C` points to `$3F:B42C`. The script at `$3F:B476` cycles over sixteen images, each lasting two updates. It continues through anchoring.
- Rising uses `$08:A730` and `$02:D812`, a vertical-only move by two pixels upward. Resolve the proposed position through `GravityBeetleTerrain.ResolveField` with the stored velocity and current foreground material. The descriptor at `$06:EF46` has centered half extents 12×12 and inset 12. Any nonzero flag from `$04:C0F7` anchors at the corrected position.
- The integer `Center` corresponds to `$7F:CD92/94`. `SpawnEffect` requests one `$23/00` at `$08:A7A1`. A failed effect allocation consumes the request. `Origin` keeps fractions. `Velocity` retains the stored rate after anchoring while the field stays stationary.

### Player update order

1. Starting on the update after anchoring, `$08:A759` invokes `$04:DBC6`. Supply the player's low-seven-bit HP, native action byte `$09DA` and resolved ground and ceiling bits `$04/$08` of `$0A03`. Zero HP, either surface bit or actions `$10/$12/$2C/$4A/$4C` block the pull.
2. Apply `Result.PullY` directly to the player's Y position. The eligible displacement is −32 subpixels, or −1/8 pixel. `$04:DC03` adds the signed rate to the position fraction and propagates the carry to the high byte. Preserve X and both velocities. No distance, horizontal attraction, facing or camera test applies.
3. After displacement, `$04:CB31` requests ordinary player or vehicle contact. `CheckPlayer` supplies the previous visibility gate. Use `Hitbox` at the integer center with half extents 64×24 and base damage 8 from `$06:EF27`. Edge contact is inclusive. The host checks player eligibility independently. No weapon scan runs on this branch.
4. `$02:D636` refreshes visibility for the next update using camera-relative X in [−32,288) and Y in [−32,256). Continue calling `Advance` even when the field is invisible.

### Adapter and lifetime boundaries

- Avoid casting the engine's `Player.State` to the native byte. Wall jump and slide enter `$10/$12` via `$04:A77D/A78D`. `$04:93FC/9481` handle the two grounded arm charge actions `$4A/$4C`. [Ride Armor boarding](../../../levels/native-spatial-triggers.md#x3-ride-armor-action-and-external-forces) requests `$AC` through `$03:A149`. The player dispatches `$2C` at `$04:A009`. Map an attached pilot to this action before checking the field. This suppresses the independent 32-subpixel pull on X. The contact pass still checks the vehicle hitbox.
- Apply the fractional delta after player movement. `PlaceFromExternalController` preserves the old fraction and is unsuitable. If player physics runs later, defer the displacement to the corresponding post-physics phase and account for it when checking contact. Do not apply it twice.
- `$08:A70B` observes owner defeat before motion or pull, queues centered cue `$72` once and enters cleanup. `$08:A5FB` releases the slot on the following update with the explosion flag clear. No natural expiry or field-clear write was identified in this branch. The body owns its separate `FieldActive` latch.
- `X3GravityBeetleFieldControlTests` exercises all native action bytes, ground and ceiling gates, signed displacement, collision order, anchoring, timing, visibility, cleanup and snapshot continuation. The optional `XSHARP_TEST_ROM_X3` cases pin the field routines and follow the boarding request to the shared force predicate. `MountedPlayerResistsX3FieldUntilEjection` exercises the player callback with a vehicle probe. Natural vehicle contact in the boss room remains unverified.

## X3 Gravity Beetle audio integration

The supplied image and `03.xlevel` and `12.xlevel` agree on SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. Command and bank numbers below are hexadecimal. This review covers the body, projectile `22`, the field effect and related hit responses.

### Context and music

- `$13:F2B0..F2B5` uploads bank `5A` through `$00:850F` before checking the music gate. Prepare `PrecacheNativeSoundContext(OriginalGame.X3, "Overlay-5A")` and `Common` even when music is disabled. Never send `5A` as an entry sound.
- The level song table at `$86:890B`, indexed by `$00:9B98`, selects `15` on stage 03 and `29` on stage 12 decimal. Neither map declares `level.json.music`. Stage music belongs to the level.
- Prepare `PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A)`. Once admitted, `$13:F2BE` requests `27` before the loading and grounding wait. `$13:F3E5` requests `1A` on `ReleasePlayer`, two updates after the final health increment. Each call independently tests `$1F39`. The dispatcher also checks the low two bits of `$1FB2`. Suppress the inherited boss soundtrack. Only rematch completion at `$13:F7C9` uses `$04:D8E1` to resume `29`.

### Body and weapons

| Source | Cue and context | Condition |
| --- | --- | --- |
| `$13:F3CD` | `15` Common, centered | Once per `HealthPulse`, 32 requests. The unlock has no pulse. |
| `$13:F552` | `48` Common, centered | A fighting jump hits the floor. This follows the shake request and precedes the dust. The introductory landing at `$13:F38A` is silent. |
| `$13:F61B` | `73` Overlay-5A, panned | Each active dash dispatch with `(FrameCounter & 7) == 0`. This precedes terrain and capture tests, including a qualifying final dash update. |
| `$04:CF34/CF48`, `$13:F445` | `34`, `20`, `21` Common, panned | Punch columns `19/1A` request `34` before subtraction. A surviving ordinary response requests `20` even for zero damage. Positive surviving damage then triggers body `21`, including a weakness stun. Lethal hits skip `20` and `21`. |
| `$04:D003`, `$13:F40B..F441` | `2A` Common, panned | Alternate response `$04:CFEC` requests reflection except for column `12`. A weakness interrupt on this path bypasses body cue `21`. |

The action precedes the weapon pass at `$13:F3F7`. Keep simultaneous action and damage requests in that order. Audit generic weapon and player feedback before adding host requests. `$01:8000` pans relative to X and `$01:802B` centers the cue. The current `PlayNativeSound` API has no pan parameter.

### Projectile and effect ownership

| Source | Cue and context | Condition |
| --- | --- | --- |
| `$08:A6C0` | `70` Overlay-5A, centered | Each of the first five orb bounces after reflection and before increasing the bounce count. Growth stops at damage 8, but later bounces still sound. Four cooldown updates separate terrain checks. No direct throw cue. |
| `$01:D1E9` | `71` Overlay-5A, centered | On first terrain contact, the rising field calls `$08:A7A1` to allocate small effect `23/0` via `$02:D859`. Only successful initialization of this effect requests `71`. The route is `$00:F56D` → `$00:F659` → `$01:D15D` → `$01:D168` → `$01:D175`. It enables the window and sets the 80-update counter before the request. The dash trail `23/2` has a different dispatch. |
| `$08:A71A` | `72` Overlay-5A, centered | When the owner enters defeat (`$1F54 == 4`), the field clears `+$02/03`, enters removal and sounds once. The gate precedes the rising and established states. A failed projectile allocation cannot emit this request. |
| `$08:A5FF` → `$04:D6E0` | `23` Common, panned | After the bounce and contact checks, an orb with `+$0E != 0` and a defeated owner sets `+$03 = 1`. The next removal dispatch calls the explosion helper. An offscreen orb clears `+$03` instead. Field cleanup also clears it. |
| `$08:A696` → `$04:CD6A` | `0D`, `0E` or `18` Common, centered | The dash carrier releases X on ceiling contact, then requests player damage. The ordinary path at `$04:CDF7` selects `0D` unless `$09DA == 0C`. The barrier charge path may select `0E` or request `18` at `$04:CDC8` on reaching full charge. `Player.DamageCaptured` omits hurt audio. Avoid duplicating audio if the normal player hit service already handled it. |

### Field effect slot lifetime

`$02:D859` scans 40 small-effect slots from `$1818` to `$1D18` exclusive in steps of 32 bytes. Effect `23/0` holds its own slot after the projectile's `72` request. At `$01:D1F2` it runs 80 expansion updates before polling `$1F54` at `$01:D21B`. The first poll seeing state 4 schedules closing for the next update. The waiting phase also attempts a `23/4` particle every fourth global frame, including that final poll.

For a center in scanlines 0 through 88, the window's right edge starts at the low X byte plus 4 (`$06:DA1B`), falls by one per expansion update down to zero and rises by one per closing update. `$01:D253..D264` disables the window and releases the slot via `$02:D928` when that edge reaches the low X byte. For low X in 80 through 175 this gives 76 closing updates. The 80-update expansion counter does not expire the field.

### Installed assets and validation limits

- In `XSharp.LevelSandbox/bin/{Debug,Release,x64/Debug,x64/Release}/net9.0-windows7.0/Assets/Sounds/Native/X3`, all 18 selected files per configuration matched their manifest SHA-256 and had positive audio frame counts. Music `15/27/1A/29` includes loop metadata. Effects `0D/0E/15/18/20/21/23/2A/34/48` in `Common` and `70/71/72/73` in `Song-15` have no loop.
- `Sfx/context-aliases.json` maps `Overlay-5A` to `Song-15` and `Song-27` to `Song-1A`. Neither `Common` nor `Song-1A` includes `70..73`. In `Song-15`, those four entries have 5,487, 92,523, 53,611 and 4,509 audio frames respectively. Keep the music commands independent of effect aliases.
- Assert ordering, context and count with `NativeSoundRequested` and `NativeMusicRequested`. Both hooks work without a playback device. No build, emulator run, audio extraction, playback or live timing comparison was performed.
