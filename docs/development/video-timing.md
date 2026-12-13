# Presentation and the simulation clock

The default is **VSync off**. The archived console variable `r_vsync` selects
presentation synchronization (`0` off, `1` on); the Graphics settings page exposes
the same setting. `XSHARP_CVAR_R_VSYNC=0` or `1` overrides it for the current launch
without replacing an existing saved preference. Existing configuration files can
still explicitly select VSync on.

The realtime host now schedules fixed 60 Hz logical attempts independently of
presentation. This retains each profile's existing per-tick physics, input,
animation, demo and RNG behavior. A presentation-only refresh does not call
`OnFrame`, poll gameplay input, consume a movie row or advance entities. Every admitted Think/PostThink update is drawn and presented. A slow display
or expensive frame slows gameplay; the scheduler never runs hidden catch-up
updates to discard their images. This policy supersedes the earlier catch-up
policy recorded in video-timing-validation.json. Logical attempts still honor pause, host timescale,
frame advance and intentional original-game update admission. They do not imply
that gameplay advances while paused.

With VSync off, a separate rational deadline clock limits presentation to 60 Hz.
Windows uses a high-resolution waitable timer when available, with a short final
monotonic-clock wait and a fallback for unsupported hosts. With VSync on, the
graphics device paces presentation, with a maximum of one logical update per presentation and 60 updates per second.
Noninteger ratios such as 75/60 or 144/60 require repeated display images;
a 30 Hz presentation stream advances gameplay at 30 updates per second.
Pixel-art frames are repeated without interpolation.

Manual `RunSingleFrame` remains one deterministic attempt without a realtime
wait. Host loading, device resets and clock discontinuities are not gameplay
time. A delay greater than 250 ms rebases the realtime accumulator instead of
replaying a long backlog after a breakpoint. This policy is separate from the
optional original-console lag/entity-admission model.

Changing VSync is applied before input and AI, so the DX9 device recreation does
not discard the physics half of a started update. SDL's D3D11/OpenGL backends
change the swap setting without recreating the renderer or its textures. The
setting does not restart music. The FPS in the window title counts successful
presentations. Repeated high-refresh images do not consume simulation updates.
An unavailable render target does not start input/AI or consume a movie row.
Explicit host_timescale fast-forward presents every requested update as well.

## Snes9x reference

Reviewed upstream revision `7b9f6dfff2b0cd0581878821feb17030b90b10a0`:

- [Windows `WinThrottleFramerate`](https://github.com/snes9xgit/snes9x/blob/7b9f6dfff2b0cd0581878821feb17030b90b10a0/win32/win32_display.cpp#L763-L806)
  uses a performance counter, accumulated deadlines, a waitable timer and a late
  frame rebase.
- [Windows `S9xSyncSpeed`](https://github.com/snes9xgit/snes9x/blob/7b9f6dfff2b0cd0581878821feb17030b90b10a0/win32/win32.cpp#L300-L443)
  selects which emulated frames are rendered.
- [GTK `S9xSyncSpeed`](https://github.com/snes9xgit/snes9x/blob/7b9f6dfff2b0cd0581878821feb17030b90b10a0/gtk/src/gtk_s9x.cpp#L472-L572)
  uses monotonic time and distinguishes rendering from advancing emulation.

These are design references, not copied implementation. Snes9x also defines
different actual NTSC/PAL frame rates; this change deliberately retains XSharp's
existing 60 Hz simulation contract and calibrated fixtures.

## Repeatable checks and limitations

`VideoTimingTests.cs` checks fractional deadlines, sleep overshoot, host stalls,
startup/archive policy and fixed-rate scheduling at 30, 50, 59.94, 60, 75, 90,
120, 144, 165 and 240 Hz. Native rendering tests toggle VSync on both SDL drivers
and require the renderer handle to remain unchanged.

From the repository root, after building `tests/XSharp.LevelSmoke`:

```powershell
dotnet tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.dll --video-timing=direct3d9 --content-root=XSharpDemo/bin/Debug/net9.0-windows7.0
```

Repeat with `direct3d11` and `opengl`. Tests are muted and use a hidden window;
off/on/off measurements report **both** presentation FPS and logical updates/s.
Synthetic refresh checks go through the real engine scheduler and require all
entity PostThink updates to complete. Hidden-window rates are not a guarantee
of visible-window throughput or of every physical monitor/driver combination.
GPU load and backend rendering cost can still reduce presentation FPS and
therefore slow gameplay below 60 logical updates per second.

`--timing-movie=<bk2>` compares manual movie stepping with the production
scheduler at 30, 50, 75, 144 and 165 Hz. It compares per-input frame/RNG, entity
origins, velocities, controller states and animation frames. This is scheduler
equivalence inside XSharp, not original-game or pixel/acoustic equivalence.
Snapshots normally require the same build. Diagnostic cross-build experiments
must preserve the original movie and explicitly document any snapshot migration;
they never relax the engine's production build-identity guard.

## Regression fixes on 2026-12-07

Fading short text previously converted the whole prepared 4096x128 texture on
every fade step. The cache now clears, copies, converts and uploads only the
active text rectangle plus its transparent sampling border, retaining prepared
storage. Pixel tests compare the faded result against the full-canvas reference
after wide/narrow cache evictions. A conversion-work counter protects the bound.

The muted Sponge fixture supports --timing-level, --timing-checkpoint,
--timing-position, --timing-host-config and --timing-notification to reproduce
the level, debug overlays and sustained notification fade. Timing diagnostics
separate logic, presentation, texture conversion and GC pauses.

See [the regression receipt](frame-presentation-validation.json) for measured
rates, observed outliers and limits. A clean hidden-window benchmark does not
establish the user's exact Visual Studio F5 scenario or every VSync/display mode.

## Debug collision allocations (2026-12-13)

Use the existing video timing probe with the Debug x64 demo assemblies and
`--video-timing=direct3d11 --graphics-device=auto --timing-demo-size --timing-position=1911,1423 --timing-fades --timing-frames=120 --timing-skip-synthetic`.
The size switch uses the application default client area (1024 x 896).
The position is a diagnostic teleport after warmup, not a replay.

EventPipe allocation samples in the cave were dominated by boxed BoxSide
values in Box.IsOverlaping. At the smaller 768 x 672 probe size without
forced fades, the first VSync-off sample fell from about 578 KB/frame
to 62 KB/frame after replacing boxed flag checks. CollisionAllocationTests
guards the allocation count independently of hardware. At demo size with
forced fades the patched hidden, muted DX11 probe on the GTX 770M reported
60.01 / 59.82 / 60.00 FPS (off/on/off), 401 GPU lookup draws and zero scene
readbacks. No Visual Studio debugger was attached. The sub-30 FPS report
was not reproduced and these rates are not a before/after speedup estimate.
