# Optional X2 level simulation

`X2GameplayModule` registers game-specific level controllers without depending on enemy/boss content or a visual/audio backend. The engine supplies generic level-controller factories and stable controller priorities. Referencing `XSharp` does not load this module. The demo and original-movie comparison host select it explicitly.

The first controller translates Wire Sponge's **tentative weather selection**, X2 USA `$07:FF03..FF44`, owned by small-pool dispatch `19`. It reads integer player coordinates, the region table at `$06:E91B`, and choice weights at `$06:E938`. The original retains the preceding band's weights at inclusive boundaries. It draws from the common RNG after player/actor controllers, including when the tentative result is clear weather. The lower-area and table-sentinel branches do not draw.

The controller's candidate, region and defined-output flag are saved simulation state. No renderer, sound device, callback or reference trace is stored. This component can also be tested without an engine through `X2WeatherSelection.TrySelect`.

This is the selector portion of the native weather controller. The transition queue, timed weather activation, rain/heat/wind effects, player-death path and all other stage-controller behavior remain to be ported. Candidate selection must not be described as a complete weather implementation.

Read-only BizHawk observations cover 560 updates. The device-free test starts the RNG once and reproduces global+weather seeds through frame 553. The complete engine run of all 4,186 `Gap Jumps.bk2` inputs now matches the seed through **553**; its next difference at **554** is an unported Scriver death/drop draw. Player/camera motion still match through **2001**. Restoration from 635 passes 20 updates of observed engine state. Actor/effect RNG calls and the original skipped logic update at 2185 remain pending.

The [scene comparison](../docs/physics-scene-parity.md) and `docs/parity/gap-weather-selection-source.json` record source hashes, revision, native values and the complete result. Tests exercise every region boundary, all four random alternatives, no-draw paths, original tables, module isolation/rollback, controller order and sparse entity buffering.
