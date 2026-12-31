# X2 B206 | Wire Sponge pipe edges in a storm

**On the two tested openings, X can land with his center six pixels past
the last solid pixel.** The outermost foot still touches the solid lip. Moving
one more pixel removes support. With an active wind helper the original shifts X
half a pixel left **before** that decision. XSharp ce0f310a6 moves X after
the terrain step. In 512 of 1024 storm trials this changes the resulting Y by one pixel.

The [R59 report](https://github.com/sharivan/XSharp/blob/ce0f310a6cdcdf87e155493f6df2f85840e8997f/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r59-sponge-pipe-edge-b206)
has no player coordinates. These are candidate sites for a comparison, and the
single-update discrepancy below is reproducible independently of that identification.
All positions are world pixels unless stated. The [numeric record](b206-sponge-pipe.json)
pins X2 USA SHA-1 `637079014421563283cded6aeaa0604597b2e33c`.

## Which edge carries X

Both openings begin at X=1888, one at Y=592, the other at Y=720. In the first
storm interval (1312 < X ≤ 1984, Y < 1024), these are the only exposed pairs
found with both solid $3B lips inside the interval, an intervening run of $00
and two empty rows immediately overhead. The narrower pocket at X=1696..1727,
Y=656..719 is closed by $3B above and below. The broader space at Y=864
continues past the weather boundary.

| Center X | Probe X / $7E offset / map / raw material, Y=592 | $0A03 |
| ---: | --- | ---: |
| 1893 | 1893 / $60AC / $159 / $00 → 1887 / $60AA / $158 / $3B | $04 |
| 1894 | 1894 / $60AC / $159 / $00 → 1888 / $60AC / $159 / $00 → 1900 / $60AC / $159 / $00 | $00 |
| 1977 | 1977 / $60B6 / $14E / $00 → 1971 / $60B6 / $14E / $00 → 1983 / $60B6 / $14E / $00 | $00 |
| 1978 | 1978 / $60B6 / $14E / $00 → 1972 / $60B6 / $14E / $00 → 1984 / $60B8 / $14F / $3B | $04 |

For the second opening add $0100 to the WRAM offsets. The empty interval
1888..1983 spans 96 pixels. The centers that can fall straight through span
**1894..1977**, or 84 pixels. On the left, X=1893 is the sixth empty
column when counted from X=1888. At contact the corrected center Y is 575 or 703.
Across 896 vertical trials, 112 accepted support. The counters include both top
rows, X=1880..1991, starting Y=top−18 or top−17, and X fractions 0 or 255.

The 240 side trials advance one pixel toward each wall at 30 consecutive depths
from top+18 through top+47. At X=1893 the left obstruction sets $02 and
returns X to 1894. At X=1978 the right obstruction sets $01 and returns X to 1977.
The adjacent open controls keep $00. $0A05 retains the wall material and
$0A06 the last floor sample. In 768 depth controls, facing bit $40 and published
weather $1F53=0, 1 or 3 leave the boundary unchanged. With player mode $1F2E=$80,
setting +$2F to zero extends the foot from +16 to +22. A falling value of
eight suppresses those extra six pixels. Flat support clears +$2F.

## What the packaged foreground draws

Stage $02 uses the following bus and headerless ROM offsets.

| Source | Bus | File |
| --- | --- | --- |
| Foreground layout | $12:810E | $09010E |
| Scene table | $12:D180 | $095180 |
| Block table | $16:B3E8 | $0B33E8 |
| BG1 map descriptors | $18:BAB8 | $0C3AB8 |
| Material bytes | $16:E757 | $0B6757 |
| Terrain descriptor | $06:A153 | $032153 |
| Floor handlers | $08:D1AA | $0451AA |

The 25 × 5 scene grid resolves both tops to scene 28. The eight map words
across X=1872..1999 are $158, $159, $096, $097, $095, $095, $14E, $14F.
For the four lip cells $158/$159 and $14E/$14F the descriptors are at
$18:C578/C580 and $18:C528/C530. The material bytes at
$16:E8AF/E8B0 and $16:E8A5/E8A6 read $3B/$00 and $00/$3B.

All 32,000 foreground map positions match the stage package. The base plus
five distinct resource snapshots agree on every one of 12,288 sampled points
in the two 96 × 64 apertures per version. Each point has a nonzero color index
within its tile and low BG1 priority. Palette 2 trim reaches into the $00
cells. The continuous palette 1 band follows these bounds, repeated each
32 rows.

| Relative rows | First X | Last X | Width |
| --- | ---: | ---: | ---: |
| 0..7 | 1896 | 1975 | 80 |
| 8..15 | 1896 | 1967 | 72 |
| 16..23 | 1904 | 1975 | 72 |
| 24..31 | 1896 | 1975 | 80 |

Thus the apparent opening depends on which pixels the observer treats as the
pipe. This measures tile membership and opacity only. Final RGB, weather
blending, the player's opaque footprint and any actor covering the lip require
a matching rendered frame.

## Wind reaches the landing test

At each boundary and both heights all four low RNG choices at $07:FF03
return candidate eight (16 trials). The $06:E91B limit table selects index
9 and $06:E938 supplies entries 8..11. This identifies the weather candidate
only. The [owner and helper](../native-code/x2/x2-pool-fa37-19.md) still
require the active transition, a live link and nonzero movement.

The two runs differ only in the linked owner's mode. Both keep $1F53=3.
The projectile at $1318 has ID $19, with +$37 pointing to occupied owner
$1878, ID $19, whose +$02 is 0 or 8. The control with zero isolates the
wind gate. For each mode the probe executes $00:CE9F through the stop
before $00:CF21 with M8/X8, DB=$06, D=0 at entry. X has 16 HP, no input,
phase/action/substate 02/08/02 at $09D9..DB, horizontal velocity zero and
vertical velocity −192 in 1/256 pixel units. The limit at $0A37 is $FA80.
Gravity $40 at $09F6 leaves velocity −256, advancing Y from top−17 to top−16.
The sweep covers all 256 fractions at both critical centers and heights.

| Input X | Fraction | Mode 0 support | Mode 8 integer X | Mode 8 support |
| ---: | ---: | --- | ---: | --- |
| 1894 | 0..127 | no | 1893 | yes |
| 1894 | 128..255 | no | 1894 | no |
| 1978 | 0..127 | yes | 1977 | no |
| 1978 | 128..255 | yes | 1978 | yes |

Mode eight therefore gains 256 left contacts and loses 256 right contacts.
The following selected instructions ran in this order at X=1978+128/256
on the upper aperture. M and X are widths in bits. The helper runs with
D=$1318, X=$1878. The terrain sampler uses D=0, X=$09D8 between lookups.

```text
Bus     File     M  X  Instruction       Effect
00:CEA4  004EA4   8  8  JSL $089428       Enter player update with prior contacts.
08:9952  041952  16  8  LDA $5F           Read the signed fall speed limit at D+$5F.
00:D928  005928  16  8  STA $1C           Commit velocity after subtracting gravity.
00:D9CC  0059CC  16  8  STA $07           Commit fraction and low byte of Y before terrain.
00:CED4  004ED4   8  8  JSR $D15A         Scan positive projectiles including the linked helper.
08:FD8D  047D8D  16 16  SBC #$0080        Subtract half a pixel from the low word with C set.
08:FD90  047D90  16 16  STA $09DC         Store the fraction and low byte of X.
08:FD9A  047D9A   8 16  STA $09DE         Store the high byte after propagating borrow.
00:CF12  004F12   8  8  STA $1F2E         Select the player terrain mode with A=$80.
00:CF1A  004F1A   8  8  JSL $08C314       Run when $1F2B is clear.
08:CDFD  044DFD   8 16  LDA $0006,Y       Read the signed vertical center, then add the radius.
08:CE12  044E12   8 16  JSR $D14E         Try the center first.
08:CE2A  044E2A   8 16  SBC $0007,Y       Subtract the horizontal radius for the left probe.
08:CE41  044E41   8 16  ADC $0007,Y       Add the radius for the final right probe.
08:CBB5  044BB5  16 16  LDA $7E2800,X     Read the map word at the right edge.
08:CBC4  044BC4  16 16  LDA [$10],Y       Read its material via $16:E757 plus Y.
08:D18E  04518E   8 16  JSR ($D1AA,X)     Dispatch $3B through X=$0076.
08:D265  045265   8 16  STZ $2F,X         Clear the depth override after flat support.
08:D199  045199   8 16  STA $2B,X         Write the floor bit to $0A03.
```

The [floor pass](../native-code/x2/x2-terrain-slopes.md) uses descriptor
bytes +5..+9 of 0, −1, 6, 17, 8. The contact offsets are +$29 and +$2A.
$08:D1AA points to $D22A for empty material. $08:D220 points to $D242
for $3B. The accepted flat response sets bit 2 in +$2B and terminates the
center, left, right search. The captured material witness format is
`[offsetX, offsetY, index from $7E:2800, map word, raw material]`.

## Engine check

A headless .NET 9 probe against `ce0f310a6cdcdf87e155493f6df2f85840e8997f`
loads `02.xlevel` via `LevelPackage.Read`. For each case it follows the
packaged scenes, blocks and map collisions and installs a 10 × 5 cell
neighborhood in the device-free `LadderGapPhysicsTests` world, translating
the aperture to X=128..223, top=192. The fixture's additional terrain starts
at Y=256, outside the sampled range. `X2FallingAtStep` prepares the player.
A minimal owner supplies mode and published byte to the original
`X2WeatherHelper`. No transitions or screen output run in this fixture.

`BaseEngine.AdvanceEntityControllers` and `CompleteEntityPostThink` process
the player. `AdvanceAfterCameraControllers` dispatches the helper. The
ordering control invokes that last method first, with no other active
after-camera controller. The count of differences against the ROM in each
column is independent. “Motion” samples `Landed` immediately after player
motion. “Final” reads it after both visits.

| Order | Cases | X | Y | Motion | Final |
| --- | ---: | ---: | ---: | ---: | ---: |
| Wind disabled | 896 | 0 | 0 | 0 | 0 |
| Ordinary order, early player physics on | 1,024 | 0 | 512 | 512 | 256 |
| Ordinary order, early player physics off | 1,024 | 0 | 512 | 512 | 256 |
| Helper first, early player physics on | 1,024 | 0 | 0 | 0 | 0 |
| Helper first, early player physics off | 1,024 | 0 | 0 | 0 | 0 |

For X=1894+0/256 and top=592 both end at X=1893.5. XSharp ends at Y=576
with no support. The ROM ends at Y=575 with bit $04. At X=1978+0/256 both
end at X=1977.5. The managed player first lands at Y=575, then the final
getter loses contact without lowering Y. The ROM ends at Y=576, unsupported.
This explains why comparing only the final contact flag misses half the cases.

For a local reproduction, log X fraction, Y, helper presence, owner mode,
+$2F and floor flags at the same boundaries. Test the half-pixel shift after
player integration and before terrain, preserving the later weather-owner visit.
The reordered C# control isolates the timing dependency on these vertical
falls. It does not establish an equivalent schedule for horizontal input,
walls, missed helper allocation, attacks or a full session. The measured
difference belongs to this X2 revision and host commit only.

## Regeneration

From `tools/parity`, `python -B native_x2_sponge_pipe.py --verify` checks
the committed record and report offline. Add `--rom` with
`XSHARP_TEST_ROM_X2` set to rerun the CPU and package sweep. Add
`--build "$XSHARP_TEST_X2_PIPE_BUILD"` to rerun the managed comparison.
Supply a trusted Release net9.0 test output directory for the pinned revision
with portable symbols. The control checks assembly/PDB identities and the
source hashes of eight documents, including the scheduler, helper and player.
Use `--rom --build "$XSHARP_TEST_X2_PIPE_BUILD" --write` to replace both
artifacts. Run `python -B -m unittest -v test_x2_sponge_pipe` for regression
and negative controls. No playable input, image or tile data is included.
