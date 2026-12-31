# B429. Sigma dialogue after a remaining-life retry

## What the X3 USA CPU wrote

`python -B -m unittest -v test_x3_sigma_retry_messages` in `tools/parity`
runs the two window consumers. Each arrival uses the stage 13 hatch from
B194, the admitted boss slot, the B195 text-worker grants and a controlled
lethal hit on the first form. The first run leaves `$1FB2` at `$01`, the
fixture's music-suppression bit. The two retries additionally set `$1C`
to exercise the three other boss-introduction bits.

| Arrival | Button during text | First form grants | Kaiser grants | Writes to the glyph data lane, first and second | Page polls |
| --- | --- | ---: | ---: | --- | --- |
| First | Mapped bit 7 | 326 | 187 | 192 and 107 | 4 and 2 |
| One reserve left | Mapped bit 7 | 326 | 187 | 192 and 107 | 4 and 2 |
| Last life | Start | 160 | 94 | 192 and 107 | 4 and 2 |
| New initialization after game over | Mapped bit 7 | 326 | 187 | 192 and 107 | 4 and 2 |

All four arrivals allocated messages `$32` and `$33` in `$1818` at
opening visits 32 and 128. These are the isolated B195 opening clocks.
The text task made the same number of `$00:E6A1` writes and `$00:E792`
polls. Start selected batches of eight at `$00:E72F` 26 and 14 times.
In this test the first form entered combat at 401 instead of 566 with
Start, and the second at 739 instead of 827. The retry still displayed
both messages under these grants.

## Scope

The reserve branch `$00:9D02..9D40` consumes a life and retains `$1FB2`.
With no reserve the route changes to game over. Its `$00:A17C..A188`
prefix still retains that byte. A separate fresh initialization at
`$00:99A1` clears it. The test grants the fade return and reuses the
previous `$1FAE..1FFF` stage globals with a newly admitted hatch.
It does not play the lower shaft or the game-over menu. An uninterrupted
recording from the defeat through the next entrance can check for a
different signal during that interval. No Sigma-specific seen bit was
introduced on this evidence.
