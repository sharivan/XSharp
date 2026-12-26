# X2 static water and wall-slide dust

[Terrain](../native-code/x2/x2-shared-08d0f1.md) ·
[Particle](../native-code/x2/x2-shared-08c182.md) ·
[CPU fixture](../../../tools/parity/test_x2_bank08_slide_water.py) ·
[.NET fixture](../../../tools/parity/native_wall_water.py) ·
[Input hashes and differences](comparison.json)

Hold the direction toward a wall while falling. The first visit starts
with zero velocity at X=136 and the indicated integer Y. The 16-pixel
surface tile starts at (128,192). Both sides request a slide on visit 3.
Pairs show X2 USA / historical .NET. The speed column uses 1/256 pixels
per update, positive down. A dash in a data column means no event in
13 visits.

| Wall | Start Y | First wet visit | Dust origin | Seed on 11 | Speed on 12 | First different field |
| --- | ---: | --- | --- | --- | --- | --- |
| Left | 160 | — / — | (122,173) / (122,173) | 39965 / 39965 | 512 / 512 | — |
| Left | 167 | 12 / — | (122,180) / (122,180) | 39965 / 39965 | 512 / 512 | wet at 12 |
| Left | 168 | 12 / — | (122,181) / (122,181) | 39965 / 39965 | 512 / 512 | wet at 12 |
| Left | 169 | 3 / — | — / (122,182) | 35201 / 39965 | 256 / 512 | wet at 3 |
| Left | 170 | 1 / — | — / (122,183) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Left | 171 | 1 / 13 | — / (122,184) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Left | 172 | 1 / 13 | — / (122,185) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Left | 173 | 1 / 12 | — / (122,186) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Left | 174 | 1 / 12 | — / (122,187) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Left | 175 | 1 / 3 | — / — | 35201 / 35201 | 256 / 256 | wet at 1 |
| Left | 176 | 1 / 1 | — / — | 35201 / 35201 | 256 / 256 | y at 1 |
| Right | 160 | — / — | (151,173) / (151,173) | 39965 / 39965 | 512 / 512 | — |
| Right | 167 | 12 / — | (151,180) / (151,180) | 39965 / 39965 | 512 / 512 | wet at 12 |
| Right | 168 | 12 / — | (151,181) / (151,181) | 39965 / 39965 | 512 / 512 | wet at 12 |
| Right | 169 | 3 / — | — / (151,182) | 35201 / 39965 | 256 / 512 | wet at 3 |
| Right | 170 | 1 / — | — / (151,183) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Right | 171 | 1 / 13 | — / (151,184) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Right | 172 | 1 / 13 | — / (151,185) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Right | 173 | 1 / 12 | — / (151,186) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Right | 174 | 1 / 12 | — / (151,187) | 35201 / 39965 | 256 / 512 | wet at 1 |
| Right | 175 | 1 / 3 | — / — | 35201 / 35201 | 256 / 256 | wet at 1 |
| Right | 176 | 1 / 1 | — / — | 35201 / 35201 | 256 / 256 | y at 1 |

## What changes first

At Y=169 both sides reach Y=170.5 on visit 3. The CPU's late terrain
pass samples the surface at integer 170+22 and sets bit 0 of $0A48.
The managed player's Underwater remains false. Position, requested
position, velocity and slide activity still agree through visit 11.

The CPU reaches $08:C171 after the eighth slide hold decrement on
visit 11. The retained wet bit prevents both slot allocation and the
random draw. With the same logical counter 128, the managed controller
requests dust at (122,182) or (151,182) and changes seed 35201 to 39965.
The discrepancy occurs at starting Y=169..174 on both sides. At Y=175
both suppress dust despite different first wet visits.

The wet terrain path also writes $FF00 to $0A39, the saved wall speed
at player offset +$61. At Y=169 the first descent on visit 12 uses one
pixel in the ROM and two in the C# run. At Y=168 both emit on 11 and
descend two pixels on 12. The CPU's surface contact on 12 changes the
next descent to one pixel. Both Y=160 controls agree on every compared
field. The starts at Y=176 already overlap water on the first visit.
The supplied CPU state begins dry, so this last pair is sensitive to
initialization.

## Scope and reproduction

- The test wall is a solid column at X=112 or 144, from Y=112 through
  255. Static water fills X=128..143 from Y=192 through 255, with class
  $0E on top and $0D below. The player has the X2 movement profile and
  no armor. Dynamic water is absent.
- [CPU visits](native.csv) enter $00:CE73 with $09CC=117, a falling
  player, shape $A153, no prior water mark and no active objects.
  $00:CF12 records the requested coordinates before the terrain pass.
  The static water flag after that pass is wet. The column oldWet
  records what the action could test earlier in the same visit.
  The tests also repeat the 168/169 boundary on the unmodified stage
  03 and 10 foregrounds using translated starts. Those are CPU
  controls outside this table.
- [Managed visits](managed.csv) drive the historical player through
  input, animation and physics. X2WallSlideDustControl.Step receives
  the resulting slide state, Underwater, requested position and wall
  side. Count the first update as 118 and assume a free small slot.
  The test calls the controller directly. It checks emission requests
  and their RNG cost, excluding live entity allocation and rendering.
  Sampling ends before the host's separate age-11 generic slide effect.
- Managed columns are `t x y vx vy slide wet requestedX requestedY rng dustX dustY facing playerState`. Positions and velocities
  use 1/256 pixels. Particle coordinates are integer pixels on the
  birth visit only. Facing is 1 for a right-facing particle. The raw
  state IDs are shown separately from the normalized slide flag.
  Controller and terrain timing under full scene load remain open.

Run `python -B tools/parity/native_wall_water.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` to measure the .NET 9
player again. Add `--write` to refresh the recording.
