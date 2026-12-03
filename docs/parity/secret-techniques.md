# Secret techniques

The three techniques are being ported independently. This document separates
retained original code, implemented attacks, acquisition scenes and runtime
comparisons. Extracted source alone is not evidence of a working ability.

| Technique | Current delivery |
| --- | --- |
| X1 Hadouken | Native command parser, cast, projectile, damage identity, source art/audio, ownership and optional save-state continuation are connected to Player. Special capsule acquisition remains pending. |
| X2 Shoryuken | Native command parser, body motion, ascent hitbox, flame/trail art, ownership and save continuation are connected. Special capsule acquisition remains pending. |
| X3 Z-Saber | Charge/admission/player-pose source receipts retained. Attack and acquisition are pending. |

## Reproduction and extraction

```powershell
python tools/parity/extract_secret_techniques.py --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --hadouken-art --output XSharp.Assets.X1/Techniques
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --shoryuken-art --output XSharp.Assets.X2/Techniques
python tools/parity/verify_hadouken_reference.py
```

ROM SHA-1s, byte ranges and hashes are in `secret-techniques-source.json`.
The extractor rejects other revisions. Prepared Hadouken resources live in the
optional data-only X1 assembly; gameplay does not read a ROM. All art/audio and
the projectile entity are declared during Player's level precache.

## Hadouken testing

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
The next fresh Shot consumesB7 before selecting ground5C/air5E or a wall
request. The saber uses alternate X sprite sheets33/34 and arms35. It must be
integrated with the stored buster controller rather than registered as a generic
selectable weapon that bypasses those gates.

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
