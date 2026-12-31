# B418. Agile Flyer arm and hull priority

The [CPU check](../../../tools/parity/test_x2_agile_order.py) starts at
the stage 11 actor marker. The entry loader publishes the stage selector
and the original object attributes. Visit 0 is the first attack dispatcher
after the gauge. The receiver is fixed. The attack runs the normal
$00:98FB RNG draw before the projectile and actor sweeps, and the
$00:CF29..CF2F camera transfer after both sweeps. $00:E26D publishes
the hull to $1F42, then $00:D228 consumes it once per visit. BG2 follows
the pivot ($0668,$0538) relative to the hull.

| Family | +$12 | +$11 without facing | OBJ | Palette |
| --- | ---: | ---: | ---: | ---: |
| $59 extension, both arms | 4 | $2D | 2 | 6 |
| $2A parent flash | 0 | $2B | 2 | 5 |
| $2A upper and lower children | 2 | $2B | 2 | 5 |
| $2A volley | 4 | $29 | 2 | 4 |
| $5D before and after shock | 2 | $29 → $39 | 2 → 3 | 4 |

The lower OBJ number wins when two objects cover the same position.
The $0740, $0780 and $07C0 lists retain their append order. X belongs
between the latter two lists. The selected OBJ2 then loses to any opaque
high BG2 pixel. OBJ3 stays above both high maps.

Seed $0083 at visit 82 produces the two fully extended arms, a flash
on the right and two split projectiles on the left. Seed $009B mirrors
the opening. Each crossing has 1,080 selected positions behind high
BG2 and 218 positions with at least two opaque actor candidates. The
health bars, X and terrain are outside those counts.

## Package check

[The fixture](../../../XSharp.Tests/X2AgileFlyerOrderTests.cs) loads
stage 11, checkpoint 2 and walks right through the door, dialogue and
gauge. It sets the same RNG seeds at the first attack. The test records
the actual actor draw calls and high tile passes. It removes the common
view shake and compares indexed winner and occluder planes at 256×224
with [28 CPU samples](b418-agile-order.json) across six columns. The two
center columns also run with the original capacity limit disabled.

Before the change, visit 59 exposed 432 positions that should have
been covered in the center column. BG2 was drawn high over the terrain
but did not cover actors. The corrected pass preserves the existing hull
scroll. The flash and split shots also need their own queue selectors.
The first split at visit 80 allocates $1398 and $13D8 after $1318.
Both children initialize in that sweep and publish at 81. The second
split at 84 uses $1318 again. That slot must wait for the next sweep,
while $1418 initializes immediately. The test checks both sides of this
boundary. The open pool uses the factory's first free index for order.

The satellite keeps selector 2 through the change to OBJ3 at visit
113. This control checks submission and priority. It omits the Cx4 and
DMA services and makes no claim about the transformed satellite image.

Run `python -B tools/parity/test_x2_agile_order.py --write` against the
local US revision to regenerate the receipt. Run the same command without
`--write` to verify it, then run `X2AgileFlyerOrderTests` with both
packaged pools available. These are isolated CPU and packaged draw checks.
They exclude a full display and hardware renderer comparison. The center
crossing at visits 81 and 83 can exceed 34 OBJ columns per scanline and
is excluded from the projected image series.
