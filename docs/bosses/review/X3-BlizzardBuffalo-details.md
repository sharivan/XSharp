# Blizzard Buffalo source and asset review

These notes preserve static observations and the implementation requirements
derived from them. See the [encounter](../encounters/X3-BlizzardBuffalo.md)
for the current implementation and runtime test scope. Addresses refer to
the US X3 revision `B226F7EC59283B05C1E276E2F433893F45027CAC`.

The body uses the first overlapping weapon in the active pass. The emitter
reloads 32 HP on each active dispatch. A column-zero shot debits one point
on body row 13 and three points on emitter row 02. At `$03:CA44..CA52`,
the active substate is published to `$1F56`. A forced stagger during a held
beam retains command 2 until recovery at `$03:CD3A..CD52`. Row 0D prevents
ordinary weapon damage during this interval. The injected stagger test
covers controller restoration without changing the native damage table.

## Blizzard Buffalo body contact

Reviewed against supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. Numbers prefixed with $ are hexadecimal.

### Integrating with BlizzardBuffaloControl

1. At $03:C9F7 the flash update precedes movement. Sample the current receiver after the action, including a beam transition. Use the prior visibility flag for the weapon scan at $04:CB74. Gate on positive HP and a clear body $30. Process live, eligible X3 slots in order. Skip $12 if body $2F is set. Stop on $0C or $15 before testing overlap. The first overlap ends the scan, even when HP stays unchanged.
2. For a native profile, `Response(receiver, column)` reads the equivalent of $04:CEDC. $06:E4A5 points by relative offset to $06:E771 (ordinary $13), $06:E641 (flash $01) and $06:E667 (beam $0D). Only $13 can damage this body. The helper returns zero for unsupported rows and indices. Keep custom weapon profiles outside this lookup.
3. Handle $80 as reflection at $04:CFEC. Column $12 suppresses the usual reflection cue $2A and projectile lock increment. Zero on an overlapping weapon follows the ordinary projectile path with unchanged body HP. $04:CF24..CF5B requests $34 for $19/$1A and $20 on a surviving ordinary response, including zero. Keep projectile effects separate from body cue $21.
4. Call `ResolveHit` with pre-hit HP if this helper owns subtraction. If the host already applied damage, pass the resulting HP once to `AcceptedHit`. A surviving positive hit switches to row $01 for 60 ticks. Only $08/$11/$1E trigger stagger and release ($03:CA5F). Fatal damage takes priority at $03:CA33. No extra body reaction is needed beyond the existing controller.
5. $03:C93E installs $06:EA8D. Pass the already oriented world hitbox of X or the weapon to `Overlaps`. Integer edge equality counts at $04:CC5C. `CanGrab` checks X alive at the proposed GrabRun position before wall correction. This direct check at $03:CC4C bypasses ordinary damage immunity.
6. $03:CA19 and $04:CB31 skip normal X damage on an accepted hit, while carrying ($3B bit 7), on player state $74, or with $0A43 set. Also gate on body visibility, $1F1D, $0A62 and $0A60, then use the current positive `ContactDamage` and player damage service. Geometry alone does not grant permission to damage X.

### Coverage and limits

`X3BlizzardBuffaloContactTests` covers receiver masks, zero, reflection, equal and excess lethal damage, stagger versus equal damage from another column, and grab positioning. Set `XSHARP_TEST_ROM_X3` to the supplied image for the optional test of all 114 cells, shape and weakness comparisons. The helper neither changes the player's state nor dispatches audio. Slot allocation, projectile-side effects, live adapter timing and full gameplay remain unverified.

## X3 Blizzard Buffalo body contacts

Static checks use the supplied US revision B226F7EC59283B05C1E276E2F433893F45027CAC and the Sandbox X3 level packages.

### Controller boundary


- Inside Probe, call BlizzardBuffaloTerrain.Resolve(Origin, movement, MaterialAt) after movement. Apply Position and SideContact in that dispatch. Preserve stored speed. Feed raw integer map points to the host, which adds Consts.WORLD_OFFSET once before ForegroundLayout.GetMapFrom.
- Use actual displacement. Charge, missed grab, carrying and released run move by the current velocity. Stagger steps four pixels opposite facing at $03:CD54..CD79. Entrance bypasses Probe. A successful grab at $03:CC53 skips it. Carrying writes the player anchor before the check at $03:CC8D.
- $06:EA8D + 5..9 specifies a centered terrain box with radii 34 and 32 and inset 8. $04:C0F7 calls $04:C1E5 before $04:C126. On a changed integer X, sample the leading side at Y, Y-24, Y+24. $04:C296/C316 resolve solid and closed door cells to the first outside pixel.
- At the corrected X the body checks the floor at Y+36 in center, left, right order. $04:C4F7/C5EB leave the bottom one pixel above the surface and keep the subpixels. A floor correction alone does not trigger a charge impact.

### Stage 02 and camera

- Scenes 98 and 99 contain a continuous open strip X 5904..6383, floor Y 944. The entry brake at (6080,911) is inside the legal center range 5938..6349. First contact moving left three pixels per step is step 48 at proposed X 5936. The side at 5902 meets $3D. From the left stop, step 138 to the right reaches X 6352 and hits $3B at 6386.
- Door #121 locks both horizontal scroll limits to 5888 during the crossing ($81:E199). The arrival trigger owns the wider fight limits. See 02.xlevel events/native.json #123, type 2 ID 00 subtype $18 at (6016,896), and entities/entities.json [105], trigger_camera_lock with MinimumX 5888 and MaximumX 6400 including viewport width.
- $03:DD89 uses $03:DE47 -> $DEE1 and $03:DF11 -> $E5A6. $03:DDAD tests player X in [5888,6384) and Y in [768,1023). $03:DDD3..DDEC applies command $81 via $03:F4CC ($1E70 = 6144) and $35 via $03:F39C ($1E6E = 5888). CameraLockTrigger reapplies the bounds on contact. Avoid clipping the body to a moving viewport.

### Coverage

- In 12.xlevel the open strip is X 3344..3823, floor Y 1216. Legal body centers are X 3378..3789 at Y 1183. The test starts at a corresponding interior point to compare paths. Its start does not establish the teleporter camera.
- Both charge paths were checked directly against the two packages. The focused tests read each foreground through LevelPackage and also cover stagger direction, inset probes, corrected corner coordinates, fractional positions and the lookahead boundary.
- Scope is the flat ground and walls used by these horizontal body motions. Vertical flight, projectile boxes, slopes and special-material responses outside these arenas are separate.

## Blizzard Buffalo grab bridge

Static review of the supplied X3 USA image (SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`). No emulator or build was run.

### Host integration

Keep `private BlizzardBuffaloGrab grab = new();` beside the serialized body controller. Once per active body dispatch, with the previous update's pose still installed, use the player hitbox in world coordinates.

```csharp
var player = Engine.Player;
bool overlaps = control.State == BlizzardBuffaloControl.Phase.GrabRun && player != null &&
    BlizzardBuffaloContact.CanGrab(control.Origin + control.Velocity, player.Hitbox, input.PlayerDefeated);
input = grab.Prepare(this, player, control, input, overlaps);
var result = control.Advance(input, draw);
grab.Apply(this, player, control, result);
```

Apply the result before contact damage or a defeat handoff. Also call `grab.Release(this)` on host death, removal and encounter reset. Keep speculative terrain probes separate from these calls. A missing, replaced or protected player cannot be moved again by the old grip. If the engine cancels a grab early, the controller can finish its run empty-handed until it reaches a wall.

### Confirmed dispatch behavior

- $03:CC42..CC67 checks living X at the moved position through $04:CC5C before probing the wall. This bypasses the normal $04:CB31 damage gates. The engine adds `CanBeCapturedBy` restrictions, including GodMode, NoClip, cloak, locks, mounts and another capture. GodMode or NoClip during the hold also releases X.
- $03:CF4D..CFB3 can turn both actors once. Use `TurnPlayer` and the supplied `HeldPlayer` on both capture and release frames. The anchor is 24 pixels ahead and 6 above the pre-correction body. The helper leaves X visible with weapons disabled. `Player.TryCapture`, `SetCapturedPose` and `ReleaseCapture` retain movement and collision state and restore the saved velocity. The native turn is intentional. There is no added launch impulse.
- $00:E49E..E551 generates mapped button edges at $0A12/13. $04:8313 dispatches the $80 high-byte bit to the jump path at $04:A6FE. $03:CFB4..CFD8 counts that edge once per carry update. Holding Jump, Shot or directional changes alone cannot escape. At 30 updates a count of at least five releases X. Failure resets both counters. $03:CEF3 and $03:CC1E reuse the charge counter, so a first window may already have credit. Never reset it in the bridge.
- $03:CC80..CCAB samples escape before the wall test. A simultaneous wall wins the final phase. $04:D0C0 requests release without direct HP subtraction. At $03:CA0D..CA31 accepted body hits suppress passive damage. The carry bit suppresses it through `Carrying` and `ReleasedRun`. On `Slam`, use the single normal overlap and `Hurt(player, control.ContactDamage)` path with actor and player damage guards. Damage is 5 for four dispatches, then 3. Avoid `DamageCaptured`, a second forced hit or a manual HP write.
- $03:CA5F releases for nonlethal columns $08, $11 and $1E. Defeat has its own branch at $03:CA33, so the bridge checks `StartDefeat` even without `Release`. The engine protects other owners in `ReleaseCapture`.

### Limits and checks

The native entry at $04:D034 clears $0A60. The engine bridge preserves any existing invincibility clock, blink and cheat flags. Remaining immunity or a preexisting hurt state may therefore reject wall damage. The engine's saved pose replaces native player state $16. Validate held graphics, health, post-release motion and slot ordering in the host. Test a mid-carry save and restore with Jump already down, a failed and successful escape window, simultaneous impact and escape, stagger, fatal hit, removal and both cheats toggled mid-carry. The helper saves only the player reference. The controller and player must be restored in the same entity snapshot.

## Blizzard Buffalo ice shot and spike

The supplied US X3 image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. This control covers the ordinary branch of projectile `$20`. It consumes the existing `BlizzardBuffaloControl.Projectile`. The beam and fragment simulations belong to separate controls.

### Slot and timing contract

- `$03:CE2F..CEA1` allocates at most one slot per throw via `$02:D8DE` (eight slots beginning at `$1318`, stride `$40`). The body tracks successful allocations. Call `Initialize` only with `Allocated && !Beam`. Keep the owner reference in the host. The shot already contains the launch offset and signed aim bias.
- `$08:9D00..9D46` samples player X on the first projectile dispatch. Horizontal speed in subpixels is the signed low word of `6 × (playerX − launchX + AimOffset)`. Upward speed begins at 1536. Admission returns before movement, visibility or animation. Each flight update subtracts 64 from upward speed, then integrates through `$02:D6F8`. `Velocity` projects the stored rate with positive Y down. The embedded states retain the rate and stop integrating.
- `$03:CE7F` uses the next assembly after the body. Group `$62` at `$3F:B59C` selects flight script 1 (images 4–7, five ticks each). Floor script 5 shows 15 then 16. Wall script 7 shows 17 then 18. Each growth image lasts six advances. The terminal records share the last image. On the next embedded dispatch `$08:9E17` selects the corresponding hold script 6 or 8. Save the marker separately from the image ID.
- `$02:D636` refreshes visibility after movement and collision. The next contact pass uses camera-relative X in [−32,288) and Y in [−32,256). Continue advancing offscreen. A fresh slot's first movement sets the visibility latch.

### Collision and damage

- Supply a terrain function returning the corrected center and contact flags after flight integration. `$04:C0F7` tests the moving side first at X ±8 and Y offsets 0, −8, +8. With corrected X, test the vertical edge at X offsets 0, −8, +8. The second record at `$06:EE55` has zero inset. Use integer movement for the side and fall back to vertical speed if integer Y is unchanged.
- For ordinary solid `$3B`, `$04:BE95/C316/C481/C5EB` correct the integer word and preserve fractions. Right or floor subtracts the probed coordinate's low nibble plus one. Left or ceiling adds sixteen minus the low nibble. A ceiling hit corrects position without embedding.
- `$08:9DB7..9E14` prioritizes floor, then left wall, then right wall. The control applies the extra eight pixels after correction. `Hitbox` reports the integer center and half extents. Flight uses (0,0) ± (8,8), floor (0,−12) ± (14,16), and walls (±12,0) ± (16,14) from `$06:EE55/EE5F/EE69`. Positive wall contact sets `Right`. Tests include exact edge contact per `$04:CC5C`.
- Starting one dispatch after embedding, `$08:9E28` checks owner overlap and then `$1E89` (`Input.Shatter`) before the weapon pass. Host callbacks supply owner overlap, accepted damage, and eligible player or vehicle contact. Rebind them after snapshot load. The host resolves slot ordering, weapon side effects and player immunity.
- `$08:9D9C` checks weapons before player contact. Receiver 2 at `$06:E55D` starts with 6 HP. `DamageFor` maps native X3 weapon columns. The scanner at `$04:CB74` exits on columns `$0C/$15`. Surviving damage requests player-relative cue `$20` through `$04:CF46` and still allows base contact damage 3. Lethal damage suppresses touch. Weapon-specific cues such as `$34` for columns `$19/$1A` remain with the weapon service.

### One-shot outputs

- At `$08:9E3C` request the five effect `$2B` children through `SpawnFragments` and centered cue `$2C`. The control remains active in `Breaking` until the next dispatch. On `RetireShard`, call the owner's method once. This follows `$08:9F5E` even if the owner starts defeat during the intervening update.
- Owner defeat during flight or embedding takes `$08:9F56` instead. Retire immediately, request the shared `$02/05` effect and player-relative cue `$23` at `$04:D6E0`. Keep the ordinary counter unchanged.
- The optional `XSHARP_TEST_ROM_X3` test checks source ranges, the assembly pointer and all 38 receiver bytes. Other cases cover movement, orientation, growth timing, old visibility, collision priority, both cleanup paths and snapshot continuation.

## X3 Blizzard Buffalo beam and frozen-player effect

Use `BlizzardBeamControl.cs` in `XSharp.Bosses.X3/Controllers/` and `X3BlizzardBeamControlTests.cs` in `XSharp.Tests/`. Both controls store serializable state. They store no owner, host, input delegate or graphics object.

### Host contract

- Create one beam for a successful `BlizzardBuffaloControl.Projectile` with `Beam` set. Feed the allocated slot's `Origin`, `Facing == Direction.RIGHT` and rematch flag into `Initialize`. The body already adds the horizontal 26 pixels and owns the 180-update hold. A beam never decrements the ordinary shard count.
- Call `Advance(cameraLeft, cameraTop, holding, interrupted, playerX, playerY, canFreeze)` once per projectile dispatch. `holding` tracks body command 2 in 1F56, normally `Phase.Beam`. The parent copies its substate after activity at 03:CA44. An interrupting weakness may retain the previous command through stagger until 03:CD47 clears the substate. Preserve the command in the adapter if exact interruption timing is required. Use `interrupted` for forced cleanup.
- `RequestWindow` is the startup pulse for the auxiliary 1C/02 allocation. Use group 62 and the current `Frame` at `Origin` when `Visible`. During `TipVisible` draw the same frame at `TipOrigin` with opposite orientation if that allocation succeeded. `WindowLeft` and `WindowRight` are inclusive screen pixels when `WindowActive`. Draw the band from integer world Y − 24 through Y + 23. `WindowTop` is the native low-byte table index. Sound 72 belongs to the projectile.
- Use the local `Hitbox` only for the weapon receiver. ContactDamage 2 is a stored field. The beam player test is the origin interval below, with no automatic HP debit. Gate eligibility on the player's post-hit timer 0A43 and the encounter's shared freeze latch 7F:CD90. On `RequestFreeze`, set the latch before attempting to allocate 1C/04. The native failure path leaves it set. Reset on room initialization or effect release.
- Host the independent `BlizzardBeamFreezeControl` on that effect, begin the player hold, and pass the actual retained hold, player life and any newly pressed input to its `Advance`. The hold survives beam retirement. Follow the integer player origin and use group 62 frame 13. On the one-turn `Release` signal release this actor's hold, clear the latch, emit 2B fragments 0F/10/11/12/0E and play 2C. Ensure owner cleanup releases any surviving hold.

### Static evidence

US X3 SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. IDs and addresses below are hex. Durations and geometric sizes are decimal.

- 03:CCF9..CD25 and 03:CE08..CE9E spawn projectile 20 with subdispatch 02. 08:9D47..9D7B starts selector 0C and helper 1C/02. Group 62 via 3F:8126 has 0C at 3F:B62C and 0D at 3F:B63B. The latter shares the last entry of 0C. After setup, 22 animation ticks reach the marker. The following turn queues cue 72 and starts the window. 01:D025 adds six pixels to the tip and reverses its facing.
- 08:9E73..9F4D and 06:EE81..EE88 move the leading X by four per turn until it leaves [1700,1900) or [0D00,0F00) in rematch. Releasing the hold selects retraction. The next turn moves the trailing X four pixels. Fractions survive, and the tail exits at the same room limit. 02:D636 admits the emitter separately from the window.
- 08:9F91..A0AB and 02:DAB8 use player integer Y in [beamY−26,beamY+26), with X in [tail+4,lead) facing right or [lead,tail−4) facing left. 06:EE73 has radii (10,26). 08:9E86 offers weapons a different receiver pass through 04:CB74 after reloading HP 32 each active turn. The host owns weapon arbitration.
- 01:CFB7..D15C uses 04:D1CA and 04:D1EF to enter and leave player state 1E. Selector 04 at 3F:B5FB has an immediate marker. One initialization turn and one marker turn precede the first 30-turn count. 08:85F0..8606 forms (current XOR previous) AND current. Any nonzero newly pressed bits count once per turn. Each completed window with fewer than eight such turns resets both counters.

### Scope

The tests pin the source spans and exercise the two arena bounds, both directions, marker timing, clipping, half-open contact edges, retraction, short releases, freeze input and save continuation. Run `FullyQualifiedName~X3BlizzardBeamControlTests` with optional `XSHARP_TEST_ROM_X3`.

The model exposes the display geometry and requests. It does not write HDMA, schedule or reserve slots, render, arbitrate weapon damage, play sound or mutate the player. It collapses the final cleanup dispatch into retirement and clears immediately on explicit host interruption. Degenerate inverted spans are hidden. The native offscreen scratch-register residue, helper-slot scheduling, controller interruption paths and rendered scene still need comparison.

## Blizzard Buffalo ice fragments

The supplied X3 US image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
These five pieces use the small-effect pool. The hostile projectile with the
same numeric ID has a different dispatch table.

### Adapter contract

On `BlizzardIceControl.Result.SpawnFragments`, attempt `BlizzardFragmentControl.Count`
small-effect allocations in `VariantAt(index)` order. For each successful
slot, call `Initialize(ice.Origin, variant, ice.Right, slotIndex, draw)` once
on its first admitted dispatch. Supply a zero-based index from the 40-entry
pool and the host’s shared X3 byte supplier. A failed allocation skips that
variant and consumes no random bytes. An optional sixth argument supplies
the previous occupant's position if the host tracks slot fractions.

Call `Advance(cameraLeftTop)` once on each subsequent admitted dispatch.
Draw only when `Visible` using `Group`, `Frame`, `FacingRight` and `Origin`.
Keep the slot alive while `Active`, including hidden updates. The fragments
have no contact, weapon response, terrain collision, audio or parent-count
side effects. The ice actor owns the single break cue and its retirement.

### Reviewed routines

| Local address | Integration detail |
|---|---|
| `08:9E3C..9E72`, `02:D9C0..DA1A` | The ice requests selectors 0F, 10, 11, 12, 0E and queues cue 2C once. The factory copies the integer position and orientation and clears the optional bounce coordinate. |
| `02:D859`, `00:DB07..DB29`, `00:F57D → 00:F67C → 02:FD2B` | Effect 2B uses 32-byte slots starting at 1818 and ending before 1D18. Each slot’s bit 5 relative to the pool base chooses the display parity. |
| `06:E423`, `03:CE7D`, `3F:8126 → 3F:B59C`, `3F:B640..B658` | The projectile inherits the body assembly plus one, group 62. Each fragment holds one image for 255 updates and loops. Spawn order maps to frames 25, 26, 27, 28, 24 in decimal. |
| `02:FD6F/FD7C`, `04:BE35`, `06:DAE6/DAF6` | Two independent draws select signed horizontal and upward speeds via mask 0E. Facing has no influence on the velocity. Setup returns before motion. |
| `02:FD95..FDD8`, `02:D58A`, `02:D928` | Latch slot bit 6 when the incoming upward speed is nonpositive. Increment the byte clock, then retire before motion if the integer origin lies outside camera-relative [−64,320) × [−64,288). |
| `02:FDD9..FDF2`, `02:D6F8/D78E`, `04:B94A`, `02:D636` | Subtract 48 subpixels from upward speed, move and advance animation. Even slots submit on odd movement updates. The display window after motion is [−32,288) × [−32,256). |

The tests cover selector order, draw masking, acceleration, the apex flag,
alternating submissions, edge coordinates, retirement, fraction reuse and
both snapshot formats. The optional `XSHARP_TEST_ROM_X3` check pins source
regions. A fixed-camera case at (5888,768) with launch at (6080,943) and two
zero draws crosses the outer window on movement 54 and retires on update 55
after setup. These cases derive from static source inspection. Actual pool
contention, dispatch order, palettes, rendering and live playback remain
host validation work.

## Blizzard Buffalo movement effects and ice break

Static inspection of the supplied X3 US revision `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The two requests are small visual effects. The charge impact's **horizontal shake countdown** is the shared signal that breaks distant embedded ice.

### RequestHelper

- `BlizzardBuffaloControl.Advance` raises `RequestHelper` once in `PreparingEntry`. At `$03:C975 → $03:CDB1` the boss sets bit 1 of `$3D` and attempts one allocation via `$02:D859`. Failure returns without a retry. Success creates effect `$1C/00` with group `$62`, layer field `$12 = 4`, owner slot in `$1A` and cached mode zero in `$1C`. Keep the child attached across attacks.
- `$00:F55F → $00:F636 → $01:CFB7` selects role 0 at `$01:CFC2`. Retire on `$1F54 == 4` (boss defeat). While owner `$3D & 3` is zero, clear the cache and skip display and animation. On a nonzero mode change, restart selector 2. Submit the effect before advancing its clock.
- `$01:CFF4` copies the owner's display flags plus 2. `$06:D9FA..D9FF` offsets the integer body position by (−26,−4) facing right or (+26,−4) facing left. `$3F:B5E1` loops frames 8, 9, 10 for two ticks each. Roles `$1C/02` and `$1C/04` are separate beam-related helpers.
- Model the latch at the action transition. Set at `$03:C977/CB45/CC39` for entry, charge and grab run. Clear at `$03:C995` on braking, `$03:CB99` after the charge pause, `$03:CC77/CCCB` on grab recovery, or `$03:CA76` on weakness. It can remain active during a stationary pause. A velocity test misses that distinction.

### RequestTrail

- `$03:C904` clears the clock once. `$03:CDE0` counts movement calls across actions, resets on five and attempts an allocation even if the slot pool is full. Calls follow movement at `$03:C980/CB52/CC42/CC80/CCAC`. These correspond to entry, charge, grab run, carry and released run. No random draw or independent sound occurs.
- `$02:DF8A` spawns small effect `$10`, already initialized at state 1, substate `$10`, group `$17`, selector 0. Spawn at the **moved integer position before wall correction or grab turn**, 40 pixels behind the current facing and 32 down. Horizontal speed is zero and upward speed is 192 subpixels (0.75 px/update). The result flag alone loses the pre-correction point when a wall hit or turn coincides with the fifth move.
- `$02:F263 → $02:F35B` checks the incoming end marker, otherwise advances animation, moves without gravity via `$02:D78E` and submits via `$02:D636`. `$3F:8045 → $3F:A97E`, script `$3F:A98E`, gives frames 3, 4, 5, 6, 7, 31 for 6, 5, 5, 3, 3, 2 ticks followed by terminal 31. After 24 movements the next dispatch retires the effect.
- Both effects compete with fragments for the 40 small slots at `$1818` with stride `$20`. They can affect allocation success and fragment display parity. Neither effect sets a break flag, damages a spike or changes `LiveShards`.

### Link to ice break

- On charge wall impact `$03:CB6B..CB7B` calls `$04:D580` with duration 40, amplitude 2 and period 1, then queues cue `$49`. This writes `$1E89` and enables bit 0 of `$1E88`. Bridge `Result.Shake` to a shared `SteppedShakeControl.Begin(40, 2, 1)` in the host. The vertical shake counter `$1E8A` is separate.
- The normal pass runs hostile projectiles at `$00:D9BB`, boss actors at `$00:D9D5`, camera at `$00:DA0D`, then small effects at `$00:DA20`. `$00:DFC6` sets direct page `$1E58`. `$00:E317` decrements `$31` (absolute `$1E89`) before toggling the visible offset. Call `Advance()` on admitted camera updates. In an uninterrupted pass the initial camera update reduces 40 to 39. Distant embedded spikes read 39 through 1 on the next 39 projectile passes, then zero unless rearmed.
- Feed `BlizzardIceControl.Input.Shatter` from the countdown's `Active` state at the projectile pass. The visual offset alternates through zero while the timer stays active. At `$08:9E17..9E3C` owner overlap via `$04:CC5C` or nonzero `$1E89` breaks an embedded spike before weapon handling. A flight update that embeds still takes the flight path until its next dispatch. Lethal weapon contact separately reaches the break routine. Boss defeat at `$08:9D87` takes forced cleanup first.
- Regression targets include a fifth movement coinciding with wall correction, failed helper allocation, a distant spike on an offset-zero shake tick, the last active and first inactive timer values, and a newly embedded spike during shake. Exact scene scheduling and rendering remain unverified.

## Blizzard Buffalo atlas integration

Use the existing `XSharp/Assets/Sprites/Enemies/Bosses/X3/Blizzard Buffalo.png` (662 x 287 RGB, SHA-256 `4c60b692cb06c50df82fd6c07a105421733e34749da31d5d629fb960cfd781a2`). The X3 project links it as the embedded resource `XSharp.Bosses.X3.Assets.BlizzardBuffalo.png`. The loader prefixes assembly name and `.Assets.`, so the lookup passes only `BlizzardBuffalo.png`.

Call `BlizzardBuffaloAtlas.Precache(Engine)` in the asset precache scope. Use `BlizzardBuffaloAtlas.Sheet` for the sheet and palette. Disable automatic animation advancement. Each sequence takes the simulation's decimal `Frame`, except for the three strip segments. The unreferenced gaps in group `$62` use one transparent pixel. Hotspots are relative to the top-left edge.

| Sequence | Frames | Adapter behavior |
| --- | --- | --- |
| Body | 0-18 | Default left. Set direction from the controller. All poses end at origin Y + 32, exclusive. |
| Helper | 8-10 | Group `$62`, selector 2 at `$3F:B5E1`. Apply the owner's facing and the adapter's exhaust position. Only two yellow cells appear on the sheet. Frame 10 holds the larger frame 9 cell for its own two ticks. |
| Trail | 3-7, 31 | Group `$17`, selector 0 at `$3F:A98E`. Frames 3-7 share sheet row 200 as the Y anchor. The final six scattered pixels form one rectangle. Its hotspot Y=5 keeps the last row at the effect origin within the native vertical span. |
| Shard | 4-7 | One supplied ice tile. Flip vertically on 5/6 and mirror horizontally on 6/7 XOR the actor's facing bit. |
| Shard | 15-18 | The two supplied spikes point right. On 17/18 mirror when the actor faces left. On 15/16 rotate the visual 270 degrees to point up and keep collision independent. |
| Freeze | 13 | Group `$62` selector 4 holds the 32 x 40 lattice at hotspot (16,24). |
| Fragment | 24-28 | Preserve owner orientation and the controller's visibility cadence. Use image ID independently of allocation order. |
| Beam | 0, 29-32 | The startup selector grows through the five cells. The sustained selector holds 32. Both the primary and opposing edge can use this sequence. |
| BeamStrip | 0, 1, 2 | Left cap, repeatable center column, right cap. Sizes are 27 x 48, 1 x 48 and 27 x 48 with hotspot (0,24). Offset each segment in world order and disable mirroring. Handle short spans without negative repeats. |

### Evidence and limitations

- The group `$61` body program at `$3F:B4B7` references 19 frames. The supplied X3 USA image's coordinate tables at `$0D:A2DD` and `$0D:A316` were read as metadata using the convention in `EnemyExtractor/SpriteExtractor.cs`. No tiles were decoded. The group `$62` program at `$3F:B59C` confirms selector 4 uses 13 and selector 13 holds 32.
- The PNG has 16 complete body poses. Frames 8, 15 and 17 reuse 9, 14 and 7 respectively. Their frost or forearm overlays differ. Ground spikes reuse the side spikes by visual rotation. Fragment ordering and small trimmed margins are inferred. The three strip slices approximate the beam window and do not implement native per-scanline clipping.
- The solid key is RGB `008080`. Both body color variants and the ice effects use 31 other colors. The exhaust and trail add eight, giving 39 opaque colors plus transparent index zero. The palette keeps each exact RGB value. No unrelated sheet annotations, credits, weapon swatches or lower-row effects enter the selected rectangles.
- Read-only checks covered every active body and child index, bounds, hotspot containment, body support row and palette coverage. Mirroring and scene timing still require visual validation.

## X3 Blizzard Buffalo audio integration

Verified the supplied X3 image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) against both `level.json` source IDs and the body and projectile SHA-256 spans in `docs/bosses/review/X3-BlizzardBuffalo.md`. Addresses below refer to that revision. Commands are hexadecimal.

### Music and admission

| Trigger | Command and evidence | Host behavior |
| --- | --- | --- |
| Stage music request | `$00:9B98` indexes `$86:890B` by `$1FAE` and calls the dispatcher at `$00:84CA`. Stage 02 selects `14`. Stage 12 decimal (`0C`) selects `29`. | The level owns this request. Neither supplied package declares `level.json.music`, an ambient audio entity or a Lua script. Verify level startup separately. |
| Admission | At `$03:C8A1`, a cleared stage skips entry. A rematch waits for player state zero. `$03:C8CD` uploads bank `5F` via `$00:850F` on both routes, before checking `$1F39`. | Prepare the overlay even with music disabled. The bank number is an upload selector. Do not play command `5F`. |
| Introduction | `$03:C8D9` requests `27` via `$00:84BC` when `$1F39` is nonzero. This precedes rematch setup 05 and the transition wait at `$03:C8F0`. | Consume `BlizzardBuffaloControl.Result.Song` once at admission. The controller may remain in Loading. |
| Fight | `$03:C9F2` requests `1A` under the same gate on player unlock, one alternate update after HP reaches 32. | Pass `Input.MusicEnabled` on each dispatch. The controller owns filling and the handoff. Generic `Boss.OnThink` finishes filling on the 32nd increment and the legacy boss music aliases select X1 tracks. |
| Rematch cleanup | `$03:CDA4` calls `$04:D8E1`, which reads `$86:8917` and requests `29` via `$00:84BC`. | Resume the refight stage stream on completion. The body defeat output starts cleanup and supplies no return song. Do not resume `14` on normal victory by analogy. |

The dispatcher also suppresses music when either low bit of `$1FB2` is set. Check host music policy separately from the body's `$1F39` gate. Keep one music owner across door closing and admission. Use `BaseEngine.PrecacheNativeMusic` during loading and `PlayNativeMusic(OriginalGame.X3, command)` for each selected song.

### Cue order and ownership

`$01:8000` computes signed half-distance from actor X to player X, clamped to -127 through 127. `$01:802B` centers the request. The current `PlayNativeSound` API has no pan argument.

| Call site | Cue and context | Condition |
| --- | --- | --- |
| `$03:C9D5` | `15` Common, centered | Once per actual HP increment. The final unlock has no fill tick. |
| `$03:CB77` | `49` Common, panned | Charge wall impact after the shake request. Timed expiry, grab contact and the carried-player slam have no corresponding call in the reviewed body. |
| `$03:CBF0` | `70` Overlay-5F, centered | Selector 0A release marker, after each of three shard attempts. Allocation failure still consumes the attempt and queues the cue. |
| `$03:CF2C` | `71` Overlay-5F, panned | Beam choice at HP below 17 with no live shards. This precedes the later allocation at `$03:CD05` and survives its failure. |
| `$08:9EB8` | `72` Overlay-5F, centered | Only the allocated beam, at the selector 0C end marker before selecting 0D. Parent defeat at `$08:9E9A` bypasses this path. |
| `$08:9E6C` | `2C` Common, centered | Shard fragmentation once after the five `2B` effect attempts at `$08:9E3C`. Initial floor or wall embedding and routine owner cleanup are separate paths. |
| `$04:CF34/CF48`, `$03:CA61` | `34`, `20`, `21` Common, panned | Punch IDs 19/1A request 34 before subtraction. A surviving damaging hit requests generic 20 and then Buffalo's 21. Lethal resolution bypasses 20 and 21. |

`Advance` runs the action before the hit. Preserve both `Result.Cue` and `Result.DamageCue` when they coincide. Audit `Weapon.OnHit` and `Enemy.PlayNativeDamageSound` before adding generic sounds. The host punch path selects 34 in place of 20, so compare its ordering with the native sequence separately. Use `NativeSoundRequested` and `NativeMusicRequested` to test command order without requiring a device.

### Installed Sandbox metadata

- Inspected `XSharp.LevelSandbox/bin/{Debug,Release,x64/Debug,x64/Release}/net9.0-windows7.0/Assets/Sounds/Native/X3`. All four music manifests point to existing MP3s with loop metadata for 14, 29, 27 and 1A.
- `Sfx/context-aliases.json` maps `Overlay-5F` to `Song-14`, `Song-27` to `Song-1A` and `Song-29` to `Song-17`. These are effect bank aliases only. Keep distinct music IDs.
- `Sfx/Common` has the six common cues above. Both Common and Song-1A omit 70, 71 and 72. The three files exist under the Song-14 manifest with 6841, 29026 and 22317 audio frames respectively. All nine reviewed effect entries have no loop.
- Explicitly prepare `PrecacheNativeSoundContext(OriginalGame.X3, "Overlay-5F")` in the loading path and pass that context for 70 through 72. Selecting the current song context would lose these cues during battle. Keep Common for the other requests.

## X3 stage 12 admission for Blizzard Buffalo

**Conclusion.** The exported geometry and placement distinguish this arena from every other fight. They cannot establish which portal the player used. A host can admit an already-arrived player conservatively. Keep the portal transfer and return as separate work.

### Evidence in XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel

- level.json identifies X3 stage 12 ($0C). events/native.json #75 is the only type 3, ID $52, variant zero placement. entities/entities.json [44] is its original_object at (3456,1152). The three colocated events are palette controllers. The adjacent bosses are #71 ($58) at (3200,1152), #76 ($55) at (3968,896) and #83 ($53) at (3968,1152).
- Foreground scenes 77 and 78 cover [3328,3840) × [1024,1280). Every 16-pixel cell in [3344,3824) × [1056,1216) is empty. All other cells in those two scenes are solid $3B, including the full-width floor at Y 1216. The alternate palette snapshot has the same foreground tilemap.
- No trigger_camera_lock covers this room. The package has checkpoints 0, 1 and 2 only, and no imported entity at any of the eight type 0, ID $0D hub portal locations. Door #54 at (2552,1079) leads elsewhere. The neighboring palette activation rectangles overlap several rooms.
- See docs/bosses/encounters/X3-BlizzardBuffalo.md and BlizzardBuffaloControl.Waiting. The rematch path waits on player readiness, bypasses the stage clear bit and requests setup 05. That setup value does not establish the portal number. Other placements at (2944,1152) share a room and need a selector. This test must remain specific to Buffalo.

### Conservative host policy for an already-present placement

1. Check the game, stage, original placement and variant above before the first Advance. Defer while another owner is active. Do not admit from event visibility alone.
2. Require a live player with positive HP, inside the open interior and visible in the arrival viewport. Wait through death, NoClip, PlayerSpawning, InputLocked and CrossingBossDoor. A landed check is a conservative host guard as in OverdriveOstrich.OnThink. Treat an explicit conflicting portal selection as a veto.
3. For a controlled room entry use Engine.Camera.LeftTop = (3328,1024) and the standard 256 × 224 view. This narrows the accepted player origin to [3344,3584) × [1056,1216). A host-provided CameraConstraintsBox of [3328,3840) × [1024,1248) permits scroll X 3328..3584. This is a proposed room setup inferred from geometry. No exported trigger or checkpoint supplies that box.
4. Claim TryBeginPlacedEncounter(true) once when ready. Keep the camera stable through loading. The body relocates to (3648,1183) then brakes at (3520,1183) after 64 movements. Let combat scroll within the room. Do not reapply the entry gate after admission or while resuming a fight.
5. Reject arbitrary in-room camera scroll for initial entry. A camera at (3584,1024) would place the body at X 3904 in the next room and brake at 3776. If proving an actual portal transfer is required, defer until the host has that evidence. BaseEngine.OnRematchDefeated releases ownership but does not return to the hub.

### Proposed checks

- Read both JSON records and the two foreground scenes from the package. Assert a unique matching placement, empty interior, continuous wall/floor and no destination trigger. This catches future import changes.
- Admit once from a prepared arrival at camera (3328,1024), grounded player near (3376,1200) with position resolved by the player collider. Assert one setup request, a single boss owner, movement to the braking point and no ordinary-stage reward on completion.
- Reject a hub or neighboring player even with the event loaded. Check camera X 3327, 3329 and 3584, a wrong Y page, player X 3343 or 3584 and Y 1055 or 1216. Delay a busy player and admit on the first ready update. Move the camera right after admission and reload a mid-fight save without reinitializing the boss.

Static package and source review only. Exact native destination scroll, spawn, portal selection and transit timing remain unverified.
