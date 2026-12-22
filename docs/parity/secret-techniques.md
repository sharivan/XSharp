# Secret techniques

The three techniques are being ported independently. This document separates
retained original code, implemented attacks, acquisition scenes and runtime
comparisons. Extracted source alone is not evidence of a working ability.

| Technique | Current delivery |
| --- | --- |
| X1 Hadouken | Native command parser, cast, projectile, damage identity, source art/audio and saves are connected. Secret-capsule admission/visit persistence, acquisition overlay reward, Light/text HUD and the native player wait/celebration/crystal bridge are implemented; complete placed capsule acquisition scene remains pending. |
| X2 Shoryuken | Native command parser, body motion, ascent hitbox, flame/trail art, ownership and saves are connected. Secret-capsule admission is implemented; complete acquisition scene remains pending. |
| X3 Z-Saber | Stored charge, ground/air action, melee, upgraded wave, attached damage, source poses/palette/audio and save continuation are connected. Native story acquisition remains pending. |

## Reproduction and extraction

```powershell
python tools/parity/extract_secret_techniques.py --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --hadouken-art --output XSharp.Assets.X1/Techniques
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --shoryuken-art --output XSharp.Assets.X2/Techniques
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --saber-art --output XSharp.Assets.X3/Techniques
python tools/parity/verify_hadouken_reference.py
```

ROM SHA-1s, byte ranges and hashes are in `secret-techniques-source.json`.
The extractor rejects other revisions. Prepared Hadouken resources live in the
optional data-only X1 assembly; gameplay does not read a ROM. All art/audio and
the projectile entity are declared during Player's level precache.

## Hadouken testing

For Sandbox startup, environment options `XSHARP_HADOUKEN=1`,
`XSHARP_SHORYUKEN=1` and `XSHARP_Z_SABER=1` grant the respective ability.
Use `XSHARP_PLAYER_MAX_HEALTH=32` to start at the32 HP required by the first
two attacks. The console equivalent is `sv_cheats 1; player_max_health 32`;
it raises current HP with the capacity only if X was already at full health.
The override belongs to the session, survives checkpoint reloads/saves and is
cleared with `player_max_health 0` to restore normal heart-tank progression.
This does not collect heart tanks or satisfy other native capsule prerequisites.
Use the X3 player/buster profile for the saber charge sequence.

The original secret-capsule admission is now available through
`RegisterHadoukenCapsuleVisit()`. Call it once per capsule actor initialization,
not once per proximity/update. Source87:CA86 increments the visit count before
inventory/HP checks, saturates at5 and leaves it unchanged once owned. The count
is retained in SessionContext across checkpoint reloads and snapshots. Admission
requires all four acquired X1 parts, eight hearts, four reserves, completed
Mavericks and exactly32 HP. Reserve energy is not tested. Source80:F26F identifies
1F9C as heart flags;1F7C/40 is a separate boss-completion flag, not another heart
or a raw entity property. Owning weapons alone is not used as a substitute.

`CampaignGameManager.RecordMaverickDefeat(game, stage)` records distinct original
Maverick stages1..8 by game. A campaign configured with `SourceGame` (or the
existing `NativeExitGame` fallback) records these during final stage-boss defeat.
Fortress stages and another game's clears cannot satisfy the X1 requirement.
Custom game managers can override `HasDefeatedAllMavericks`; demo/test sessions
have no implicit completed campaign. Existing saved authored level names are
preserved without guessing their original game/stage identities.

X2's `InspectShoryukenCapsule()` checks its source-specific acquired parts,
eight hearts, four reserves and32 HP. The capsule's source admission has no
visit counter, Zero-part or reserve-fill requirement, and does not test X1's
separate all-bosses flag. Both policies are checked against an independent bounded
65816 interpreter executing retained ROM bytes and reward lookup tables, with
4000 changing inventory/HP/progress cases per game.

X1 acquisition commits through overlay actor4E, not Dr. Light's hologram5C.
`X1ArmorCapsuleOverlayEffect` now hosts the source script for the four parts and
the special Hadouken reward. Its flag40 requests the award on both marker updates;
the engine callback is idempotent. Hadouken uses the native arm overlay and records
arm ownership, but does not re-equip/reinitialize the ordinary arm ability.
These components do not yet enable the complete placed capsule/dialogue scene.

With X1 resources mounted, `set player_hadouken 1` grants ownership for testing.
`XSHARP_HADOUKEN=1` is the equivalent host environment option. C# hosts may set
`engine.PlayerHasHadouken`. Ownership belongs to GameManager's SessionContext,
independently of equipped armor. This test grant does not emulate the five-visit
special-capsule prerequisite or award sequence.

With **exactly 32 HP**, execute Down, Down+forward, forward, then press or release
Shot. The direction stages each reload 20 admitted player updates. Direction
changes are held-state comparisons, and facing is read afresh at each stage.
The expiry update still performs that stage's comparison. Opposing/extra
directions do not match. Admission rejects a conflicting charged projectile,
special weapon or inhibited player state. The source permits states00/02/04/0A;
it does not impose a separate armor check after ownership is acquired.

Player action42 freezes displacement while retaining velocity, starts image82,
continues image83, and emits weapon04 with voiceAF when selecting image84 on
update18. The actor returns to normal control on update43. Allocation failure
does not restart the cast or suppress the already-requested voice. The weapon
has one further setup update before movement, then moves four pixels per update.
Its rectangle is offset(0,-1), half extents(10,12). The common native receiver's
weapon04 damage is32; native target-specific resistance rows remain authoritative.
Lethal contact can continue flight; a surviving target selects the independent
impact/removal path. General host culling uses the current camera with a32-pixel
margin; exact native slot-recycling and culling-edge parity remain separate.

`x1-hadouken-native.csv` retains all88 consecutive CPU updates from the private,
muted, unthrottled **Snes9x** experiment. The native Stage Select and Penguin
initialization ran normally. Preparation changed only intro completion,
inventory/capacity/HP; stage, coordinates, palettes and action bytes were not
written. The cast is relative5..47; emitted weapon initialization is relative22,
speed setup23 and first displacement24. `image` normalizes the original trace's
misnamed `animation` column (native actor+17). The unrelated native+22 field and
incorrectly sampled weapon-image column are deliberately omitted.

`x1-hadouken-native.png` is the video screenshot at relative28. The reconstructed
image2, right-facing OAM and palette40 match all237 opaque pixels at the retained
image association. This is an art/palette check, not a CPU-to-video origin/latency
comparison. The capture's CGRAM/OAM files were actually WRAM fallback reads:
this Snes9x configuration exposes neither PPU domain. They are excluded from
evidence. VRAM is valid and its tile32..39/48..54 bytes match raw ROM uploads
85:A963/A968. The capture host now checks domain availability before dumping.

## Shoryuken and saber source boundaries

X2 uses forward, Down, Down+forward and the same timed Shot-edge convention;
its final admission additionally permits native ground-dash state14. State0A
is landing in both games, not an airborne jump. Ownership is
1FB1/80. Action42 loads VX0661, up-positive VY08B3 and word4A54. The movement
helpers prove that54 is vertical deceleration and4A horizontal deceleration,
not the reverse. Do not interpret graphics transfer008707/Y1A as a sound call.

The connected Shoryuken is enabled with `set player_shoryuken 1`, the environment
option `XSHARP_SHORYUKEN=1`, or C# `engine.PlayerHasShoryuken=true`. It requires
exactly32 HP and uses forward, Down, Down+forward, followed by a Shot edge. The
native capsule prerequisites/award sequence are not bypassed implicitly by level
placement; these are explicit testing grants. Ownership persists in SessionContext.

Prepare freezes motion for six updates while retaining pre-cast velocity, then
launches on update7 without moving that update. The following motion uses
independent54/4A acceleration. On the23rd moving update the horizontal speed
crosses zero; that small backwards displacement still occurs before stored VX
is cleared. Falling clamps only the high byte of up-positive VY, retaining its
fraction after integration. This yields the original bounded fractional cycle.
Player damage is suppressed until the landing animation completes.

Weapon04's damaging box is offset(+6,-8) facing right, half extents(12,23), and
only exists while up-positive VY is nonnegative. The original09F5 check is the
velocity high byte, not an animation marker. Common receiver damage is48 on
even global updates; odd updates request a non-damaging trail. Each allocated
small actor09 consumes exactly two RNG draws, chooses static image3/4, moves
backwards with initial speed0100+random.low, accelerates vertically by08 and
retires after32 updates or when the player's action lock ends. The source
12-slot small pool is applied when original object slots are enabled.

The Hadouken weapon's native +8D lock also prevents a second command while the
previous projectile remains alive; Shoryuken's +7D weapon lock is tracked
separately from ordinary shot ownership. Native target-specific damage rows
still decide resistances. Mixed foreign armor does not yet have source-native
Hadouken/Shoryuken pose replacements.

X3 ownership is1FB2/80. Stored saber readiness is Player+B7; +A3 is a deferred
action request and must not be used as the saber flag. Charge release without
the arms and maximum upgraded charge populate the stored state differently.
The next fresh Shot consumesB7 before selecting ground5C/air5E or a wall/ladder
request20. That request is not an in-place melee entity:04:A363/A43B set the
deferred actionB8=8; the fourth word ofA60E isA881, requesting ground5C. Loss of
support then resumes the corresponding air phase. The saber uses alternate X
sprite sheets33/34, arms35, body36 and legs37, including their own DMA uploads.
The prepared110-frame player atlas and30-frame weapon atlas reject unresolved
tiles; frames16..21 use the shared contact upload24 rather than neighboring
flight pixels. The port uses the stored buster controller rather than a generic
selectable weapon that bypasses those gates.

## X3 Z-Saber weapon records

The X3 US image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`)
uses the shared nine-entry weapon pool at `$10D8` with a stride of 64 bytes.
`$02:D8C4` finds the first free record. Clearing it at `$02:D933` leaves
the fractional coordinates, hitbox pointer and byte at `+3A` available for reuse.

- The blade clears its counter and previous flags at `$01:8CD3`. On a change
  to a flag byte with bit 6 set, `$01:8D54` checks the arm upgrade and calls
  `$01:8E07`. Even if no second slot is available, the caller increments
  `+3A` and has consumed the marker. No delayed wave is queued.
- The wave reads the blade's previous integer position and offsets X by 32
  pixels in the facing direction before the blade follows its owner again.
  Both actors keep their own slot fractions. A disabled contact at
  `$01:8DC2` leaves the last active ground or air rectangle in `+20`.
- `$01:8E4B` clears the wave counter and installs `$B85F`. Flight checks
  the previous submission at `$01:8E9B`. The bounds in `$02:D636` include
  -32 and exclude 288 horizontally and 256 vertically at native resolution.
  The engine extends these margins with the configured viewport.
- On attachment, `$01:8F44` changes the weapon index in place. After the
  fourteen-update delay, `$01:8F07` copies only the target's integer position.
  Reflection and termination retain the slot until the following dispatch.
  The attached wave has a separate decision about whether to follow its target.

### Attached beam and camera scroll

`$01:8EB6` decrements the wait and returns without submitting the beam,
including the transition from 1 to 0. On update 15 and subsequent updates,
`$01:8EC3` reads the target's occupied byte, HP and last submission
(`+00`, `+27`, `+0E`). A missing submission ends the attack before moving
the beam or applying the next damage pulse. The weapon pass can run before
the target refreshes this flag. Testing the new camera against the current
target here would move the cutoff by one update.

Head Gunner, Crablaster and Trapper expose the result of their own
submission call independently of torpedo acquisition eligibility. For other
receivers, including cross-game bosses, the engine records the common
`$02:D636` integer test after actor dispatch from the first attachment.
Render blinking does not affect this value. Actor-specific paths that omit
submission can still differ on receivers without an explicit flag.

Head Gunner at `$07:C4F5` and Crablaster at `$07:B6F6` also dispatch
`$02:DDF6` during drill stun. At `$02:DE90` the hurt routine refreshes
submission with 32 pixels of padding and checks lifetime with 64 pixels.
The usual player contact pass does not run during this routine. The
gunner attachment test raises its HP explicitly because its normal 18 HP
would produce a lethal hit and skip attachment.

The native selector 16 reaches its terminal images on updates 28, 43, 58
and 73. `$01:8F28` toggles the horizontal flip on the first three terminals,
adding vertical flip on the second. The final terminal clears the stored
damage and branches at `$01:8F26` to the draw submission. It contributes
one last visible frame with no fourth damage pulse.

The muted `--saber-contact` check deliberately forces a contact with a
distant boss, then exercises a nearby receiver in both directions. It
compares HP, orientation and visibility through retirement. This isolates
the attachment from the collision geometry and does not certify the
original boss fight or rendered pixels.

`X3SaberSlotTests`, `SaberControlTests` and `X3RideArmorSlotTests` cover
allocation pressure, trigger timing, motion, hitbox reuse, reflection and
continuation from saved state. These are controller and integration checks.
Full-scene replay parity has not been established.

## Z-Saber testing

### Saber Neon: dash classification and held-Jump window

The X3 source dispatcher at `04:AEF9` calls `ADEB`. Both horizontal dash
states54/56 and upward states68/6A select the **ground** saber request5C via
`AF07/A881`, despite having no floor contact. `94F5` initializes the ground
animation and falls through into its handler. With the buster selected, losing
support reaches `9539/9871` even without a fresh Jump edge: upward speed becomes
`0553`, acceleration40 and retained horizontal speed0178. State5E's entry then
defers motion for one update. Its first moving update checks **held** Jump;
missing it cancels ascent before applying gravity. This differs from the
ordinary stored-buster Neon Jump's fresh-edge admission.

The previous engine path started a directly airborne slash while horizontally
air-dashing. It missed the support-loss impulse. It also read velocity after
dash recovery had already cleared VX. The adapter now preserves the incoming
dash/recovery classification and velocity before replacing that motion with
the saber request. Both directions follow the same reviewed ground-to-air
transition. The ground controller also performs that transition on its entry
update and applies the impulse on support loss independently of a Jump edge.

A muted private BizHawk `BSNESv115+` capture on the pinned X3 USA ROM checks
horizontal/upward active dash and recovery, sweeping Jump from two updates
before the saber request through four updates after it. Boots-only08 and
Z-Saber ownership are prepared; walking, charge, projectile retirement,
jump, dash and saber use pad inputs. No position, velocity, contact, charge,
camera or palette is forced. In all four routes, holding Jump by request+2
retains the ascent; starting at+3 misses it. On the request update VY is0553,
the next entry retains it, and the first moving update produces0513 when held
or downward0040 when released. This is a measured window in this fixture,
not an assertion that display-frame offsets ignore lag in every scene.

`XSharp.Tests/Fixtures/Armor/x3-saber-neon.csv` retains28 consecutive windows
(572 rows, including their initial samples); the adjacent manifest records
ROM/core and raw, retained, script and state hashes. Windows stop before native
floor clipping or at request+20, allowing collision-free position translation
without inventing the original floor. Hosted Player tests compare544 updates
of position, velocity and retained air speed exactly. Ordinary X2/X3 Neon traces
remain independent regression cases. Original landing geometry, all-level/RNG
parity and pixel comparison are outside these free-flight measurements.

The active slash owns input and rejects another air dash. An actual weapon
selection change cancels it, including L/R cycling, and an accepted hurt
transition cancels it before applying knockback. Invalid/unavailable selections
do not cancel the action. Cycling is consumed once per sampled input, so the
normal weapon handler cannot cycle a second time after the cancellation.

Validation on2026-12-03:65 focused engine tests and the full suite of6,100 tests
pass (34 existing skips). Thirty-three capture/retention tool tests pass; the
source receipt regenerates identically. Demo/smoke and the isolated Sandbox
build without warnings/errors. The muted production DX9 `--saber-neon` check
executes both dash routes, late held Jump, actual melee emission, rejected dash
and weapon-change cancellation with unchanged sound/sprite caches and no ROM.
It deliberately disables world collision to isolate motion from Penguin's
geometry; the original free-flight comparison remains the separate28-case test.

Regenerate the capture and retained free-flight fixture with an initialized X3
intro BSNES state (the probe walks normally from that prepared starting point):

```powershell
python tools/parity/capture_pause_menu.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --bizhawk "C:/Program Files/BizHawk/EmuHawk.exe" --state PATH/intro.State --wait-frames 0 --probe-saber-neon --output PATH/capture --timeout-seconds 240
python tools/parity/retain_saber_neon_capture.py --capture PATH/capture
python tools/parity/extract_secret_techniques.py --check
```

Select the **X3 player/buster profile before level precache**, mount the X3 asset
package, and use `set player_z_saber 1` (enable `sv_cheats` if the host requires
it). `XSHARP_Z_SABER=1` and C# `engine.PlayerHasZSaber=true` are equivalent
ownership grants. This flag is stored in GameManager's SessionContext and does
not require full health. It does not emulate Zero's native award cutscene.
The saber stock sequence uses the X3 charge controller, with no arm upgrade or
X3 arms; equipping a foreign arm family selects that family's own charge policy.

Without an arm upgrade, charge to the ordinary full shot, release it, and then
press Shot again after that charged projectile retires. With X3 arms, charge
to the maximum upgraded level, release the first stored shot, press Shot for
the second, and press again for the saber after the projectile/body locks clear.
The prepared saber palette blinks independently of the buster palette; stored
saber phase0C retires charge particles (01:8509) while retaining that blink. The
stored-ready cue07 continues while the saber is available. Consuming the second
arm shot preserves the existing saber blink clock. Consuming the saber clears it.
The native ground and air scripts emit melee on update8 and normally finish on
update54. Jumping or landing resumes the animation phase rather than restarting
the swing; the airborne slash follows live facing and permits variable jump height.

The melee uses four source rectangles per ground/air family and common receiver
damage10. Equipped X3 arms request a wave at the old melee flag40 change. It
starts32 pixels ahead of the old sword position and travels8 pixels/update,
using offset(-3,0) facing right and half extents(16,19). Common wave damage is48.
These are native common-row values, not universal boss resistance values.

A lethal receiver lets the wave continue. An accepted surviving receiver binds
the wave to the target and changes its native weapon identity04 to05. It waits
14 updates, follows the target for four terminal animation cycles, and resolves
the continuing payload through that receiver's weapon05 resistance. In the
common row this is4. Source02:DE1C subtracts this payload through HP bit40,
independently of the ordinary collision/hurt countdown. The final terminal clears
the payload before the receiver update, so only the first three terminals cause
further damage. XSharp uses the existing health/death notification path without
repeating contact resistance, reflection or invulnerability admission for those
already accepted pulses. Invulnerable initial contact does not bind the wave.

The weapon identity is exposed for actor-specific resistance controllers. Generic
or unrevised targets do not thereby acquire source-native resistance tables.
Mixed foreign armor poses, exact native pool/camera-edge scheduling, detailed
wall/ladder timing, special-weapon combinations and live X3 frame comparisons
remain validation/fine-tuning boundaries. The special capsule prerequisites and
award scenes for Hadouken/Shoryuken, and the Z-Saber story award, are still open.

## Validation

The command tests run a bounded independent65816 interpreter over retained X1
and X2 ROM instructions, covering both facings, press/release, timer boundaries,
all256 action bytes and randomized changing input/facing/admission. Cast tests
compare each update against the retained Snes9x CPU trace. Projectile tests
cover first motion, impact, lethal continuation, final draw and binary saves.
The Player adapter test checks ownership, a single voice/projectile request,
native damage identity and save-state continuation in a device-free host.
The first complete suite run passed5578, skipped34, failed0. This does not claim
a completed acquisition scene or a production-rendered XSharp frame comparison.

The following Shoryuken milestone passed5590 tests with34 skips. The muted
Direct3D9 `XSharp.LevelSmoke --penguin 0 --player-techniques --content-root=XSharp`
run (mounting X1/X2 asset assemblies) completed both attacks, a Hadouken mid-cast
binary save/restore, Shoryuken ascent/landing and unchanged asset-cache counts.
It loads the production exported level without a ROM. Direct3D9 could not create
its device on the isolated desktop (`D3DERR_INVALIDCALL`); the successful test
used a hidden, non-taskbar form on the normal desktop. This smoke is functional
validation, not an original-game frame-by-frame Shoryuken comparison.

Hadouken commandAF is named `Hadouken Voice` by the audio extractor, with callsite
81:9039 evidence. `docs/native-audio-renames.json` records its original hash
filename and the regenerated audio/individual-manifest names. Native audio assets
remain local/ignored and were renamed without re-encoding.

The Z-Saber milestone extends the same muted production DX9 smoke to all three
optional asset packages. It exercises ordinary and upgraded saber stock order,
melee/wave emission, jumping during the slash, a binary save/restore in the air
without an arm upgrade, return to gameplay and unchanged sound/sprite cache
counts. Native sound46 is named `Z-Saber Slash`; the rename map preserves its
original hash filename and matching individual manifest. No ROM is used by the
gameplay smoke. Controller tests additionally cover the fourteen-update wait,
three continuing pulses/four terminal cycles and damage through a hurt timer.
The complete core suite passed5603 tests with34 skips and no failures; the
13 focused saber cases also pass after the final presentation/save checks.
All10 native sound naming cases pass. Regenerating the five X3 technique files
produced identical hashes. The Sandbox and smoke host build without warnings.

## Saber facing and standard boss resistance correction (2026-12-03)

The native weapon inherits the player's facing; the beam starts32 pixels toward
that facing and moves eight pixels per update. Engine `Entity.Spawn()` resets
Direction, and `OnPostSpawn()` reapplies initialization Origin. The saber and
impact now carry a separate InitialDirection, and the saber resynchronizes its
controller after post-spawn initialization. Its controller-oriented rectangles
are converted back to canonical local space before Entity's facing transform,
so left-facing hitboxes are not mirrored twice.

The ordinary-enemy damage row is not the boss row. All eight Maverick initializers
(actors52..59, DB06 entries at06:E423..E446) select rows12..19 in a different
order. Each of those rows has weapon02=16,04=8 and05=4. A direct cut therefore
removes16 HP; the wave removes8 initially plus three4-HP attached pulses, for20
total when all pulses apply. The fourth terminal removes the effect without a
fourth damaging pulse. This is not22 damage.

`Boss.GetWeaponDamage` now supplies that standard receiver policy for the X3
saber, including cross-game targets such as Chill Penguin. Actor-specific
resistance/immunity overrides remain available. Ordinary enemies retain their
own/common row (10/48/4), and this does not claim every special boss/phase uses
the eight-Maverick policy. Source bytes, actor initialization entries and rows
are retained in `x3-saber-damage-source.json` and regenerated by
`tools/parity/extract_x3_saber_damage.py`. No runtime ROM is required.

The ground slash also cancels the outgoing dash velocity and dash spark. The
previous adapter left VX alive while returning to STAND, which has no dash
duration controller and could therefore slide indefinitely. A production-player
test now runs both facings through slash completion, ten released-input updates
and resumed movement. Twenty focused saber tests pass. A muted DX9 Penguin
smoke verified both facings and the 16/8+3*4 receiver path through actual weapon
contacts (contacts were injected; spatial collision timing was not measured).


## Hadouken presentation and deferred idle recovery (2026-12-03)

The invisible projectile was a resource-selection bug in the host adapter.
`X1HadoukenWeapon` selected the unrelated LemonShot animation without declaring
its animation names. Resource creation consequently cleared its initial
selection, and the renderer skipped the custom draw override because there was
no current animation. The weapon now owns the prepared native `Original`
sequence in `Hadouken Projectile X1`, selects the controller image directly and
uses the normal Sprite rendering/culling path. Its draw bounds therefore follow
the active native frame, including the legitimate 8x8 intermediate frame.

The retained X1 USA code establishes a separate idle initialization update:
81:95CC requests state00/substate00 and clears55/2F without changing velocity;
81:82F2 initializes idle through81:992A on the following update. Its motion row at
86:B9B1 is `00 00 00 00 40` (zero horizontal/upward velocity, gravity40). The
retained Snes9x cast trace likewise preserves VX on its terminal update and
clears it on the next idle update. Those source ranges are now receipts in
`secret-techniques-source.json`, regenerated by the existing extractor.

XSharp preserves that deferred reset in the existing technique save envelope.
It clears velocity before ordinary input resumes, rather than leaving the old
walking speed alive indefinitely in STAND. The optional envelope field defaults
to false for older snapshots. Hidden locomotion animation callbacks cannot
change motion during the Hadouken cast. Command dash continues to track input,
but cannot replace the movement owned by Hadouken, Shoryuken or an active
Z-Saber slash; the Saber retains its existing jump and cancellation behavior.

Regression cases exercise both facings and left/right/Jump/Dash/released input
during each technique, including standing and dash Saber entry. They check the
Hadouken cast's locked facing/retained speed, released-input recovery, the
terminal-update save continuation and rejected command-dash admission. The
source-art verifier still matches237/237 opaque pixels against the retained
Snes9x reference; this is an art association, not whole-game replay parity.


Validation for this correction: 6,248 core tests pass with34 existing skips;
the three command-admission cases also pass with dash enabled and a valid
standing/floor setup. The muted production Direct3D9 smoke completes Hadouken
in both directions, mid-cast binary continuation, Shoryuken ascent/landing,
ordinary/upgraded Z-Saber melee/wave and airborne continuation, without late
sound/sprite assets or a runtime ROM. The Sandbox and smoke builds have no
warnings/errors; the Sandbox engine binary matches the tested core build.
`hadouken-recovery-host.json` records the bounded results and capture hashes.
The two PNGs in `secret-techniques/x1-hadouken-*-xsharp.png` retain actual render
targets captured before presentation. No new original-game movie parity is claimed.
