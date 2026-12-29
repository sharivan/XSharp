# X2 Sea Canthller, the source of the beam

[Report R03](field-reports-2026-12-29.md#r03-x2-sea-canthller-beam-order-b158)
concerns the lower projector. A sprite drawn after the hull can obscure
it continuously. The screenshot alone does not identify a submission
tick or a rendering path.

## Sprite fallback

Without a composition target, the wide and narrow forms share one
drawable. It previously chose layer 1 and could be inserted after the
emitter. It now inherits the emitter's layer and precedes the first
member of the same hull in that list. Unrelated actors keep their
relative order. The window collector still finds the source on either
actor layer. Neither the aim nor the projected origin was moved.

Four [controls](../../../XSharp.Tests/X2SeaCanthllerProjectionTests.cs)
failed before the change, covering both directions and both widths.
All 78 Sea Canthller cases passed after the change, including the four
clock and first-row controls below.

## Composed window

The X2 USA BSNES observations in research commit `089612c5`
distinguish the OBJ selection from the subsequent hardware mask.
In the original, the first active scanline intersects opaque emitter
pixels. The parity of the submitted $09CC selects the copy. Reading
the logic counter after the next update would reverse the comparison.

| Width | Input → display | Submitted tick | First crossing | $2125 | Final 15-bit color |
| --- | --- | ---: | --- | --- | --- |
| Wide | 346 → 347 | 59 | (0,90) | $00 | $395B |
| Wide | 347 → 348 | 60 | (1,90) | $22 | $0864 |
| Narrow | 432 → 433 | 145 | (89,90) | $00 | $395B |
| Narrow | 433 → 434 | 146 | (90,90) | $22 | $041E |

The odd copy retains the emitter and the even copy masks OBJ. Keep
that distinction in the [window path](../native-cx4-windows/movie.md).
Clipping the first row or forcing the same mask on both ticks would
lose this alternation. The managed tests check the submitted mask and
projected row. A capture from the Windows renderer still needs to
check the four final colors and the adjacent water pixels.
