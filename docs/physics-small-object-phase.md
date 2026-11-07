# X2 small objects consume the completed camera

The X2 USA main update `$00:CE75..CF4E` dispatches player, weapons and large
actors before camera motion. `$00:CF26` calls main camera `$00:DDDC`, followed
by camera attachment and background camera updates. `$00:CF39` then dispatches
small objects through `$00:D008`, iterating `$1818..1D17` in ascending slot order.
This includes weather selection, fragment initialization/flight and player effects.

At `Gap Jumps.bk2` frame 611, the Scriver fragment at `1938` is at `(5457,74)`.
The previous camera X is 5518; frame 612 moves it to 5522. `$01:F10C` calls the
camera culling test before integrating motion. With the completed camera,
`5457 - 5522 + 64` is -1, outside the unsigned native window, and the fragment
is removed without changing its coordinates. Testing against 5518 incorrectly
allows another movement to `(5455.5,79.375)`. Reusing that released slot then
propagates the wrong fractional bytes to later effects.

The core's optional `Entity.UpdateAfterCamera` phase separates this content from
the ordinary actor pass. The X2 weather/fragment dispatcher and small-effect
adapters select it explicitly. Debris and effects use native slot order within
the phase. Newly allocated small objects initialize at its end; their controller
first runs on the next update. Player movement, weapon and large-enemy phases
remain separate. Native object capacity remains independently selected through
`UseOriginalObjectSlots`.

Device-free tests cover scheduler ordering/initialization/frozen exceptions and
replay the original fragment through 611, then distinguish the two camera inputs
at its removal boundary. Hosted comparison separately verifies native positions,
lifetimes and slot identities; component success alone is not whole-scene proof.
The complete timing-assisted run in
`parity/gap-jumps-small-objects-cadence-diagnostic.json` matches all 5,304 mapped
small-object observations, 1,713 enemy observations and 412 weapon observations,
with exact player/camera/RNG state over the complete movie. Restoration from
1442 also reproduces the following 20 updates. This report predates the separate
fragment draw-request audit and does not certify visible pixels or unmapped objects.
The later `parity/gap-jumps-small-object-draw-cadence-diagnostic.json` adds the
native draw-request checks for all mapped small objects and also passes, with
a separate 20-update restoration from 553.
The native host still couples its broad post-think lifecycle to rendering, and
the default effect art is a projection. Those architectural/visual limits and
autonomous graphics-loading cadence remain separate acceptance work.

Provenance: X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`, movie
SHA-256 `7A880EF4635D2B15F8AF963DF6E2915C7D37A09B43160ED37F4E5BEC62134E4E`.
The original fragment fixture and its complete low-WRAM capture hash are pinned
by `XSharp.Tests/Fixtures/X2/x2-enemy-component-source.json`.
