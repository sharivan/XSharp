# Blast Hornet source notes

These integration contracts accompany the [stage regression](../encounters/X3-BlastHornet.md).
The addresses refer to the US revision identified there. The controller tests exercise
the reviewed transitions. The stage smoke covers a controlled route. Where the sheet
aliases poses or an effect has no separate sprite, native presentation remains open.

## Blast Hornet body contact

Static review of supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. Addresses and identifiers below are hexadecimal.

### Retain the weapon shape across updates

- Initialize a serializable `bool split = false` at $39:9D0E. The first combat weapon test uses $06:EAC7 even though the fill animation has selected 4. $39:9DF6 updates the flash counter, dispatches movement and then tests weapons at $39:9E03 with the incoming shape and current facing.
- After a positive or fatal hit, skip player contact and retain the previous shape. Otherwise, while HP remains, test `OverlapsPlayer(origin, animation, facingRight, player.Hitbox)` and store `split = UsesSplitHitbox(animation)` for the next weapon pass. The shape is written even when player damage is blocked. Preserve it through saves and invisible updates.
- $39:9E0F..9E36 tests selector 4 against $06:EADB followed by $06:EAD1. The lower part reaches Y +36 and only contacts X. The upper part remains selected for weapons. A merged rectangle would incorrectly include the corners below Y +12. All other selectors restore $06:EAC7. Flight and return use 4. Windup and dive use 6, pullback uses 7.
- $02:E13F sets bit 6 on right facing. $04:CCDC negates the body's signed X center, so left gives +2 and right gives −2. Both overlap methods take an already oriented target in world space. For `GetHitbox()` with default direction LEFT, return `WeaponHitbox(split, false)` because `Entity.Hitbox` mirrors at read time. Native checks include touching edges. Generic `Box.IsOverlaping` defaults to half-open bounds.

### Receiver and scan distinctions

- $04:CEDC adds offsets at $06:E4A5 to the same base. Rows $12 and $01 point to $06:E74B and $06:E641. `Response` preserves raw zero versus $80 reflection at $04:CFEC. Only $0E/$17/$1E reflect normally. During flash only $04 reflects. A surviving hit requests $21 and starts 60 updates on row $01 at $39:9E39.
- Apply eligibility before calling `Response`. $39:9CDF sets body $2F, so $04:CB98 skips column $12 despite its table value of 1. Columns $0C/$15 stop the scan even though both read 3. Gravity Well has a separate interruption path at $39:9BBC..9C63. Do not apply the raw 3 through the ordinary pass.
- `X3BlastHornetContactTests` covers both facings, disjoint lower corners, exact edges, pointer lag, controller selectors and reflection masks. Set `XSHARP_TEST_ROM_X3` for the optional 76-cell and descriptor check. The helper owns no timers, damage arbitration, gravity interruption or projectile effects. Live adapter ordering and gameplay remain unverified.

## Blast Hornet terrain

Static evidence from supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC` and `XSharp.LevelSandbox/Assets/Levels/X3`. Coordinates in the table are world pixels.

| Package | Scene | Interior X | Interior Y | Centered dive X limits | Centered floor Y | Flight floor Y |
| --- | ---: | --- | --- | --- | ---: | ---: |
| 01.xlevel | 287 | 7952..8175 | 2064..2223 | 7966..8161 | 2199 | 2211 |
| 12.xlevel | 79 | 3856..4079 | 1040..1215 | 3870..4065 | 1191 | 1203 |

The floor begins at Y 2224 or 1216. Both rooms use solid $3B. The stage 01 left wall at X 7936..7951 has door $3D at Y 2176..2223. Sample live foreground material to reflect door changes. `X3BlastHornetTerrainTests` loads both packages, including the actual lower-left tiles.

### Integration

- `Resolve(proposed, velocity, floorOnly, materialAt)` uses the initial centered body and zero lookahead. For a full encounter call `Probe(proposed, movement, split, facingRight, landedOnFloor, materialAt)`. Keep `landedOnFloor` false until the first `Floor` result, then retain it for the fight. It represents the inverse of field $2F. Initialize it again for a new body.
- $39:9CDF sets $2F. $04:C188 disables the four-pixel floor lookahead while it is set. $04:C622 clears $2F on flat-floor correction. This also changes weapon eligibility at $04:CB98. Guard `BlastHornetContact.SkipsWeapon(column)` with `!landedOnFloor` and update this flag before the same dispatch's weapon scan.
- $04:C0F7 uses the incoming weapon pointer. $06:EAC7+5 has center (0,0), radii (14,24), inset 4. $06:EAD1+5 has center (+2,−6) facing left or (−2,−6) facing right, radii (18,18), inset 4. Preserve the last completed player pass's split flag through a lethal hit or Gravity Well. The lower contact region never persists to this probe.
- $39:9EFF checks any contact after dive motion. Pass `Any` and `Position` to the body before switching to pullback. $39:9C14 integrates only Y on charged Gravity Well release. Pass displacement (0,8) despite retained horizontal velocity. $39:A0E2 resets both speeds. $39:A110 accelerates downward by 0.25 before movement. These two falls require `Floor` to count as landed.
- $04:C1E5 resolves the moving side first. $04:C126 probes vertical contacts at corrected X. Preserve subpixels on both axes. A floor contact can have zero net correction, so compare flags instead of positions.

Only the flat foreground contacts needed in these rooms were reviewed. No slope, conveyor, player hazard, room loading or live playback validation is implied.

## Blast Hornet volley gate and child counters

Static review of the supplied X3 US revision `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The regions `$39:9BA9..A2A6` and `$08:A0D7..A55E` match the SHA-256 receipts in
`docs/bosses/review/X3-BlastHornet.md`. Offsets below are relative to the owner
unless explicitly identified as child fields.

### What to feed VolleyActive

Leave `BlastHornetControl.Input.VolleyActive` false for an ordinary new fight or rematch.
The native body tests an entire byte for nonzero. No positive writer was found in
the reviewed encounter paths. Counting live volley shots would suppress a later
attack even though the original allocator merely has fewer free slots.

| Address | Confirmed access |
|---|---|
| `$39:9DDD` | Clear byte `$36` when the completed health fill releases the player. Both admission paths converge here. |
| `$39:9FCA..9FEA` | After both return velocities stop, toggle `$3C` bit 0. Read `$36` at `$39:9FD0`. Zero selects action 6 and faces the player. Nonzero selects action 2 without that facing call. Both clear the substate. |
| `$39:A299..A2A7` | Both paths apply the health override. Below 20 HP action 8 (tracker) wins. At 20 or higher the zero path prepares a volley and the nonzero path resumes orbit. |
| `$08:A1F5..A21D` | On ordinary volley death, load the owner link from child `$38`. Read owner `$36` at `$08:A214` and decrement at `$08:A219` only if nonzero. A zero stays zero. |
| `$08:A1DA..A1E9`, `$08:A4F1..A50D` | Owner defeat selects cleanup role 6 and bypasses the decrement. Normal role 0 cleanup at `$08:A523` only frees the child. |

The decrement is compatible with a counter supplied externally, but the gate
itself is only a zero test. Preserve a nonzero byte if importing an observed
native snapshot. Apply one conditional decrement per ordinary termination
before the next body pass. Never increment it from `ShotBatch.Count` or infer
it from the number of occupied projectile slots.

### Why the nearby increments differ

- `$39:A003..A022` computes the first direction as (aim − 2) masked to 31 and stores it in `$3B`. It uses `$39` as a five-attempt loop counter. Allocation via `$02:D8DE` can fail without consuming a direction. On success `$39:A1DA..A210` copies `$3B` into child `$0B` and increments **`$3B`** at `$39:A1EF`. Use `FirstArgument + successIndex` without remasking. `$08:A1A4` shifts the argument twice to index `$06:E10E` and `$06:E110`. Waiting, attachment and detonation do not increment owner `$36`.
- `$39:A26E..A298` assigns projectile ID `$21` and the owner pointer. The entry effect `$1D` at `$02:E76F..E7DE` follows that boss separately. The word write at `$04:CFD8` to `$35,X` targets the attacking **weapon** slot selected by `$04:CB74`. The owner-bit write at `$08:B2DD` belongs to projectile `$28`, outside Hornet's `$21` dispatcher.
- The tracker reuses `$3B` as bee capacity. `$39:A052..A067` sets it to 4 and clears `$3F` even on failed tracker allocation. `$39:A1B1` decrements only on a successful bee allocation. `$08:A50E` increments on bee retirement and sets bit 7 when the byte reaches 4. Feed these retirements once as `ReturnedBees`.
- `$08:A347` and `$08:A527` set owner `$3F` bit 6 for expiry or cleanup. `$08:A367` sets bit 7 for lock. Combine them for the body's `TrackerFinished` only. Either releases orbiting bees at `$08:A3EA`, but only bit 7 counts down their homing delay at `$08:A437`. None of these bits drives `VolleyActive`.

### Adjacent timer regression

`$39:9DE1` initializes timer `$39` to 30. A completed volley release overwrites
that same byte with five at `$39:A015` and exhausts it at `$39:A01A`, including
when all five allocations fail. `$39:A299` changes the action and substate
without reloading the timer. The next tracker delay starts with the byte
decrement at `$39:A052`. From zero it wraps to 255 and reaches zero on dispatch
256. A first tracker before any volley still waits 30 updates. `$39:A0D2`
restores 30 after completed bee recovery.

The controller zeros Timer after all five attempts and decrements it
as a wrapping byte. The regression contrasts a direct 30-update delay with
a delay of 256 after a volley, including exhausted and free slots.

## X3 Blast Hornet projectile host

### Body contract

- Expose a public BlastHornetProjectiles Projectiles property. Construct a fresh instance on each body spawn. The manager stores notification state, so keep it in named and positional saves.
- After preparing the atlas, X3 Common and BlastHornet.Overlay, call Engine.PrecacheEntityAssets<BlastHornetProjectile>().
- Immediately before each admitted body update, pass input through Projectiles.Prepare(input). After Control.Advance, call Projectiles.Launch(this, output.Shots) once even for a zero-count tracker. Avoid consuming returns on a skipped update.
- Use Projectiles.Interrupt(this) for a forced room removal. Ordinary defeat is observed by each child. Gravity Well activation alone does not remove the children.

### Delivery and evidence

- $00:D9BB visits the eight-slot projectile pool before the body. ControllerPriority is −1. All three roles report INativeProjectileContact ID $21. X3BossProjectiles.FreeSlots() supplies the admission count. Allocate Count successful slots and retain the unmasked FirstArgument plus the successful index for each volley.
- $39:9DDD clears body byte $36. $39:A1DA increments argument $3B. No positive write to $36 was identified. Keep VolleyActive false, even during a partial volley. At $08:A214 the conditional decrement then has no effect.
- $39:A052..A067 clears both tracker status bits even on failed allocation. Preserve expiry and lock separately until the next attempt. $08:A347 can expire a tracker before retirement, and $08:A527 can set expiry on a locked tracker. The tracker remains the only source of those two bits. A completely full pool at its allocation can therefore leave later bees in orbit indefinitely. No synthetic timeout or retry was added.
- $08:A50E counts returning bees once. Several callbacks before the next body tick are accumulated. Only the fourth return raises BeesReturned. $08:A506 bypasses the callback on forced removal.
- The volley uses $06:EE89 radii 6 and inset 4 against the foreground map. Any terrain correction wins over a player attachment. Player geometry is checked independently of damage immunity. Touch precedes weapon damage for a volley. A bee scans weapons before player contact and can still damage after a nonlethal hit. The tracker only tests overlap.
- $04:CBA2 excludes column $12 when requested. All bees skip it. Volleys clear the exclusion after terrain attachment. Receiver 3 gives column $08 a special $82 link. The current host does not implement that external weapon link and applies no ordinary HP loss for it. Gravity Well field behavior remains separate.
- $72 uses the body overlay. The generic hit path handles $20. Cleanup requests $23 independently of explosion allocation. The shared atlas uses native indices and default left facing.
- The charged Frost Shield reads receiver 2 for trackers and 3 for bees and volleys.
  The adapter sends a single tracker or bee retirement before external removal.
  Exact timing for shield interception and slot competition remains unverified.

## Blast Hornet volley control

The supplied X3 USA revision has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. This control covers projectile `$21` with subtype `$00`. The tracker and bees have their own dispatchers. Keep one instance per successful slot and supply the owner link, actor scheduling, map and weapon services from the host.

### Launch and slot ownership

- At `$39:A003..A022` the body subtracts two from its aim and masks the initial direction to five bits. It makes five allocation attempts. `$39:A1DA..A210` increments the argument only on success. Call `Initialize(batch, index, facingRight)` with the body's unmodified `ShotBatch` and index from zero through `Count − 1`.
- `$08:A1A4` reads the doubled vector at `$06:E10E + 4 × argument`. No second mask is applied. For 0–31 use twice `BlastHornetTrackerControl.VelocityFor(argument)`. Values 32–35 reach the adjacent `$06:E18E` table and use twice `BlastHornetControl.VelocityFor(argument − 32)`. Both helpers project positive Y downward.
- The first `Advance` admits the slot without movement. `Velocity` remains the stored launch rate during attachment. Use `Origin` to position the actor and disable duplicate physics. Only state, counters and vectors serialize. Rebind callbacks after loading.
- `$39:9DDD` clears the parent's `$36` at battle start and `$39:9FD0` tests it. `Result.DecrementVolley` requests the conditional decrement at `$08:A214`. Subtract one only if the saved byte is nonzero. No increment was confirmed in the reviewed paths. Keep this byte independent of slot counts and of the successful-argument counter `$3B`.

### Contact and attachment

- At `$08:A22F` integrate once, then call terrain resolution at `$04:C0F7`. The `terrain` callback receives the proposed position and returns a corrected center plus contact for any nonzero terrain flags. The second descriptor at `$06:EE89` has half extents 6 and inset 4, giving side probes at Y offsets 0, −2, +2. Terrain takes precedence, restarts selector 4 and clears the column `$12` exclusion.
- Otherwise `$08:A24C` checks player geometry through `$04:CC5C` before any damage gates. Supply the direct overlap to `overlapsPlayer`, even if the target cannot take damage. The hitbox center is floored. Edge contact counts.
- Both attachments start at 180. The attaching update leaves that count intact. On the player, `$08:A280` mirrors the horizontal offset and visual facing only on a player turn. Each follow update replaces integer coordinates and keeps the projectile fractions, including the last update before warning.
- `$08:A2B8` changes half extents from 6 to 16 and selects script 5 at zero. The first terminal marker selects script 6 and doubles base contact damage from 2 to 4. The second sets HP to zero before contact. Group `$53` begins at `$3F:B1CD`. Inspect terminal flags before advancing, including records that hold for two ticks.

### Damage and cleanup

- `$08:A1FA` allows player contact before the weapon scan, including on a lethal weapon update. `$02:D636` refreshes visibility afterward for camera-relative X in [−32,288) and Y in [−32,256). Prior visibility gates both callbacks. Offscreen motion, terrain and attachment remain active.
- Start at 6 HP. `ResponseFor` exposes row 3 at `$06:E583`. Apply `SkipColumn12` in the weapon scan. `DamageFor` excludes field columns `$0C/$15` and the special response `$82` for column `$08`. Its linked-weapon transition at `$04:D00E`, field reactions, attacker mutations and player invulnerability stay with the host.
- Nonlethal ordinary damage requests `DamageCue` `$20`. Lethal damage requests the cleanup effect and cue `$23` through `$04:D6E0`. Natural expiry skips that effect. Both paths request the conditional parent decrement, then release the slot on the next dispatch at `$08:A523`.
- Parent defeat at `$08:A1DA` takes `$08:A506` immediately with the cleanup effect and cue `$23`, bypassing the counter. The host consumes each result once.

The optional `XSHARP_TEST_ROM_X3` case checks source ranges, all 36 reachable arguments and the 38 receiver columns. Other tests cover allocation, attachment priority, visibility, mirroring, marker boundaries, snapshot continuation and cleanup. Static review only. No build, test execution, emulator run or encounter parity claim.

## Blast Hornet tracker

### Adapter

- Allocate for `ShotKind.Tracker` with positive count. Call `Initialize(batch.Origin, body.FacingRight)` once. The body has applied the ±8, −24 offset. Reset the owner's locked and expired bits on each new attempt, including failed allocations. The failed path at $39:A052..A067 still sets the bee count to four and clears both bits. No substitute timeout was found.
- Call `Advance(camera, player, playerHitbox, swarmActive, beesReturned, interrupted, updateDisplay)` once per projectile turn including its setup dispatch. Use camera left/top, player origin and oriented player world hitbox. An empty hitbox prevents new contact. There is no weapon scan or player damage for the normal tracker branch.
- `swarmActive` represents nonzero substate $1F56, normally TrackerWindup through WaitForBees inclusive. `beesReturned` means the owner has received the final retirement. Starting at four outstanding slots alone does not qualify. `interrupted` is forced teardown or owner defeat. `updateDisplay` is true only on odd logic counter $09CC, including when movement is otherwise independent of this gate.
- Publish `Origin`, `Right`, `Visible` and `Frame` (group $53, raw 0..5). Play `Sound` only when nonzero. Each turn OR `Expired` ($40) and `Locked` ($80) into separate owner flags before retiring on `!Alive`. Give their union to `Input.TrackerFinished`, and both flags separately to each bee. Both release orbit, only lock counts down the homing delay. Do not remove on `Finished`.

### Static evidence

The supplied US X3 image matches SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. Hex addresses refer to the bus. Timings below count dispatched updates.

- $39:A211, A26E and $08:A11F..A15B allocate and initialize projectile 21 variant 04. The first dispatch selects pose 0 with horizontal speed ±2 and no motion or animation tick. $08:A312..A353 moves before testing the old timer. Turns 1..300 after setup decrement the timer, retarget every tenth turn ($08:A539, $04:D308, $06:B42C, $06:E10E), then test the moved center ±6 against the player inclusively ($04:CC5C, $06:EE89). Turn 301 moves and sets $40. Subsequent turns continue moving without retargeting or contact.
- Contact emits $72 once and selects pose 1 without snapping that turn. $08:A354..A384 subsequently copies the player's integer position while retaining projectile fractions. The first update observing the old final marker selects pose 2 and sets $80. At $3F:80F9 → $3F:B1CD this takes 20 pose advances from contact, counting the contact turn only when odd. Lock occurs 39 logic updates after an odd contact or 40 after an even one. Stored velocity survives attachment.
- $08:A2EB..A309 gates the visibility check ($02:D636) and pose tick ($04:B94A) on odd logic updates. $08:A385..A399 schedules retirement after state logic when the swarm ends or the last bee returns. Offscreen detection on an odd turn also schedules retirement. On the next dispatch $08:A527 adds $40 even after lock. Body defeat at $08:A1DA..A1E9 uses the direct cleanup route.

### Validation limits

Tests cover initialization, both facings, ten-turn retargeting, corner contact, odd/even lock timing, stored fractions, expiry, retirement and snapshot continuation. Optional `XSHARP_TEST_ROM_X3` checks the supplied revision, setup constants, hitbox, marker delay and all 32 vectors. The direction formula was independently checked against those 32 local entries. No build, test runner or emulator was run. The control leaves allocation, owner notification order, Gravity Well's separate dispatch, rendering, input mapping and audio to the host. The displayed frame follows the project's post-tick convention. Native visual timing has no capture comparison.

## Blast Hornet bee ($21, dispatch $02)

Verified statically against the supplied X3 US revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. The controller depends on the shared `BlastHornetControl.Aim(Vector, Vector)` and `VelocityFor(int)` for the 32 headings and normal X3 speed.

### Adapter contract

1. Allocate a controller only for a successful bee request. Use `new BlastHornetBeeControl(parent.Origin, parent.FacingRight)` on the slot's initialization dispatch. $39:A1A1 stores the allocation argument in +0B. $08:A15C immediately replaces both integer coordinates with a parent-relative sample. The two starting indices depend on facing. The count encoded in the argument does not select a path.
2. On each following update call `Advance(parent, player, playerHitbox, trackerExpired, trackerLocked, parentDefeated, wasVisible)`. Coordinates and the oriented hitbox are in world space. Pass the parent's latched $40 and $80 bits separately. Use visibility from the previous dispatch ($02:D636, integer position relative to camera in [-32,288) by [-32,256)).
3. After movement, resolve $04:CB74 against receiver 03, skipping column $12 while +2F is set. Feed positive loss to `Hit(damage)` once. $08:A3B0 requests $04:D6E0 (effect and cue $23) even on a surviving hit. The subsequent $04:CB31 pass can still hit X for 2 if the bee has HP. Both tests use the centered ±6 box at $06:EE89. Normal contact immunity and weapon effects belong to the adapter.
4. `Retiring` schedules cleanup on the following dispatch. `Returned` is a one-update pulse when `Retired` becomes true, corresponding to $08:A50E. Forward it to the body once and remove the slot. Parent defeat instead requests $04:D6E0 at $08:A506 with no return. The host owns effects and sound.
5. Use `Frame` directly in the Bee sequence, group $53. $04:B94A ticks once after each active update, including a selector change. No second physics or animation pass is needed.

### Timing and evidence

- $08:A55F samples signed offsets at $06:EE9D, with Y 32 positions ahead of X. Both seven-bit indices increment after sampling. The half-table reflects at indices 33 and 97. Static comparison covered all 128 offsets and selectors 3–6 at $3F:B1FF..B287.
- $08:A3D7 waits for the emerging marker. $08:A3EA takes one final orbit sample and releases on either tracker bit. The initial heading uses the updated Y index. Only locked updates spend the 20-count delay. Expiry alone produces straight flight until visibility is lost.
- $08:A44C checks direct overlap before lifetime, visibility or motion. A miss spends one of 300 updates. Targeting samples the post-move position every four updates. An aligned heading waits 20. $02:E11F advances one angular step, increasing on an exact half-turn.
- $08:A4C8 advances through selectors 5 and 6 on their first terminal markers. Timeout instead enters $08:A4E4, which moves until prior visibility is false. Velocity is retained during stationary contact.
- Tests cover both orbit starts, all phase offsets, launch vectors, independent flags, pre-move overlap, steering, retirement, and positional/named snapshot continuation through `BossSnapshot.Restore`. No engine run, build or emulator comparison was performed. Slot ordering, hit resolution, presentation and externally interrupted states remain adapter concerns.

## Blast Hornet and Gravity Well

Static review of supplied X3 US B226F7EC59283B05C1E276E2F433893F45027CAC. The body span at $39:9BA9 matches the SHA-256 in docs/bosses/review/X3-BlastHornet.md. Extends docs/bosses/encounters/X3-BlastHornet.md and docs/parity/x3-gravity-well/README.md. No emulator or managed test run here.

### Binding and timing

- Columns $0C and $15 terminate the ordinary weapon scan at $04:CBA2. Both return response 3 from row $12 ($06:E74B). Row 1 ($06:E641) returns zero for both. Do not subtract three HP at bind time.
- $01:A506 and $01:B9DA call the receiver scan at $01:A5AB. It checks live slot, primary routine 2 and zero +30, then writes +33, +30 and primary routine 6 for a nonzero response. No range or hitbox comparison. CaptureDelay must be nonzero, but its 60 or 1 does not delay this boss.
- $39:9BBC selects pose 8 once. $02:DB3F dispatches reaction 3 through $02:DD0A. First call $02:DB82 sets the active substate immediately. Later $02:DD14 checks the source then adds the global clock's signed horizontal shake ($02:DCCE, $06:BC06). No pose advance, normal attack, weapon or contact pass during this hold.
- With $1FFF bit 3 clear, $39:9BD9 queues cue $21 once and sets +37 to 120. $02:DF64 decrements immediately. At 98, 66, 34 and 2 the boss loses one HP and queues $21. A full ordinary field therefore damages on body calls 22, 54, 86 and 118. A lethal pulse jumps to $39:9E4D before the source check.
- Charged cast sets bit 3 at $04:A266. $39:9BD1 latches the eventual fall, clears the action substate and skips ordinary pulses while the bit is set. $01:B9D3 clears the bit on expiry before $01:B98A schedules retirement. The source test at $02:DDD3 still accepts a live $15 slot with +30 clear, including the retirement request. $01:BABE and $02:D933 free the slot. Clearing the global bit starts the ordinary timer and cue even in this interval.
- On source loss, $02:DB97 switches to primary routine 8. The next dispatch reaches $39:9C0E. Ordinary recovery is immediate. The charged path sets +8 downward velocity, advances only Y at $02:D812 and tests floor bit 4 after $04:C0F7. Free fall advances the pose. At impact, 1..6 HP takes the lethal path without a new impact cue. Otherwise subtract six and queue $21.
- Both surviving paths set +37 to 120, select action 4 substate 4 and animation 4, clear the interruption flags and jump straight into $39:9DF6. The resumed fight decrements +37 to 119 on this same dispatch. This path does not select row 1. Unlike a lethal transition, it does not clear the orbit index.

### Integration

- Store one serializable control on the body and a serializable field reference on the runtime owner. TryBind(receiver, charged) requires an eligible live combat body. Reject duplicate scans while Active.
- X3GravityWellWeapon.OnThink already calls Enemy.BindGravityWell on capture scans. Route the boss through a dedicated hook before generic reaction creation. Carry charged state and the source reference. The generic X3GravityReaction countdown cannot express this response. Keep engine code independent of the optional boss assembly.
- Before normal fight dispatch call Advance(origin, velocity, health, logicCounter, fieldActive, floor, chargedFlag). Use the source's Alive and !MarkedToRemove with (Charged || FieldActive) for fieldActive after binding. Supply Charged && FieldActive for the global flag during normal expiry. This approximation assumes one active native well. The optional flag permits separate expiry tests.
- Provide a synchronous Func<Vector, Vector?> that returns a corrected origin only on floor. Retain the latest body collision descriptor. $06:EAC7 centers on the origin with half-height 24. $06:EAD1 uses Y offset -6 and half-height 18 after the selector-4 player checks. The gravity pose itself does not replace the descriptor.
- Apply Result.Position, Velocity and Health. Play nonzero Cue once and mirror HP. Hold selects animation 8 on StartPose and advances only on TickAnimation. Defeat selects animation 8 and enters the existing defeat path, advancing the pose once. Resume loads the control's FlashTicks, selects animation 4 and Phase.Pullback, then executes the usual fight and animation update once.
- Focused tests cover the response gate, frozen first pose, pulse edges, source loss, lethal pulse, final charged shake, fall correction, 6/7 HP threshold and named/positional continuation. Remaining host checks include update ordering, retained collision descriptor, generic contact suppression, source cancellation outside normal expiry and saves linking the live source. Off-room retirement at $02:D58A sits outside this arena-only controller.

## Blast Hornet body and wing poses

### Body

- Pass `BodyFrame(body.Animation, body.AnimationAge)` the values **after** `Advance`. Use its result as the native index in `Body`. Keep the body hidden during Waiting and Loading. Loading completion selects 4 at age zero without queueing a drawing. The first Delay update shows image 5.
- Assembly $52 at $3F:80F6 points to $3F:B041. $04:B967 installs the first pose immediately. $39:9D30 and $39:9E5F queue an object reference before calling $04:B94A. The queues at $02:D6B9/CE store references, and $03:8EF9..8FD4 reads the updated image at +17. A newly selected pose normally ends its first update at age one.
- Selector 0 is a valid sequence but the current controller never advances it. Selectors 2 and 3 belong exclusively to the wing effect. Selector 6 loops only its last 16 updates from age 71, all image 17. Selector 5 shows image 10 at ages 23..25. Selector 10 shows image 27 at ages 4..6 and keeps image 14 across its end marker. The controller owns release decisions.
- Lethal damage at $39:9E4D selects 8 and advances it once. $39:A0D7..A142 stops advancing the body script, so Defeat and Fall retain image 25. The helper also decodes the full sequence for the interruption path at $39:9BBC. The standalone controller does not model that special state.

### Wings

- $39:A245 requests effect $1D once. $80:F561 points through $80:F63B to $02:E76F. Only create the overlay if `SpawnEntryEffect` succeeded. Its first dispatch initializes selector 2 without drawing. Save a separate age starting at zero. On each subsequent active effect update, advance that age modulo three before calling `WingFrame(age, defeated)`. Visible indices begin 1, 2, 0. Keep this clock across body selector changes and pause it when the effect is suspended.
- $02:E78A..E7DD copies the owner's integer position and flags. Draw `Wings` behind `Body` with the same origin and facing. Use the atlas hotspots unchanged. The native assembly index directory is $0D:9C50. The supplied atlas adapter combines image 25 with wing 3 and leaves `Wings[3]` transparent. Image 26 also uses a composite, limiting fidelity for nonlethal interruptions with flapping wings.
- At $1F54 = 4, select wing 3 immediately and keep it through defeat. In $02:E7B5, owner +34 equal to zero allows drawing, a positive value hides the effect and a negative value retires it. $3F:E28E can suspend effects first. $3F:E23D and $3F:E28B write the two later values. The controller only exposes Explosions and DefeatComplete, so these exact internal changes remain a host concern.

### Verification

Local revision SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. A static comparison of the derived mapping with the supplied selector records covered ages 0..511 for all 12 selectors and the 17 test boundary cases. This check did not execute C#, render sprites or run an emulator.

## Blast Hornet atlas integration

Use the existing 538 x 308 RGB sheet `XSharp/Assets/Sprites/Enemies/Bosses/X3/Blast Hornet.png`, SHA-256 `e7a28085c5f7bef8ac98f57a94ef7af2fe5134a925fe571248131846c606c1ef`. The module declares this link in the existing item group of `XSharp.Bosses.X3.csproj`.

```xml
<EmbeddedResource Include="../XSharp/Assets/Sprites/Enemies/Bosses/X3/Blast Hornet.png"
                  Link="Assets/BlastHornet.png" LogicalName="XSharp.Bosses.X3.Assets.BlastHornet.png" />
```

Call `BlastHornetAtlas.Precache(Engine)` in the asset precache scope. Assign `BlastHornetAtlas.Sheet` to both sheet and palette names. The default direction is left. Supply the actor's own facing, use one tick per atlas entry and disable automatic animation advancement. The atlas owns only coordinates. Feed the pose adapter's native image number to `SetCurrentAnimationByName` after each update.

| Sequence | Group | Images, decimal | Use |
| --- | --- | --- | --- |
| Body | $52 | 4-27 | Use `BlastHornetPose.BodyFrame(control.Animation, control.AnimationAge)`. IDs 4 and 6 are identical and 5 shifts the pose up one pixel. |
| Wings | $52 | 0-3 | Draw the linked effect behind the body, at exactly the same origin. Hotspots (38,53), (22,54) and (48,36) lie below the three isolated wing pairs. Frame 3 is transparent because the defeat cell already includes it. |
| Volley, Bee | $53 | 6-24 | Both use the same image IDs. The slight vertical offsets on 9-14 and 16-17 are included. Frames 15-17 use the alternate body marking. Detonation spans 18-24. |
| Tracker | $53 | 0-5 | The paired reticles share a center. Tick the controller's visibility and selector independently of the visible image. |

### Evidence and limits

- Reviewed the local X3 USA assembly directories at `$0D:9C50` and `$0D:9CA4` as placement metadata using the conventions in `EnemyExtractor/SpriteExtractor.cs`. Checked the image IDs against selectors at `$3F:B041` and `$3F:B1CD` and the stage notes in `docs/bosses/review` and `docs/bosses/encounters`. The supplied PNG is the only source of pixels.
- The 24 body indices use 19 distinct rectangles. The sheet provides one stinger flash for 21/22 and one late signal pose for 15/27, with adjusted origin for 27. The two large tracker cells stand in for 1/2 and 4/5. Exact flash order and the registration of the trimmed signal pose remain estimates.
- The sheet combines body 25 and horizontal wings 3 at (414,102) with size 96 x 48 and hotspot (48,22). Both 25 and 26 reuse it. A missing linked effect still leaves the wings visible in this composite. The independent wing pairs have 5, 5 and 10 visible pixels outside the nominal part masks. The signal pose 27 has one. All remain within the overall assembly bounds.
- Checked all 37 distinct nonempty crops for clean margins and sheet bounds. The 39 opaque colors include both shade variants. The teal background `008080` maps to transparent index zero. No lower-row weapon samples or credit text enter the crops. No project-file edit, image generation, build, runtime render or scene comparison was performed.

## X3 Blast Hornet audio integration

Static review of SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. Both `01.xlevel` and `12.xlevel` report this source hash. The body and projectile SHA-256 spans match `docs/bosses/review/X3-BlastHornet.md`. All command and bank values below are hexadecimal.

#### Admission and music

- At `$39:9CA5` the admitted body loads `58` and calls `$00:850F` at `$39:9CA7` before testing `$1F39`. Both the normal encounter and the rematch use this upload. Prepare `PrecacheNativeSoundContext(OriginalGame.X3, "Overlay-58")` together with `Common` even when music is disabled. The bank selector does not play a sound.
- Use `PrecacheNativeMusic(OriginalGame.X3, 0x27, 0x1A)` while loading. On `StartEncounter`, request `27` once, before the loading wait. On `ReleasePlayer`, request `1A` once, two updates after the last fill pulse. The gates at `$39:9CAB` and `$39:9DE9` independently test `$1F39`. The calls at `$39:9CB3` and `$39:9DF1` target `$00:84BC`. Respect the host music setting on each transition and suppress the inherited boss soundtrack. The original dispatcher also checks the low two bits of `$1FB2`.
- The level owns the ambient song. `$00:9B98` indexes `$86:890B` by stage, giving `13` for stage 01 and `29` for stage 12 decimal. Neither installed map declares `level.json.music`. Only rematch cleanup at `$39:A153` calls `$04:D8E1` to request `29`. A cleared-stage rejection does not start the introduction.

#### Sound requests

| Source | Command and context | Trigger |
| --- | --- | --- |
| `$39:9DCC` | `15` Common, centered | Each `FillPulse` adds one HP. Expect 32 pulses and none on unlock. Buffalo uses channel 0 for this cue. |
| `$08:A336` | `72` Overlay-58, centered | An allocated tracker first overlaps the player at `$08:A328` and enters state 02. Emit once before selecting animation 01. Its later marker sets bit `80` at `$08:A36B..A36F`. Timeout writes bit `40` at `$08:A34E` without a cue. A combined `TrackerFinished` flag cannot identify this event. |
| `$04:CF34`, `$04:CF48`, `$39:9E3B` | `34`, `20`, `21` Common, player-relative | Punch columns `19/1A` request `34` before subtraction. An ordinary surviving damaging hit requests the weapon response `20`, then the body requests `21`. Lethal hits skip both. The common profile's `bossDamage` is decimal 32 (`20`). Check the weapon path for duplicate requests. |
| `$08:A103/A208/A3B6/A506` | `23` Common, player-relative | These child cleanup branches call `$04:D6E0`, including volley HP depletion, a nonzero bee weapon result and the parent-defeat dispatch. The ordinary tracker and bee retirement callbacks use separate exits. |
| `$39:9BE9/9BFF/9C3E` | `21` Common, player-relative | The separate Gravity Well path requests this cue on initial periodic-mode entry, before each periodic debit and after a surviving six-point floor impact. The periodic call also precedes a lethal debit. Keep this path separate from ordinary hits. |

`$01:802B` centers the request. `$01:8000` pans by half the actor-to-player X difference, clamped to ±127. `BaseEngine.PlayNativeSound` currently has no pan argument. The body and projectile spans contain no direct requests for `70` or `71`.

#### Installed assets and validation limits

- Checked `XSharp.LevelSandbox/bin/{Debug,Release,x64/Debug,x64/Release}/net9.0-windows7.0/Assets/Sounds/Native/X3`. Music `13/27/1A/29` has loop metadata. Common effects `15/20/21/23/2A/34` and tracker effect `72` are finite. All eleven selected files in each configuration match their manifest SHA-256.
- `Sfx/context-aliases.json` resolves `Overlay-58` to `Song-13`, which contains the 9,041-frame `72` clip. `Common` and `Song-1A` omit it. `Song-27` aliases `Song-1A` for effects. Buffalo's `Overlay-5F` resolves to `Song-14` and supplies a different `72` clip. Keep the original music command IDs independent of effect aliases.
- Assert command order and the explicit `Overlay-58` context with `NativeSoundRequested` and `NativeMusicRequested`. These hooks also fire without a playback device. No audio playback, extraction, build, emulator run or live timing comparison was performed.
