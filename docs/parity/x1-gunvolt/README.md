# X1 upgraded buster against Gun Volt

ROM: X1 USA SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
Five experiments used native Stage Select, Mandrill initialization with arms
equipped, ordinary movement/charging/firing, and prepared charged states. Only
player invulnerability (`$0C13`) was held. No target, shot, collision, coordinate,
camera, palette or RNG state was forced. Subsequent ordinary shots were tapped
at updates8/20/32/60/90/120/150 after releasing the upgraded shot.

These captures predate the user's Snes9x-only X1 policy and used BSNESv115+.
Their core is recorded in `manifest.json`. Keep them as offline evidence; new
live X1 experiments must use Snes9x and compatible states. ROMs, savestates and
raw PPU buffers remain private and are not committed.

## Damage and close-range contact

Gun Volt initializes with16 HP and resistance selector3. Damage dispatch
`$84:9E10..9EA4` reads the selector's row through `$86:EF37`; selector3's row is
`$86:EFD7`. Each upgraded wave (projectile02) deals4; ordinary shots deal1.
Multiplying all wave damage would not reproduce the close-range case.

The missing actor is weapon1D, independently allocated by `$81:9D3D..9D58`
after projectile02. Wrapper `$80:F772` invokes `$83:A59B..A604`. The flash copies
integer Player XY, captures facing only on initialization, resets its hit flag
each update and selects a hitbox at `$86:C04E + (flags &7F)`. The damage handler
exempts1D from the normal nonlethal hit-flag increment, permitting repeated hits.

| Case | Observed upgraded-shot contacts |
| --- | --- |
| Far | Three4-damage waves at21/24/27; ordinary shots deal1 |
| Near | Three4-damage waves at10/13/16; ordinary shots deal1 |
| Point blank | Six1-damage flash contacts at0..5, then waves at6/7/8 kill Gun Volt |
| Low airborne | Three wave contacts at9/12/15 |
| High airborne | Two wave contacts at14/15; later ordinary shots deal1 |

`gunvolt-frames.csv` holds905 post-update Player/Gun Volt observations.
`gunvolt-weapons.csv` includes55 weapon1D observations. `gunvolt-hits.csv`
records PC hooks: `$84:9E75` occurs **before** the HP store, so use post-update
frame HP to measure damage. These contact times describe these approaches,
not every possible distance or trajectory.

## Animation, art and gun origins

Sprite54 animation0 points through `$AF:C93F` to `$AF:C941`. Entries are
`(1,00,0),(1,04,1),(2,08,2),(3,0C,3),(3,10,4),(1,14,5),(1,18,6),(1,98,6)`.
Initialization advances to flag04; terminal98 retires before collision/render.
Six visible images match native OAM and captured CGRAM; the receipt is
`../armor-poses/x1-arm-muzzle.json`.

Shoot helpers `$81:93A8..94A5` choose a gun-pair index from the animation base
and low flag nibble. Standing pair00 is `(16,-3)`; airborne observations use
`(25,-6)` and `(25,-8)`. The adapter selects pairs from common semantic poses
while retaining their clocks. This is not complete native X1 Player pose-clock
parity. Native recycled slot fractions are a separate optional pool policy.

## Implementation and validation

`X1ArmMuzzleControl` has no renderer/audio/host dependency. `X1ArmMuzzleWeapon`
adapts it to repeated contact and native weapon index29. Flash allocation failure
leaves the wave root intact. The common asset assembly holds the six-frame sheet,
precached through `X1ArmBusterWeapon`.

Focused tests compare all55 updates (position, flags, image, duration, collider),
six original point-blank contacts, snapshot continuation, both facings through
the actual Gun Volt damage handler, evidence hashes and five initial gun origins.
They do **not** establish full world-physics/contact-clock equivalence for all
five approaches. Real D3D9 tests compare every RGBA pixel in all six images.

The integrated muted `--x1-arm-muzzle` check loads the imported Penguin level
without a runtime ROM. It checks root/flash allocation, integer following,
retirement, full-engine save-state continuation, airborne gun origin, and no
late sound/sprite precache. This caught a host-order issue: the generic host
finishes Player physics after late spawning. The root's initial gun origin now
uses that completed motion without resetting its animation/history. Weapon1D's
first contact likewise waits for resolved motion, executes on its allocation
update, and cannot execute twice in the same update. Subsequent updates retain
the regular contact pass. Source X1 jump code calls the shoot helper at
`$81:84B9` before vertical integration at `$81:8508`; the later weapon dispatcher
initializes the root from the completed Player position (`$83:89CC..89DC`).

Validation for this milestone:595 armor/buster/command-dash tests passed (one
existing skip);31 D3D9 image tests passed, including the948 common armor crops
and all six muzzle images. The muted integrated check passed all assertions.
Both metadata and image regeneration checks passed against the existing capture.

```text
python tools/parity/extract_x1_arm_buster.py --rom <X1-USA-ROM> --check
python tools/parity/extract_x1_arm_muzzle_sprites.py --rom <X1-USA-ROM> --capture <existing-labelled-PPU-capture> --check
dotnet test XSharp.Tests/XSharp.Tests.csproj --filter "FullyQualifiedName~X1Arm|FullyQualifiedName~Muzzle"
dotnet test XSharp.Render.Tests/XSharp.Render.Tests.csproj --filter FullyQualifiedName~Dx9SpriteImageTests
dotnet run --project tests/XSharp.LevelSmoke -- --penguin 0 --content-root=XSharp --x1-arm-muzzle
```
