# X2 wall-kick preparation and repeated Jump

The LevelSandbox movie recorded on2026-11-28 at08:00:17 reproduces repeated
Jump presses next to a wall/ceiling in Morph Moth's stage (X2 stage1). The movie
contains259 inputs, begins at engine frame80124, and equips all four X2 parts.
Its initial player position is4134.890625,1903.4453125. The earlier Sponge paths
inside its session snapshot are collected-item history, not its current stage.

Movie SHA256:
`4F70FD6A1EE5AD70F9F10E3BCEA50F66DAC3B57BCC44B00AA95CC2EC54C18B1F`.
Recorded engine MVID:
`e4d9e4cb-32a8-4037-88f4-8880c6d4a05a`.
Initial-state SHA256:
`7994BD385D0EC59093B2CAE83A07987486EAFA2B49FD94B2E809F9B451B5F44C`.

The unmodified recording replays strictly with its original compiled engine.
At movie updates57..104, repeated presses restart the wall-kick preparation
while X stays at the same position in the air. The engine previously admitted
another wall kick at age3, before preparing the first kick's impulse. This
repeatedly reset both wall-jump and jump timers.

## Original code and correction

The pinned X2 USA ROM uses a substate dispatcher at `$08:9A8C`. Initialization
and substate02 (`$08:9A99..9AE3`) retain a stationary preparation timer and
never test fresh Jump. The negative timer selects substate04, initializes the
impulse and returns without displacement (`$08:9AE4..9B16`). Only substate04
tests fresh Jump at `$08:9B2F`, after its ceiling check. Successful headroom and
wall probes can request another kick through `$08:BA47` before first movement.

The engine now rejects repeated requests through preparation ages1..5, while
retaining the original re-kick opportunity after age6 has prepared the impulse.
This follows controller phase boundaries rather than an arbitrary input cooldown.
`UseOriginalWallJumpTiming` selects this rule; existing custom/legacy timing
retains its earlier extension. The X1/X3 defaults are not newly calibrated by
this X2-specific finding.

Source receipt: [reviewed ranges](parity/x2-wall-kick-input-source.json).
Regenerate or verify without another live emulator session:

```text
python tools/parity/extract_wall_jump_input_source.py --rom XSharp/Assets/ROMs/BestGame.mmx
python tools/parity/extract_wall_jump_input_source.py --rom XSharp/Assets/ROMs/BestGame.mmx --check
```

## Regression evidence

Six production-player cases cover fresh presses at preparation ages2..5,
the still-accepted prepared-impulse window, and the legacy restart extension.
Three failed against the pre-fix implementation; all pass after the correction.
The focused ladder/motion/collision suite passes497 cases. Existing original
Gap Jumps/Stag wall-kick fixtures remain part of that suite.

The private research folder is
`%TEMP%/xsharp-armor-research/Sandbox-latest-demo-20261128`.
It retains the original BK2 copy, strict baseline trace, images and exact-build
replay probe. Corrected-build research explicitly restores the same-layout
snapshot and plays its inputs; no serialized fields changed. This is a declared
research import, not removal of production demo build checks. It is not a live
BizHawk replay or proof of whole-stage equivalence to the original.

The corrected259-input run completed. Its restored frame0 matches the baseline
in all recorded fields. The first difference is update62: the former code resets
the kick, while the corrected code finishes preparing its impulse. On update63
X moves from `(4134.890625,1879.42578125)` to
`(4136.359375,1874.3515625)`; the old run stays at the former position through104.
Both runs return to standing by259. Later exact-boundary re-kicks can still
suspend motion, as permitted by the original substate04; the fix deliberately
retains that behavior. Reviewed traces and build/mode metadata are retained in
[the comparison manifest](parity/moth-wall-kick-input/manifest.json),
[before](parity/moth-wall-kick-input/before.csv) and
[after](parity/moth-wall-kick-input/after.csv).
