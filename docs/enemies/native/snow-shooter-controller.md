# Snow Shooter: reviewed X1 body, projectile and resources

Enemy53 enters at87:DE93 in X1 USA, SHA1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. Its body/helper span ends at87:E037.
Enemy-projectile23 dispatches through80:F8A3 to87:8968. The revision-pinned
[source receipt](snow-shooter-source.json) includes both routines, shared helpers,
descriptors, tables and animation programs with their original bytes/hashes.
This is a reviewed C# adaptation, not automatic assembly-to-C# transpilation.

## Body and projectile behavior

- Initialize with HP8, contact3, resistance row1, counter20 and idle selector1.
  Integer unsigned X comparison controls facing; equal X faces right.
- Sample the integer32-direction helper when counter20 is processed. Accept
  right angles[4,12) or left[20,28), then retain doubled native8.8 velocity pairs.
  This replaces the legacy150-pixel sensor and release-time target normalization.
- Idle reaches zero after20 updates, starts a48-update windup and returns without
  an extra animation advance. The first shot is update68; retries use90+48=138.
  Facing tracks X only above20 and remains fixed during the shot preparation.
- A successful allocation creates a separate projectile, not another body. Its
  stored origin is integer body+(0,16); its combat box center is(0,-16) relative
  to that stored origin, half-size5x5. The combined world center is bodyY.
- Projectile23 initializes HP2/contact2, selector2 and lifetime64. Cue34 belongs
  to this initialization at87:899D. Later updates decrement before movement;
  reaching zero retires without moving, allowing63 movement updates.
- The body returns to idle/retry90 even if allocation fails. Failure emits no
  launch cue or RNG. Optional original slots share the first-free eight64-byte
  projectile records1428..1628 and retain recycled coordinate fractions.
- Body retirement uses the stored origin and64-pixel bounds. Its temporaryY+32
  is used only for draw visibility; it is not an extra artwork translation.
  Death centers the common explosion/drop atY+32. Projectile removal uses the
  original32-horizontal/16-vertical display bounds and does not resolve terrain.

## Resources and architecture

The regenerated304x108 atlas contains eleven native OAM frames: body0..9 and
projectile10. Original origins/crops, palette16C, graphics81, assembly88 and all
three scripts are retained in [the art receipt](snow-shooter-art.json).
Native integer aim and animation helpers now live in XSharpShared. Their public
Common namespace remains unchanged, with type forwarding from the former
assembly. Controllers require no runtime ROM, graphics device or audio host.
The existing Core actor/art remain in Core; this change does not move all legacy
X1 content into an optional assembly or implement HunterBaseStudio integration.

The adapters initialize after base.OnPostSpawn: Sprite.OnSpawn clears velocity,
then Entity.OnPostSpawn restores authored init parameters. Initializing earlier
lost fragment velocity and used the old body position during respawn. Targeted
regressions cover these lifecycle errors for Snow Shooter and Snowball.

## Regeneration and validation

```powershell
python tools/parity/extract_x1_snow_shooter_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-snow-shooter-art --output "$env:TEMP/x1-snow-shooter-art"
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

The art exporter validates the revision and all source tiles before writing.
Its tests compare fresh exports to the actual atlas, generated frame geometry
and metadata. The Python source receipt and controller tables regenerate exactly.
Pure controller and engine adapter tests cover timing, aim, animation, culling,
projectile lifetime, cue ownership, capacity, fractions and respawn placement.
A muted complete-host test runs in normal mode and optional native-slot mode;
it checks first shot68, an8x8 projectile frame, prepared sounds and40 resumed
updates of controller, projectile, slot and RNG state after a save state.

See [the validation receipt](snow-shooter-validation.json) for actual gate results.
These checks do not establish complete original-movie, pixel or acoustic parity.
Generic combat/drop admission, every native pool occupant, task scheduling and
console lag remain separate precision work. No live BizHawk analysis was needed
for this port; the pinned ROM routines/tables provided the implementation basis.
