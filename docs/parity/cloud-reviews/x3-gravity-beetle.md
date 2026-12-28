# Gravity Beetle shots and the upper field

X3 USA, stage 03. See [actor $22](../native-code/x3/x3-gravity-beetle.md)
and [effect $23](../native-code/x3/x3-pool-f527-23.md). This is a local
graphics regression. Whole-movie parity remains open.

## Shot palette

Both exported PNGs encode pixel indices using the same reference row.
The game selects the display palette separately. At $13:F949 the $22
child changes the low bits of +$11 from $29 to $2B (also $69 to $6B
when mirrored). Both the ordinary orb and the rising core select OBJ 5,
at $0C:EAA8. The boss rotates colors in OBJ 4 at $0C:EA88. Changing
the reference palette before decoding the PNG would change its indices.
The engine now selects the independent row at draw time and keeps
the existing native animation images.

## Upper field

The black region is a window on BG1 and BG2. Clipping only one map,
or painting a black sprite above everything, fails at overlapping
objects. The two map passes now submit only the uncovered bands. The
backdrop shows through. OBJ, the core and the meters keep their normal
drawing order. The renderer translates the native viewport within a
larger display and projects inclusive edges before scaling.

$01:D175 initializes rows 0 through 88. $06:DA01 supplies the 27
insets from the outside toward the center. The first addition and
subtraction wrap in a byte. The following 80 updates saturate the
edges, then the field waits for the defeat signal before closing.
A left edge beyond the right edge means an empty window on that line.

## Reproduction and scope

- Run `test_x3_gravity_window.py` with `XSHARP_TEST_ROM_X3`. It executes
  the palette writer, initializer, expansion, poll and closing routines.
  The four SHA-256 values cover both edges on all 89 rows for 590
  submissions at X 171, 38, 232 and 128, Y 44.
- `X3GravityBeetlePresentationTests` checks those same streams on the
  managed side, native and enlarged viewports, and both real packaged
  art sources while changing the body's colors.
- An additional muted BSNES Mercury 094 accuracy run used the stage 03
  boss state, with low health forced for the field sample. The stage
  change retained intro graphics. Exclude those backgrounds from
  visual comparisons and use only the isolated records. In that
  experiment the small slot initialized at relative update 223. At
  275 the center row at (171,44) spanned 123 through 219. The first
  fully open display followed update 303. OBJ 5 agreed with the
  table in all 560 normal and 317 low-health samples. The analysis
  used consecutive window and palette records. The prepared state
  showed unrelated background corruption, so the surrounding scenery
  and full framebuffer were excluded from this comparison.
