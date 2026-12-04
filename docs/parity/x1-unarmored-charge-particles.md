# X1 long-charge particle regression

The X1 particle selector previously promoted sheet70 (yellow) to sheet71 (pink)
whenever the player countdown reached01. An unarmored ordinary charge reaches
that count too, so holding Shot long enough displayed the arm-upgrade indicator
even though release correctly created the ordinary level2 charged projectile.

The original `$81:A1E1..A1EF` checks armor bit02 before testing countdown01 and
selecting sheet71. `NativeChargeParticles.StageX1` now receives that capability
from the actual player. The native50/01 thresholds are retained for strict X1.
The existing relaxed X1 clock uses100/39 decimal instead, matching the ordinary
and arm-upgrade readiness of that opt-in policy. Neither policy gives an
unarmored charge the pink tier. Rendering still reads prepared resources and
simulation age; no asset, projectile, damage or serialization format changed.

The source bytes are already retained by
[`player-armor-source.json`](player-armor-source.json), range81A1B5, and regenerate
through `tools/parity/extract_armor_source.py`. The new bounded instruction test
executes the actual gate for all256 countdown values with and without arms,
checking512 combinations. The existing195-update original armed-particle trace
continues to pass. Additional tests hold charge for400 updates under both clocks,
check the real Player/effect wiring and verify that release still chooses the
ordinary or upgraded projectile. Before the fix, three of the four new pure
charge cases failed (both unarmored clocks and the relaxed armed readiness).

Validation:36 focused cases pass; the complete engine suite passes6,411 cases
with34 existing skips and no failures. Core, Demo, Sandbox and hosted smoke
builds have zero warnings/errors. The muted Direct3D9 Penguin host exercises
40/110/400-update unarmored holds and a200-update armed hold for each clock.
It checks1,300 actual particle updates in total, projectile ownership/admission,
charge resumption and unchanged precache counts. No runtime ROM is used.
The tested core, test, Demo, Sandbox and smoke DLL hashes match.

The host verifies the selected particle tier during rendered gameplay; this is
not a new original-emulator PPU comparison or a complete armor/weapon parity
claim. See [the exact validation receipt](x1-unarmored-charge-particles-validation.json).
