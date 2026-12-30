# Wire Sponge rain and the lightning flash (B90)

[Orb feedback and commands](x2-weather-orbs.md) and
[lightning contacts](x2-rightod-discharge.md) were already in place.
The transfer actor selected a page but nothing consumed it. A stage
loaded with the original placement and the command sequence 0, 4, 8,
10 had no color pass when the owner entered its storm action.
Applying the fixed color to every object and background would also
erase the rain during the lightning pulse.

## Two inputs to color math

The X2 USA stage request at $00:9D67 selects lists $20, $68 and $6E.
The $68 page places a 32 by 32 cell map at VRAM word $0C00.
Every cell follows the same 4 by 4 pattern, including the last row and
column. Its first tile is $30, the next row begins at $34 and the last
tile is $3F. The local stage build validates the 1,024 cells and embeds
only the initial 16 tiles from $6E and the overlapping transfer sources.
The resulting 896 bytes stay in the local build output.

In the stage control, the layer masks start at $13 and $00. $07:FA81
selects $1B and $04, with mode 9 and $2130/$2131 equal to $02/$13.
The secondary screen contributes BG3 in CGRAM 13 to 15. Transparent
secondary pixels use the fixed RGB value published by the lightning
actor. Only BG1, BG2 and OBJ palettes 4 through 7 add that second
operand. OBJ palettes 0 through 3 and the backdrop keep their colors.
The first queued page has 969 transparent pixels and 55 colored pixels
per 32 by 32 repeat. The tests distinguish fixed light at those 969
locations from the three independent rain colors at the other 55.

The NMI controls execute the relocated CPU code with the initial
stage-02 shadows from a verified BSNESv115+ Gap Jumps state. All
4,187 states of that receipt have the ordinary clear layer masks.
That movie establishes the starting registers only. The activation
and the later DMA writes come from separate controlled CPU runs.

## Scroll, transfers and transitions

$07:FACC clears the fractional and low horizontal bytes. $07:FB61
adds one to the horizontal pixel and subtracts one from the vertical
pixel on each storm visit. The horizontal register also adds the
unsigned camera X divided by two. Its low byte wraps at 256.
The first visible row samples scanline one. The stored vertical byte
comes from the original owner position. The two marker controls give
175 and 127 on the first storm visit. A previous low action 2 clears
that byte and leads to 255. A skipped visit advances neither axis.

| Owner visit in the controlled sequence | Result |
| --- | --- |
| 105 | End of the bridge, rain still disabled |
| 106 | First storm visit, initial tiles and black palette |
| 107 | Group $B1 initialized, preceding tiles retained |
| 108, 111, 115, 119 | Successive page requests to word $0180 |
| 136 | Palette reaches the steady peak |
| 156 | Exit begins with the same peak |
| 159 | First darker published colors |
| 186 | Last storm pass |
| 187 | Ordinary masks restored while the climate byte still holds 3 |

$7E:2236 confirms 256 bytes per transfer with a 128-byte source stride.
$07:FDCD publishes the current RGB ramp before advancing its channels.
The second pulse and the descending intensity of the discharge use
the same transparent-pixel rule. The owner retains the last issued
page if a new transfer is unavailable. A missing prepared tile bank
leaves the ordinary renderer in place.

## Verification boundary

[The stage test](../../../XSharp.Tests/X2StormColorTests.cs) covers
control flow, palette selection, resource reuse and a neighboring
level. [Page controls](../../../XSharp.Tests/X2StormRainTests.cs)
cover every transfer, both axes, the palette ramp and named saves.
[Window tests](../../../XSharp.Tests/SnesSubscreenColorTests.cs) cover
opaque black, transparent pixels, scale, viewport edges, addition,
subtraction and clearing the previous image.

These checks exercise managed pixels and CPU requests. They do not
verify the Windows device readback, hardware upload timing under an
interrupted NMI, an entire movie, or the distinct high action 10 and
low cloud graphics. A low-memory import missing the upper weather
queue cannot recover an in-progress storm. Old positional saves do
not carry the new rain fields.
