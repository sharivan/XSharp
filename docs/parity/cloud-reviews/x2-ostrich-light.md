# Overdrive Ostrich launch light

The [native transition](../native-code/x2/x2-shared-01cc61.md) starts a
fixed-color sum. $01:CC42 clears $C9, sets $CA to $3F and initializes
all three operands to zero. The next two visits still add zero. Each
subsequent even visit increases all three operands once, reaching 31 on
the camera transfer. The arena keeps this state until X reaches the
vertical threshold. Then $01:CCF1 subtracts one per visit and disables
the effect on the visit that reaches zero.

For each affected channel the PPU adds the five-bit operand and clamps
the result to 31. The mask covers the three backgrounds, the backdrop
and object palettes four through seven. Lower object palettes retain
their original values even while the background is completely white.
Interpolating every output pixel toward white would dim the difference
between an already bright channel and a dark one. It would also whiten
X and the health bar.

The rocket carries this request through its fall, after returning BG2
scroll control to the arena. The existing boss flash keeps priority.
Without the original stage and active compositor, the older whole-screen
fallback remains available. This leaves the editor independent of the
hardware composition path.

`test_x2_ostrich_light.py` checks the enable and three operands across
the full transition, both sides of the release threshold and all 31
restoration visits. `X2OstrichLaunchColorTests.cs` checks unequal channels,
saturation, transparency, low and high object palettes, neighboring
stages and retirement. This evidence covers the color rule. Full scene
parity, including the arena scroll and all actors, is a separate task.
