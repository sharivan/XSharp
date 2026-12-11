# Native level palette animation and Gator presentation

This is a functional source-derived implementation, not complete SNES PPU,
transfer-budget, lag or whole-movie parity. The runtime reads imported assets;
it never opens the original ROM. The existing resource-change triggers still
select regional graphics sets; they are distinct from timed animation.

## Original mechanisms

All three supported ROM revisions place small actor33 as event type1/id33.
The source event's selector chooses a palette bytecode program, not an enemy AI.
The checked-in map corpus contains340 placements:28 X1,123 X2 and189 X3.
Several placements may request the same program; the original keeps one live
instance of each program. The decoded importer preserves the individual
activation positions and uses the existing proximity/column streaming policy.

| Game | Actor | Program directory | Color bank | Activation |
| --- | --- | --- | --- | --- |
| X1 |82:F9DA |85:8022 |85 | Initialize immediately; advance within camera-X limits at86:E324/E360; retire/rearm below the lower limit |
| X2 |01:F1BB |05:8000 |05 | Wait for the player's XY rectangle at06:EE5B; stall outside it |
| X3 |02:FE6C |05:8000 |0C | Wait for the player's XY rectangle at06:DBE1; stall outside it |

The native bounds include left/top and exclude right/bottom. X1 has no Y gate.
Unsigned open upper bounds are clipped to the engine's positive signed16.16
coordinate domain; every extracted map fits that domain.

X1 has a one-byte header (first color index) and16 colors per frame. X2/X3
have a destination-byte-offset/color-count header. Each frame is a duration
byte plus a16-bit color-data pointer. A zero duration introduces a signed
relative jump back to an earlier frame. Intro frames, individual durations
and the loop target are retained in `animations/palette-XX.json`.

The interpreter entries are X1 `84:8F52/8F7D`, X2 `08:C92B/C956`, and
X3 `04:BC02/BC2D`. In particular, X3's script bank and color bank differ.
Native BGR555 values are converted to engine palette colors; each tile bank's
transparent entry remains transparent.

## Reusable entities

`env_palette_animation` references a prepared program through `Program`.
`ActivationBounds`, `GateByCamera`, `InitializeImmediately`,
`RetireBeforeLeftBoundary`, `AffectForeground`, `AffectBackground` and
`StartEnabled` describe its policy. Enable/Disable/Toggle/Reset inputs work
through normal entity I/O. Data is decoded while preparing the level, before
the proximity instance can spawn. Live updates only advance the clock and
write the changed palette range. Resource-selector changes are picked up
without resetting the sequence. State serialization includes the program and
clock; transient palette references are reacquired after load.

`env_background_scroll` combines `Speed`, `CameraScale`, `InitialScroll`,
`WrapSize`, `CheckpointHorizontalOrigin`, `RepeatHorizontally` and
`SampleBeforeCameraUpdate`. Enable/Disable/Toggle/Reset operate independently
of the player and physics. It supplies background camera coordinates through
`IBackgroundScrollSource`; ordinary checkpoint parallax remains the fallback.

`env_shake` uses the stepped native camera algorithm: decrease the duration,
toggle the phase at `Period`, then alternate between `Amplitude` and zero.
`Duration`, `DurationVariationMask`, `RepeatInterval`, `ClockOffset`,
`MaximumPlayerX`, `AffectBackground`, `StartOnSpawn` and `UseSourceLogicClock`
are configurable. StartShake/StopShake and inherited Enable/Disable/Toggle
are regular inputs. It implements `ICameraShakeSource`. World rendering samples
the presentation offset once; it does not move collision, proximity activation
or HUD coordinates. The optional `ILogicClockSource` carries a replay's
imported counter phase rather than guessing it from an unrelated host timer.

## Wheel Gator

Native type2/id12 creates regular actor16 at `03:EA4B..EABE`. This is a stage
object, rather than a special universal background-scroll mode. It enables a
custom background controller, moves X by0100 (one pixel per update), masks the
visible X to1FFF, and sets background Y to camera Y shifted right once. The
camera value is sampled **before** that update's camera-follow pass. This order
is observable in the retained trace when the camera starts moving vertically.

Before player X reaches0F00 (3840), each logic counter divisible by64 requests
a horizontal shake: `(RNG &31)+32` updates, amplitude2, period1. `08:DF90`
initializes it; `00:E104` consumes the first decrement/toggle in the same
update. The background continues its own scroll, without that horizontal shake.
The importer emits one `env_background_scroll` and one configured `env_shake`;
the renderer contains no Gator stage-number check.

The read-only original reference is the first1200 frames of
`Gator Capsule.bk2`, using its BSNESv115+ core in BizHawk2.11. No player/WRAM
writes or direct scene teleport were used. Source hashes and reduced consecutive
fixtures live in `docs/parity/native-level-animation`. The palette fixture
distinguishes WRAM palette data, actual CGRAM data, lag and queued graphics work.

## Regeneration

```powershell
python tools/levels/regenerate_levels.py
python tools/levels/regenerate_levels.py --check --no-build
```

The first command rebuilds the importer, extracts the three games, applies
versioned stage hooks, validates every palette placement/program and Gator
controller, then publishes runtime `.xlevel` assets and editable `.xproject`
sources. `--check` performs the same extraction/validation without replacing
destinations. The editable round trip retains program resources and semantic
entity properties. No runtime `subid` property was introduced.

## Remaining precision boundaries

- Gator's palette actor additionally stalls when native graphics-work counter
  `1F38` is nonzero. Captured frames239 and242 demonstrate this without a lag
  frame. The shared sequence regression supplies that source gate explicitly;
  the general engine does not yet emulate the SNES transfer queue. This is an
  optional high-precision scheduler follow-up, not proof of full native timing.
- Native cutscene/global freeze gates `1F1A/1F2C`, X3's `1F5F` gate and campaign
  world changes are not fully mapped to engine policies. X3 stage02 alternate
  palettes are imported disabled for the fresh world and remain available via
  I/O. X1's completed-world alternate program remapping still needs integration.
- Palette animation changes tile appearance without replacing tile pixels.
  The Gator capture window240..400 shows palette changes; its observed VRAM
  writes also include scrolling tilemaps and player graphics. Those writes must
  not be mislabeled as animated level tile pixels. A complete census/port of
  separate direct-VRAM graphics programs and editor animation preview remain
  open. This delivery must not be reported as every animated effect in41 maps.
- Native object allocation, global RNG call order and lag can change phase and
  duration in a full replay. Functional entity tests and a source clock fixture
  do not certify full scene/RNG parity with `Gator Capsule.bk2`.
