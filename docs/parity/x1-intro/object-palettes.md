# X1 Intro object palette selection

The Intro enables RGB555 subtraction on objects in palettes 4 through 7.
Palettes 0 through 3 bypass it. This is independent of the master
brightness register. The actor property `Sprite.OriginalObjectPalette`
identifies an OAM bank for composition. It neither selects an atlas
nor replaces the source colors.

## Evidence

Use the USA Rev 1 low-WRAM captures for the seven Intro movies described
in [the Intro report](README.md). Include each initial sample. While the
controller at `$1D08` is active and `$CA = $BD`, scan these half-open
ranges using the indicated byte strides.

| Pool | Start | End | Stride |
| --- | --- | --- | --- |
| Enemies | $0E68 | $1228 | 64 |
| Enemy projectiles | $1428 | $1628 | 64 |
| Large effects | $1628 | $1928 | 48 |
| Small effects | $1928 | $1D08 | 32 |

Require an occupied record at +$00 and a nonzero phase at +$01. An
allocation before its first controller pass can still have stale attributes.
Group the records by pool, kind (+$0A), assembly (+$16) and palette
`(record[0x11] >> 1) & 7`. Keep offscreen and invisible instances.
The counts below are actor samples, including boundary repeats and held
updates. They are not counts of distinct enemies or rendered pixels.

| Actor | Pool and ID | Assembly | Normal palette (samples) | Palette 0 samples |
| --- | --- | --- | --- | --- |
| Spiky | Enemy $15 | $22 | 4 (120) | 0 |
| Gun Volt, object bank 1 | Enemy $29 | $32 | 5 (52) | 12 |
| Gun Volt, object bank 3 | Enemy $29 | $32 | 4 (127) | 34 |
| Crusher body | Enemy $0F | $20 | 5 (901) | 1 |
| Crusher head | Projectile $09 | $20 | 5 (895) | 11 |
| Crusher parts | Small $10, $11, $12 | $20 | 5 (46, 1,820, 5,844) | 0 |
| Ball De Voux | Enemy $27 | $31 | 5 (30) | 1 |
| Bomb Been | Enemy $19 | $24 | 6 (234) | 1 |
| Bomb, falling or planted | Projectile $0B | $24 | 6 (39, 162) | 0 |
| Bomb blast | Projectile $0B | $25 | 2 (84) | 0 |
| Jamminger | Enemy $36 | $59 | 5 (633) | 1 |
| Passing vehicles, standard, compact, damaged | Small $21 | $3A, $3B, $3C | 5 (110), 6 (221), 7 (77) | 0 |
| Falling road | Large $09 | $37 | 7 (1,941) | 0 |
| Road fragments | Small $23 | $37 | 7 (3,880) | 0 |
| Road impact smoke | Small $22 | $17 | 2 (482) | 0 |
| Road Attacker wheels and upper body | Enemy $11, $12 | $1F | 4 (2,447 each) | 28 each |
| Road Attacker projectile | Projectile $0A | $21 | 0 | 612 |
| Road Attacker debris | Small $0F | $1F | 4 (2,983) | 0 |
| Carrier clamp | Enemy $1B | $29 | 5 (338) | 0 |
| Carrier passenger | Enemy $32 | $52 | 4 (777) | 2 |

## Source and interpretation

* `$82:827D` selects the assembly and reads object attributes from
  `$7F8300,X`. Gun Volt calls it at `$82:DA34`, saves the palette bits
  in +$33 and restores them at `$82:D9EF` before the damage pass. The
  engine checks the active object resource selector corresponding to
  `$1F08`. The captures only cover selectors 1 and 3 with this enemy.
  Other groups remain unassigned. No recording establishes behavior
  across a live change from one of those banks to the other.
* `$82:F554` uses the model bits independently of the traffic lane.
  `$86:DE9B` selects the graphics resource and the assembly is $3A
  plus the model index.
* `$82:8C62` sets up the bomb as a Bomb Been object, then restores
  its projectile ID. The wall branch changes horizontal reflection.
  At `$82:8D72` the blast selects assembly $25 and rewrites the
  palette bits of +$11 to $04 (palette 2). The recordings cover
  phases 2, 4 and 8. The wall fuse follows the same palette rule
  by code inspection.
* At `$81:DCE0` the upper body copies +$11 from the wheels. The
  Road Attacker projectile at `$82:8C2F` clears the low nibble and
  uses palette 0 even without taking damage. Enemy flashes use the
  engine's `flashingPalette` while the normal palette is saved.

## Scope

`XSharp.Tests/X1IntroObjectPaletteTests.cs` exercises the production
properties, flash transitions, vehicle models, object bank changes and
the switch to blast graphics. The shared actors only report these
assignments in the X1 Intro. The falling road and its fragments use
foreground map cells in XSharp and therefore render with the active
foreground layout palette. Smoke is a separate animation.

These checks do not establish individual OAM tile overrides, the
appearance of placeholder art, the timing of every flash, or full pixel
agreement. The traffic still uses the existing chassis frames. The
dialogue and password screens do not use the highway color settings.
