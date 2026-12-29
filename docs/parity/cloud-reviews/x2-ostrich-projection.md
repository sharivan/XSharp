# X2 · Which background reaches the Ostrich arena

B89 has separate checks for the [rising sky](x2-ostrich-sky.md) and
the arena bands. The two paths change at different times from the
[launch light](x2-ostrich-light.md). A valid tile page by itself
does not guarantee the correct 256 × 224 viewport.

## Original display

A private controlled X2 USA approach ran twice from reset. BizHawk
used BSNES v115+, normal 100% speed with clock throttling, zero frame
skipping, muted audio, 256 × 224 output and an 8:7 aspect ratio.
Continuous and paused frame-advance runs matched for 3,690 consecutive
video buffers and five memory domains. Both runs reported two X11
BadMatch warnings. The compared buffers remained readable.

A separate reconstruction of the original pictures covered displays
2376 through 3690 inclusive. All 1,315 matched the original output.
The following checks address the background *before* compositing,
including pixels hidden by other layers and sprites.

| Logic visits | Path | Independent viewports | Winning background samples |
|---|---|---:|---:|
| 2806–3365 | BG3 sky | 32 | 23,617,050 |
| 3366–3690 | BG2 arena | 1 | 15,307,751 |

The sky scrolls by eight rows on each active visit. Both 2-bit pages
are identical. The arena uses a 512-pixel row, a camera X of 6048
and twelve horizontal shifts. The twelve runs cover all 224 lines.
The foreground, flash and objects continue changing over the arena.

## Engine controls

`X2OstrichProjectionTests` records the engine's texture submissions,
checks the palette reference and source dimensions, and copies each
visible row at its actual screen offset. A digest over 560 consecutive
sky projections covers the rocket ascent and transfer, starting after
the first 90 scroll requests. The arena digest checks the same viewport
from both load sets. The shaft marker needs its earlier camera approach.
A fresh scan at the later Y misses its lower strip.

The digests come from independently unpacking the original tiles, pages
and scroll registers. They cover background indices only. This leaves
the final engine color composition, Windows display, player and actor
histories outside the comparison.
