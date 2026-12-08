# Snowball: reviewed X1 controller and native assets

Enemy54 enters at87:E037 in the supported USA revision
(SHA1 `449A00631208FBCC8D58209E66D0D488674B7FB1`). The existing Core actor now
adapts a shared controller rather than applying generic Sprite physics a second
time. The controller and the existing X1 enemy terrain service live in
XSharpShared, independent of rendering, audio and optional content assemblies.
This boundary is reusable by future tooling; HunterBaseStudio integration is not
implemented by this change. The legacy Core actor/art have not been moved into
the optional X1 content assembly.

## Reviewed behavior

- Initialization is allowed when the placement integer X is at or right of X.
  It sets HP4, contact1 and VX=-0.5, without moving, advancing animation or drawing.
- The grounded counter reaches28 before resizing. Each resize shifts integer Y
  upward by4/8 (REP21 clears carry before SBC03/07), changes contact to2/3 and
  initializes its next animation without an extra movement/animation step.
- Falling subtracts native gravity40, then moves. Landing reads the previous
  terrain result before stopping or half-bouncing. Impact57 requires strictly
  more than3 downward pixels/update. Native clamp quirks are retained.
- Rolling accelerates by0C and uses the three original animation programs.
  The shared collision service resolves native terrain probes after movement.
- Left-wall contact changes the primary phase to4 and skips drawing; breakup
  occurs on the following admitted update. Body retirement and draw bounds are
  separate. Respawn uses the existing proximity/direction properties.
- Breakup reserves a small-effect slot before each of three RNG calls. It stops
  at the first allocation failure. The attempted count is6+2*(growthCounter&3),
  rather than an unconditional ten fragments. Impact/breakup request57 once.
- RNG.NextAccumulatorValue preserves the helper's B byte left by XBA, distinct
  from the stored seed high byte, while committing the same seed recurrence and
  notifying one generator advance. Existing NextValue semantics are unchanged.
- Four original debris frames use actor2B's motion, caller gravity40, pre-move
  retirement and slot-parity flicker. The dust is **small-pool10/program27**, via
 80:F4A7 ->82:ED9E. Its parameters are at **86:DDBD**, not bank82: graphics85,
  sheet8B, selector7, layer0. It initializes without drawing, draws eight admitted
  updates and removes on the ninth, consuming no RNG.

The reviewed small-effect users share first-free slot ordering. Optional
UseOriginalObjectSlots caps these Snowball effects at31; the general mode uses
engine capacity. This is not a complete reproduction of every native pool
occupant or the original game's scheduling/lag.

## Regeneration

From the repository root, with the supported local ROM:

```powershell
python tools/parity/extract_x1_snowball_controller.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
python tools/parity/extract_x1_snowball_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
python tools/parity/extract_x1_terrain.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check

dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx `
    --x1-snowball-art --output "$env:TEMP\x1-snowball-art"
```

Omit --check to regenerate the source receipts/generated terrain data. The
art export goes to a dedicated directory. Its PNG maps to
XSharp/Assets/Sprites/Enemies/X1/Snowball.png; its generated C# maps to
XSharpShared/Engine/Enemies/X1/X1SnowballArtData.g.cs; Snowball.art.json maps to
this directory's snowball-art.json. The extractor tests compare a fresh export
with all three runtime/provenance files, including every crop and origin.
Historical sound/combat receipts retain their original narrower validation
scope; snowball-controller-source.json describes the current controller.

## Repeatable validation and remaining scope

The central `tools/Test-Regressions.ps1` runs the source regeneration tests,
controller/adapter tests, retained native-terrain/debris capture fixtures,
extractor checks and a complete muted host test when its external assets are
available. The latter grows the actor on immutable fixture terrain, observes
dust, verifies native crops and prepared audio, compares30 resumed updates of
body/helpers/RNG, and checks breakup allocation and random draws.

The complete-host case can also be run after building tests/XSharp.LevelSmoke:

```powershell
$contentRoot = (Resolve-Path XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0).Path
dotnet tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.dll `
    --penguin 0 --snowball "--content-root=$contentRoot" `
    "--asset-package=$contentRoot/XSharp.Assets.X1.dll"
```

These are a static source port and functional integration checks, not a new
frame-by-frame original Snowball movie/pixel/acoustic comparison. Native terrain
capture assertions remain valid but do not turn the body fixture into an original
replay. Native combat admission, complete slot scheduling/lag and recycled-slot
position fractions remain future precision work. See
[snowball-controller-validation.json](snowball-controller-validation.json) for
actual results and the failing-before visibility regression.

## Spawn lifecycle follow-up

The Snow Shooter port exposed two integration gaps in the earlier Snowball
milestone: Sprite.OnSpawn cleared emitted debris velocity before controller
initialization, and body initialization preceded restoration of respawn placement.
Native body/debris initialization now follows base.OnPostSpawn. New failing-before
regressions protect both cases, and the complete-host breakup test now checks
that each initialized fragment retains its emitted velocity. The earlier green
receipt did not cover these gaps; see snow-shooter-validation.json for this
follow-up's evidence. No prior original-game parity claim is expanded.
