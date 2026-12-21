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

With VSync off, a single rational deadline clock paces the host at 60 Hz.
Each presentation attempts one simulation tick at normal speed. Reapplying
a second elapsed-time gate after a late wakeup could repeat the next frame
even when the host was already presenting exactly 60 frames per second.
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

## Sandbox frame cost and software pacing

The X3 Hornet launch profile exercises the full sandbox content set. From the
repository root, build Debug for the sandbox and LevelSmoke and run this in a
fresh PowerShell process. The test creates a hidden window and muted channels.
It ignores the saved console configuration. The graphics adapter is selected
automatically for the requested driver.

```powershell
$profileData = (Get-Content -Raw XSharp.LevelSandbox/Properties/launchSettings.json | ConvertFrom-Json).profiles.'X3 Hornet'
foreach ($setting in $profileData.environmentVariables.PSObject.Properties) {
    Set-Item -Path "Env:$($setting.Name)" -Value $setting.Value
}
$env:XSHARP_MUTE_AUDIO = '1'
dotnet tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.dll `
    --video-timing=direct3d11 --graphics-device=auto --timing-frames=240 `
    "--content-root=$PWD/XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0" `
    "--timing-level=$PWD/XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel" `
    --timing-traverse
```

Omit `--timing-traverse` for stationary measurements. The input sequence holds
Right and periodically adds dash, jump and fire after warmup. It runs continuously
across the three VSync samples, so they cover different sections of the stage.
The probe checks the number of completed updates during software pacing at
normal timescale. The synthetic display checks inject timestamps into the
device-paced path. `renderMs` includes OnFrame, PostThink and presentation,
and excludes the software wait. Do not add `logicalMs` or `presentMs` to it.

A sampled Debug trace on the initial screen identified repeated collider setup
and Source I/O binding as major CPU costs. The engine now queries the sides,
ceiling and interior on demand and shares exact-name source resolution within
one binding pass. A new pass sees renamed or removed entities. The SDL texture
cache ignores the target color of a zero-intensity fade. Palette expansion
reads the pixel buffer and pitch once per conversion.

On an i7-3820QM and GTX 770M with DX11, the two stationary VSync-off samples
averaged 11.17 and 14.76 ms in Debug before the CPU and pacing changes
(120 frames per sample), then 6.43 and 7.91 ms (240 frames per sample).
The first baseline sample presented 59.98 FPS with only 51.06 logical updates/s.
Both patched software-paced samples completed 240 updates in 240 presentations.
These local measurements have no attached Visual Studio debugger. They are
diagnostic observations, not acceptance thresholds or a reproduction of
sustained sub-30 FPS.

A muted Debug run with movement, the saved host window settings and 240
presentations per segment gave 59.36 / 59.33 / 58.54 FPS (off/on/off).
Both off segments advanced 240 times. Three frames exceeded 40 ms.
The slowest took 65.05 ms, with 52.28 ms inside the audio channel's
`StopPlayer` and `Play` calls and 0.82 ms in Present. This frame neither
converted texture pixels nor recorded a GC pause. Another run of the same
input pattern fell to 55.92 FPS in the last segment. Each segment covers
only part of the stage and its start state can depend on the VSync sample.

`audioMs` measures synchronous stop and playback calls including device
reinitialization from Play. Muting preserves this work. The worker join
protects the old stream against reuse during playback replacement
(`OutputRestartTests`). A remaining performance task is to isolate device
turnaround from the game thread while keeping worker ownership, playback
completion, format changes and pause/restore semantics intact.

### Deferred floor contact and cell lookup

A second X3 Hornet moving trace still sampled the two foot probes under
`SpriteCollider.Box` when only testing a wall, ceiling or water. Assigning
the box now invalidates all five masks. The first floor or slope query
computes both the flags and their slope geometry together. This is scoped
to that collider setup. Reassigning even an identical box must invalidate
contact because a moving platform or map replacement can change the result.
An unsuccessful sweep can also leave an ignore mask or placements behind,
so a fresh floor query starts from DownCollider with no ignored flags.

The pixel checker only computes map bounds for world collisions. A cell
already has row and column indices. Reading the corresponding scene, block
and map directly avoids converting it back into a world position and
decomposing that position again. No map reference survives the lookup.
`FrameWorkTests` covers the placement count, floor invalidation, cell
boundaries and replacement of a placed map.

A local Debug microbenchmark compared c6770ef3 with this change using the
same test fixture and disabled JIT optimization in each engine. The fixture
was `LadderGapPhysicsTests.StandingPlayer(MegaManXStrict)`. Each iteration
assigned a 16 x 16 world collider at (64, 320 + WORLD_OFFSET.Y - 16) before
each of three reads (Landed, BlockedLeft, Underwater). Four processes ran in
A/B/B/A order, each with one warmup and five measured batches of 20,000
iterations. Median process CPU time per batch went from 953 to 336 ms.
Both versions returned 20,000 positive results per batch and allocated zero
bytes on the measuring thread inside the loop. This measures the query
cost in isolation. The Visual Studio debugger was detached.

The hidden, muted DX11 Hornet probe ran twice per build in A/B/B/A
order with the saved host window settings, synthetic tests disabled and
240 presentations per segment. Each line lists VSync off, on and off.
The first segment had the same start and end X in the first A/B pair.
Later segments depend on progress during VSync.

| Debug build | FPS | Worst frame (ms) | Bytes per frame |
| --- | --- | --- | --- |
| A (c6770ef3) | 59.74 / 58.13 / 59.27 | 34 / 50 / 65 | 72212 / 76237 / 75793 |
| B (deferred floor) | 57.60 / 55.65 / 59.07 | 54 / 183 / 56 | 68960 / 71183 / 70474 |
| B (deferred floor) | 56.90 / 54.39 / 59.09 | 78 / 79 / 79 | 68903 / 70597 / 70505 |
| A (c6770ef3) | 48.35 / 55.01 / 58.49 | 132 / 73 / 80 | 72251 / 75516 / 75855 |

Each software-paced segment completed 240 logical updates. Frame 710 of
the first B run took 183.47 ms including 111.03 ms in synchronous audio
calls, 0.81 ms in Present and no reported GC pause. Allocation fell in
each segment. FPS varied across runs. A separate A run overlapped a test
build and averaged 27.60 FPS in its first segment. These measurements
do not isolate the cause of sustained slowdowns under F5.

### Audio device transitions in the Hornet probe

The default NAudio output serializes physical device operations in the
background. The game still updates the source, playback guard, mix,
revision and save cursor synchronously. See the
[audio lifecycle tests](../audio-restart-regression.md) for the distinction
between detaching a reader and releasing the device.

The timed channel includes calls to StopPlayer, Init and Play. Play also
covers a rate or format change on the original synchronous path. Each
segment reports playCalls and the maximum per-frame cost of each operation.
maxAudioMs is the maximum of the combined cost in any one frame. Independent
maxima can occur in different frames. These timers measure time spent by
the game thread. They do not measure how long the speaker takes to emit
the first sample. The probe checks for reported output errors after each
segment.

Local Debug comparison against 530c36b4 on the same hidden, muted DX11
Hornet traversal with automatic adapter selection, saved window settings,
240 presentations per segment and no attached debugger.

| VSync | Synchronous peak audio (ms) | Queued peak audio (ms) | Synchronous FPS | Queued FPS |
| --- | ---: | ---: | ---: | ---: |
| Off | 23.84 | 0.06 | 59.95 | 59.71 |
| On | 40.33 | 0.04 | 58.34 | 59.07 |
| Off | 85.32 | 0.04 | 58.62 | 58.92 |

The largest stop cost in the synchronous run was 85.30 ms. Init and Play
also reached 13.75 and 26.52 ms respectively. The worst queued frame took
43.51 ms with 33.75 ms in Present and no recorded audio time. The experiment
isolates a source of intermittent stalls. It does not establish sustained
60 FPS under Visual Studio or across the entire map.

A repeat with the play counter and error check enabled recorded 22, 32
and 31 calls to Play, with a peak of 0.04 ms across the three segments.
All segments completed 240 updates. Average FPS was 53.56, 59.82 and 60.00.
Frame 504 took 96.33 ms including 3.64 ms of logic, 1.33 ms in Present,
no measured device calls and no recorded GC pause. The remaining time
inside Render needs further profiling. A lower peak for audio calls
does not imply that all frame stalls are fixed.

### SDL scene submission in Debug

The grid visits extra scene cells around the camera for scrolling. SDL
previously transformed and submitted both layers of each visited scene in
full. A scene contains 8 by 8 blocks with 96 vertices per block. The SDL
renderer now tests the final edges of each block against the stage after
camera translation and scaling. It keeps partly visible blocks, including
subpixel edges. It preserves the order produced by scene tessellation and
submits only the populated prefix of the reusable buffer, including during
color lookup passes. The simulation, grid traversal and DX9 buffers are
unchanged.

The timing probe reports per-presentation averages in `costs.scenes` and
individual measurements in `latency.slowFrames[].scenes`. For SDL drivers,
`sceneVertices` is the submitted vertex count, `meshMs` includes locating
and transforming blocks and `sceneDrawMs` includes texture preparation
and submission. These three counters are unavailable on DX9 and read zero.
`targetMs` measures render target changes across all three drivers. The
timings are elapsed time on the calling thread, including any driver waits.

Local comparison with the muted Hornet traversal above, automatic adapter,
saved host window settings, 240 presentations per segment, Debug with no
debugger attached. Both runs used the new counters. Times are in ms per
presentation. VSync off, on and off are consecutive samples.

| DX11 sample | Vertices before / after | Mesh before / after | Scene draw before / after | Render before / after |
| --- | ---: | ---: | ---: | ---: |
| Off | 122880 / 13772 | 0.82 / 0.28 | 1.37 / 0.39 | 8.30 / 6.54 |
| On | 122880 / 17817 | 0.52 / 0.22 | 1.40 / 0.62 | 16.67 / 16.68 |
| Off | 122880 / 18432 | 0.07 / 0.06 | 1.67 / 0.58 | 8.44 / 6.67 |

With clipping, the three DX11 samples averaged 59.70 / 59.82 / 60.00 FPS.
OpenGL averaged 58.78 / 59.27 / 59.44 FPS and DX9 60.00 / 59.84 / 60.01.
Each software-paced segment advanced all 240 updates. OpenGL still saw
two frames over 40 ms. These samples cover a short traversal and cannot
establish a sustained rate across a whole stage under F5.

`SceneMeshTests` compares a synthetic full grid to its compacted geometry
pixel by pixel on DX11 and OpenGL, including fractional scales, movement
across blocks and an active fade.
