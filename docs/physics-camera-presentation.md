# Strict-profile camera/player presentation coherence

The Penguin report reproduced in the actual D3D11 and OpenGL hosts. With the
strict X1 profile, the player had already completed physics when world drawing
started, but the camera completed PostThink after drawing. Walking presented
player X129 against camera X0, then committed camera X1 in that same update.
Dash presented player X131.45703125 against camera X0 before committing camera X3.
Alternating integer movement increments therefore produced visible anchor jitter.

`BaseEngine.Render` now completes the established logical update before drawing
for profiles using `CompletePlayerPhysicsBeforeActors`. Think, PostThink, camera,
late observers, HUD updates and I/O keep their existing order and execute once.
The general legacy ordering remains available for profiles without early player
physics. No movement speed, acceleration, collision rule or camera-follow
constant was changed by this repair.

The production regression loads the actual Penguin package with X1 content,
strict physics and X1 boots. It observes the player and camera at PrepareRender
and verifies that drawing uses their completed update for walking, dash and
jumping in both SDL backends. An unconstrained tracking camera also keeps the
horizontal player anchor at128. Separate movie regressions must still verify
the already established input/state/position/velocity/RNG contracts.

The native reference used Snes9x in a private muted BizHawk desktop, entered
Penguin through the original Stage Select, then used only normal movement
inputs. Armor inventory was initialized before stage resources. The probe
requests player safety through C13 and retains any actual collision/recoil in
the trace. No player/camera/palette/scene position was forced. The measured
steps40..68 keep `floor(playerX)-cameraX ==128` in all three motion cases.
Preparation states, core/config/ROM/state provenance and screenshots are preserved;
the reduced source lives in `docs/parity/x1-camera-presentation`.

The [validation receipt](parity/x1-camera-presentation/validation.json) records
the six failing-before/passing-after production cases and the complete shared
gate:8,002 managed tests and232 Python tests, with no failures or skips.

Snes9x exposes WRAM and VRAM in this capture, but no OAM/CGRAM domains. The tool
therefore retains real framebuffer screenshots rather than labeling WRAM as OAM.
CPU-state rows and PPU images have distinct timing; this is not a certification
of every original camera boundary, native sprite pose or pixel in every frame.
The initial draft's camera-field instrumentation was corrected to X1's reviewed
`1E4D/1E50` before retaining this fixture; the corrected run reused the same
prepared Snes9x state.

```powershell
python tools/parity/capture_x1_camera_presentation.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --bizhawk "C:/Program Files/BizHawk/EmuHawk.exe" --output "$env:TEMP/new-x1-camera-reference" --x1-stage 8 --x1-stage-armor 15 --wait-frames 0 --settle-frames 0
```
