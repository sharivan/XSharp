# X2 Wire Sponge body

`WireSpongeControl` is a standalone controller for event `23`. The supplied X2
revision has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Its event
dispatch targets $04:9A29. The stage 02 placement is record 107 and the
stage 12 rematch is record 19. The room host chooses the active placement.

## Source evidence

- $04:9A40–9C8B and $08:E2DF distinguish the ordinary clear bit at $1FC5
  from the rematch. The body starts at the camera page plus 208 or 192
  pixels, respectively. The floor gate reads the countdown before
  decrementing. After landing, $9C01 tests the end flag without invoking
  the script advance helper. The controller waits for that external signal.
  The 32nd health increment is followed by another two-tick interval.
- $04:9D6B–9DDB selects an attack. $08:CB42 restores the carry from the
  distance comparison. Within 96 pixels the low nibble indexes $06:C9A7.
  From 96 onward it indexes $06:C9B8. A far draw of 15 reads the zero at
  $06:C9C7 and leaves the decision pending. Exactly four active seeds
  cause a rejected climb choice to draw again.
- $04:9DDC–A260 covers the jump, horizontal hook and stationary guard.
  $00:D98D subtracts 64 from the upward velocity before integration.
  $00:D9AF integrates without gravity. $00:D919 and $00:D93A accelerate
  the pull by eight subpixels before the controller clamps its stored speed.
- $04:A261–A4EF and $04:A909–A968 drive the ceiling hook, vertical motion,
  seed marker and return to the interrupted movement. $04:A4F0–A66B and
  $04:A969–A9AF govern the low-health charge and lightning offsets. Skipped
  off-room offsets count toward the strike index. Contact damage increases
  from five to seven for the 600-count boost.
- $04:9CE7–9D5C checks accepted weapon hits after the action. Values
  $0B and $14 cause recoil at $04:A66C. Only a lethal $0B selects the
  split sequence at $04:A757. $04:A735–A756 separates normal completion
  from the rematch.

## Host contract and limits

Supply camera and player coordinates in whole pixels. `Resolve` receives the
integrated body and may return contacts and corrected integer coordinates.
Fractions are retained. The input clock is the shared logic counter. Supply
one fresh shared draw per `NextRandom` call, including rejected draws.
The host supplies script flags $40 and $80 as `Marker` and `End` before each
update. Apply `RestartAnimation` with the current selector, then honor
`AdvanceAnimation`. The [entry hook](wire-sponge/Hooks.md) writes the end signal at $03:D9B8..D9D7.

`Children` groups consecutive links by count. A missing Y indicates the
caller only wrote X. Main slot availability, small slot capacity, live
seed count, child acknowledgement, collision, damage and defeat services
are host inputs. `RemainingHealth` is absent unless a weapon hit was
accepted. `Split` and `Explosion` hand off to the corresponding host sequence.
Only supply `DefeatComplete` when that sequence reaches the room handoff.

The optional source test pins the body and tables with `XSHARP_TEST_ROM_X2`.
The remaining tests use deterministic host inputs, including a save during
a suspended climb. See the [stage integration](wire-sponge/README.md) for the
room, child actors and regressions. Whole-fight parity remains open.
