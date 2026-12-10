# Desktop driver and device preferences

The desktop hosts resolve graphics preferences **before engine initialization**.
With `auto`, discovery prefers compatible hardware in the operating system's
high-performance order, then the implemented API priority (D3D11, D3D9, OpenGL).
An explicit saved driver or device constrains that selection. This is capability
and OS preference selection, not a claim that every backend has identical
throughput. Software DirectX is retained as a fallback on machines without a
compatible hardware route; it never outranks available compatible hardware.

Settings belong to the user's existing `config.cfg`/`autoexec.cfg`. The resolver
parses relevant preferences (both `r_driver dx11` and `set r_driver dx11`) without executing the files. Startup precedence is:

1. `--renderer=auto|dx9|dx11|gl` and `--graphics-device=auto|<id>`.
2. `XSHARP_RENDERER` / `XSHARP_GRAPHICS_DEVICE`.
3. `XSHARP_CVAR_R_DRIVER` / `XSHARP_CVAR_R_DEVICE`.
4. Saved `r_driver` / `r_device`, defaulting to `auto`.

The old `opengl` spelling remains an alias for `gl`. Temporary startup overrides
retain the saved preference for configuration export; an explicit later console
or menu change becomes the new saved choice. An unavailable saved combination
produces one startup warning and uses compatible hardware for that launch while
retaining the original preference. Selection does not run again on level changes.
It does not modify Windows or vendor-wide GPU preferences.

## Runtime controls

- `r_driver auto|dx9|dx11|gl`: select the driver, with confirmation before restart.
- `r_driver_active`: read the actual driver.
- `r_device_list`: list compatible routes, stable IDs, names and the active route.
- `r_device auto|<id>`: select a device compatible with the current driver.
- `r_device_active`: read the actual device name.
- `r_vsync 0|1`: change VSync without requesting an engine-host restart.

The pause settings Graphics page exposes the same preferences. Its Graphics
driver row opens a list before changing a preference: Auto, Direct3D9 (dx9),
Direct3D11 (dx11) and OpenGL (gl) on the desktop. Its device page lists the
devices available to that API and marks the active device. Both lists label and
highlight Auto (recommended). Opening a list never requests a restart; choosing
a different preference still requires confirmation.
An interactive restart defaults to **No** in the confirmation dialog. Recording
or playing a demo must stop before changing the backend/device; the ordinary
movie build/host checks remain in force.

Physical IDs use PCI vendor/device/subsystem/revision identity. Native indices
and DXGI LUIDs are refreshed at startup rather than saved as preferences. Identical
adapters with identical PCI identities are not yet disambiguated by PCI location;
that remains a discovery-extension requirement for such machines.

## Restart boundaries

Requests are applied at a complete-frame boundary, before polling input/starting
AI. Compatible SDL switches (D3D11/OpenGL and D3D11 device changes) recreate the
device/resources in the same engine instance and retain player/session objects.
The existing graphics reset lifecycle also rebuilds the keyboard handle; sound
channels remain live. Native X1/X2/X3 settings frames and glyphs are
precached again after reset, preserving the open settings page, selection and
slide state alongside the main pause menu skin.

Crossing the D3D9/SDL adapter boundary currently requires replacing the concrete
engine adapter because graphics methods still reside on its subclass. The host
keeps its window/process and optional content configuration, captures a same-build
snapshot, rebuilds the adapter and restores the session/world/entity/audio state.
Host frame-advance mode is retained separately. The DX9 host explicitly shows
its existing Form before entering the manually controlled render loop, including
cold startup and a switch from an SDL host. An initialization failure attempts
to restore the previous adapter and snapshot. This is the smallest supported
boundary in the present inheritance architecture; it is not yet a renderer service
that can be detached from every engine adapter. Further composition can reduce
that boundary without changing the user-facing settings API.

Game state restoration preserves the current host's graphics choice rather than
selecting the backend/device from historical console values in a snapshot.

## API-specific selection

D3D9 uses the devices exposed by Direct3D9 enumeration. D3D11 uses DXGI hardware
discovery, supported-device probes and, when available, `IDXGIFactory6`'s
[high-performance adapter order](https://learn.microsoft.com/en-us/windows/win32/api/dxgi1_6/nf-dxgi1_6-idxgifactory6-enumadapterbygpupreference).
Creation verifies that the native D3D11 device's actual adapter LUID matches the
requested route. A menu selection alone is not accepted as proof of the device.

Standard WGL/SDL2 does not expose arbitrary Optimus GPU selection. OpenGL therefore
offers its system-selected route and reports `GL_RENDERER`; it does not claim to
apply a different physical GPU merely by changing an integer setting. For this
computer the tested routes are Intel HD Graphics 4000 in D3D9, Intel/NVIDIA GTX
770M in D3D11, and the system-selected Intel device in OpenGL. These are local
discovery results, not a fixed list embedded in the engine.

The portable catalogue reserves `webgl` for browser hosts and rejects it in the
desktop host. The current `XSharpWeb` project is still a shell rather than a
working WebGL engine adapter. Browser rendering/initialization and its confirmation
integration remain separate work; this change does not implement that backend.

## Pinned native SDL build

Upstream SDL2's D3D11 renderer selects adapter index zero internally. The bundled
native build adds a small opt-in `XSHARP_D3D11_ADAPTER` hint and an active-selection
marker. C# verifies both that the patched route was honored and the actual device
identity. With no hint the native path retains the upstream index-zero default.

`tools/Build-NativeSDL.ps1` downloads SDL `release-2.32.10`, checks archive SHA256
`7A3C207B8509EDC487D658DF357AD764CD852D68FE248D307B25C0741D52FDF0`, applies the
reviewed adapter change and builds the shared library with Visual Studio C++ and
CMake. Sources/build intermediates stay in `%LOCALAPPDATA%/XSharp/BuildCache`;
the generated DLL, license and receipt stay in ignored `XSharpSDL/native`.
The source archive, patch identity and output hash are recorded in `build.json`.
Neither the native binary nor a complete vendor repository is committed.

On Windows the MSBuild target launches the system Windows PowerShell by its
absolute path, so Visual Studio does not need an optional `pwsh` installation
in its inherited PATH. The script supports Windows PowerShell5.1 and PowerShell7;
`XSharpNativePowerShell` can select another interpreter by full executable path.
The process runs without profiles or interaction; its execution-policy override
is scoped to that child process. Matching built-in modules are preferred when a
PowerShell7 parent supplies its module path to Windows PowerShell5.1.
The receipt is written as UTF-8 without BOM through .NET on both shells.
`NativeSDL.Patch.ps1` normalizes only line endings for strict/idempotent patch
matching; unexpected vendor code is still rejected without rewriting it.
See [the shell/build regression receipt](native-sdl-powershell-validation.json).


The SDL project builds/caches this dependency before copying output. The root
`SDL2.dll` and its license flow to build and publish output; NuGet supplies the C#
binding without its older native DLL. Desktop SDL development now needs the C++
workload and Windows SDK for an uncached build. D3D9-only applications which do
not reference SDL retain their previous requirements. `XSharpBuildNativeSDL=false`
opts into the unpatched NuGet native dependency, which cannot fulfill explicit
D3D11 adapter selection. Do not use that mode to claim such selection works.

## Rendering preparation

Scene fades and native master brightness now use the pinned SDL GPU color-lookup
extension, avoiding synchronous full-scene CPU readback/conversion. See
[GPU color effects](gpu-color-effects.md) for lifecycle, native build requirements,
pixel regression coverage and repeatable Release measurements. D3D9 retains its
existing shader path.

SDL batching is explicitly enabled because the host selects a driver explicitly.
Text uses bounded CPU/GPU canvases prepared with the fonts, rather than allocating
and destroying a texture for every ordinary debug string. Oversized authored text
retains the previous raster fallback. Native readback tests compare cached text
with exact-size GDI+ rasterization and exercise cache eviction.

Scene texture coordinates/colors are retained until retessellation. Camera/scale
changes update a reusable position buffer with the same arithmetic order; repeated
presentations reuse it. Mutable palette expansion uses a 256-entry fade/color
lookup, preserving byte rounding, and identical palette writes do not invalidate
expanded atlases. Palette expansion remains CPU preparation; SDL performs native
geometry submission and presentation. Pixel tests protect both drivers.

See [video timing](video-timing.md) for the 60 Hz simulation limit without skipped updates, presentation
deadlines, refresh tests and the limits of hidden-window performance measurements.

## Input discovery and frame stalls

Profiling the three real desktop adapters identified periodic DirectInput
inventory enumeration on the frame thread. The first inventory remains synchronous
during initialization. Later queries publish cached complete snapshots while a
single worker enumerates using its own temporary DirectInput COM interface. The
active acquired controller is still polled/opened/released on the input thread.
No gameplay, log/connection callbacks or shared COM handle run on the worker.

Connection changes are delivered on the next discovery poll after completion
(usually within two 500 ms polls). A refresh error is observed once and retains
the previous good inventory, avoiding false disconnects. Hosts with custom or
legacy providers keep their existing behavior. Deterministic inventory tests
cover pending work, bounded scheduling, publication and failure/retry; the
existing monitor tests cover connection/disconnection notifications and handles.
Physical unplug/replug has not been repeated as part of this rendering change.

D3D9 resource cleanup also releases every owned surface reference obtained from
`GetSurfaceLevel`/`GetRenderTarget`, including wrappers around borrowed textures.
Previously the retained back-buffer reference could keep its swap chain attached
to the window after disposal and prevent D3D11 restart (`CreateSwapChainForHwnd`,
access denied). Two native lifetime regressions fail before the cleanup and pass
afterward. The end-to-end driver restart smoke additionally protects the window
transition and world/session state.

The DXGI identity query balances the extra reference returned by SDL's
`SDL_RenderGetD3D11Device` (pinned source: `SDL_render_d3d11.c`, native getter),
as well as the separate `QueryInterface` reference. A native regression repeatedly
creates, presents and disposes D3D11/OpenGL renderers on the same HWND; it failed
with the extra D3D11 reference retained and passes after the ownership fix.

## Validation on 2026-12-07

The full gate passed 7,555 managed tests across nine projects and 166 Python
tests, plus the retained production Iceless replay contract (418 inputs for
Y/VX/VY/HP/RNG and X through318; camera and later X remain open). Native tests
cover pixels, GPU identity and resource lifetime. The muted complete-engine smoke
passed four backend transitions and two physical D3D11 device selections while
checking the measured entity/session/frame/RNG state.

The local muted Penguin timing fixture measured approximately60FPS with VSync
off on all three drivers after caching geometry/text/palettes and moving later
controller discovery off the frame thread. This is not an all-map throughput
guarantee or a new FPS replay of the reported Sponge movie. Synthetic refresh
timestamps protect scheduling; physical display modes were not changed.

Debug Sandbox compiled without warnings/errors. Release Demo publication
contained the expected pinned SDL DLL/hash/license and excluded X2/X3 assemblies
and native audio. The release workflow now requires the native library/license;
its executable package-admission tests cover missing files. Publication checks
do not substitute for an installed GUI/cold-launch test. See the
[dated validation receipt](graphics-devices-validation.json) for measurements,
commands, counts and limits.

## Existing executable settings

The window/debug/save-slot section keeps its historical
`ProgramConfiguratinSection` name. Its single type now lives in the Core assembly;
DX9 and SDL forward their former public type names to that definition. This
allows either renderer to read an existing `.dll.config` created by the other
without adding a duplicate section, deleting the file or resetting its settings.
New files use the Core type; both old assembly-qualified names remain supported.
See the [configuration regression receipt](renderer-config-validation.json).

## Subsequent frame stalls and restart regressions

The [frame-presentation receipt](frame-presentation-validation.json) records the
short-text fade regression, the no-frame-skip policy, DX9 form visibility, native
settings reset coverage and selectors. The central regression runner prepares
six complete-engine X1/X2/X3 settings-reset cases across D3D11/OpenGL when the
built Sandbox data assemblies and native audio are available. It records missing
external fixtures explicitly; renderer pixel/lifecycle unit tests still run.
