# X1 gameplay movie diagnostics

Runs the production XSharp DX9 engine, X1 content modules and an imported `.xlevel`
with the exact inputs from an original BizHawk movie. No ROM is opened by this
host. Its reference is the consecutive read-only X1 capture produced by
`tools/parity/capture_x1_ride_armor_movie.py`; despite that historical name, the
capture also records the ordinary player, camera, RNG and full low WRAM.

```powershell
dotnet build tools/XSharp.X1MovieParity
tools/XSharp.X1MovieParity/bin/Debug/net9.0-windows7.0/XSharp.X1MovieParity.exe "C:\Program Files\BizHawk\Movies\Iceless.bk2" C:\Temp\iceless-native XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel C:\Temp\iceless-xsharp
python tools/parity/audit_movie_motion.py --capture C:\Temp\iceless-native --comparison C:\Temp\iceless-xsharp --output C:\Temp\iceless-audit.json
```

Use an empty output directory. Automated launches should hide the host window;
the game audio is muted by this host. The reference capture uses the existing
private-desktop BizHawk launcher and preserves the movie/configuration. A movie
that starts from a BSNES save state must retain that core; a Snes9x state cannot
be substituted. New independent X1 live investigations still prefer Snes9x.

The supported initial states are idle and paused on a ladder. Initialization is
explicit: X1 strict physics/buster, native X1 boots when present, initial player
state/position/velocity/health, camera and RNG. Native coordinates/velocities use
8.8 units; the CSV normalizes VY positive upward. Equality also checks XSharp's
additional fractional byte. The aligned frame zero is verified and excluded
from percentages. Nothing is corrected from the reference after initialization.

This does **not** translate a complete SNES state: actor pools, pending events,
native animation clocks and every controller's saved locals are not imported.
The level has normal checkpoint warmup history. Reports therefore keep
`automaticWholeSceneParity=false`; the counts measure conditional player motion,
not proof that all entities/graphics match. `--native-cadence` optionally holds
updates from the source gameplay counter and is always reported as assistance.
The Iceless recording needs no such assistance: it has no lagged/held updates.

The host verifies source movie/trace/WRAM hashes, frame continuity, supported
revision/state, imported game/stage and initial motion/camera alignment. It
records core/tool assembly hashes, level source revision and package hash, every
input result and periodic actual render-target captures. Independent Python
auditing rejects changed reference data, missing frames, false deltas, low-byte
differences hidden by rounding and inconsistent percentages/reports.

The report's `configuration` object records the effective X1 player/physics/
buster profiles, original slot policy and native ladder/walk/wall/landing timing
flags. `X1Strict` enforces available X1 preset and upgrade/buster rules; it is
not proof that every X1 controller has been calibrated or that a complete native
camera/animation/state importer exists. X2-only content controllers are not
substituted to label an X1 run as fully faithful.

New X1 walking calibration is isolated in `x1-strict`, implemented by
`StrictMegaManXPhysicsProfile` derived from the general X1 preset. The effective
physics name now identifies strict mode explicitly. General `x1` and the X2/X3
presets retain their existing defaults. See the [cross-game review requirement](../../docs/physics-cross-game-calibration.md)
before promoting newly observed timing to shared engine behavior.
