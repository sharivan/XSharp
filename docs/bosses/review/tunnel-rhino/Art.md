# Tunnel Rhino OBJ art

Source is the supplied X3 USA image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Dollar signs mark hexadecimal
values. Pose numbers, script selectors and counts are decimal.

## Shared assembly

Event $55 at $06:E432 selects assembly $25 and graphics $1D. The factory
at $3F:EC48 creates projectile $26 with the parent's assembly and tile
offset. The atlas retains all 39 poses from $0D:9035 in assembly order,
with each origin measured from its own top-left corner. The unflipped
body and horizontal drill face left. The angled drills have separate
poses and $08:AD8F clears the horizontal flip bit.

The recipe groups are catalog selections. Animation timing comes from the
scripts at $3F:B8D8. Selectors 0–11 use body poses 0–25, 37 and 38.
Selectors 12–15 loop through poses 26–28, 29–31, 32–34 and 35–36,
respectively, at three updates per pose. The recipe hitbox is the first
rectangle at $06:EC87, centered at (0, −3) with half-extents (30, 26).
Drills use their own rectangles at $06:EFC2 and $06:EFB8.

## Stage uploads

Stage 07 load $0B at $08:8DAB and stage $0C load $0A at $08:906F begin
with `1D 00 10 3E 00 40`. The descriptor at $06:F7C3 points to $1E:C284.
The stream consumes $146F bytes and expands to $1800 bytes. The relative
word at $08:D803 selects $08:DA00, which contains
`40 60 FF 40 62 FF 40 64 FF 40 66 FF 40 68 FF 40 EA`.
With the stage offset $1000, six consecutive $400-byte transfers fill
VRAM words $7000–$7BFF. This places all 192 tiles at OBJ indices 0–191
without a tile bias or per-pose transfers.

## Colors

Palette $003E selects $86:8419 through $86:81BE. Its length is 16 words
and its data starts at $8C:E628. All parts select relative row zero.
Color zero is transparent. The source PNG uses the initial colors for
every pose.

* $3F:E681–E693 copies $0480–$049F to $04A0–$04BF before entry.
  $3F:E6AF initializes +$11 and +$38 to $29. At $3F:EC61 the factory
  combines the two fields and adds two, selecting the copied row for
  the drills. This preserves their colors while the body cycles.
* $3F:E707 saves the body colors at $7F:CAC0. Each call to $13:F7D6
  moves color 15 to slot 1 and shifts colors 1–14 up one slot.
  $13:F7FC calls $02:E016 with X = $0180 and count 16. Each differing
  five-bit channel advances one step toward the saved value. Carry clears
  when all words already match at the start of the pass.

## Regeneration and checks

Run from this directory with fresh packet and output directories.

```text
EnemyExtractor --rom <supplied-X3> --ids 55 --all-palettes --output <packets>
EnemyExtractor --rom <supplied-X3> --packets <packets> --recipe runtime-art.json --output <output>
```

With `XSHARP_TEST_ROM_X3` set, `X3DynamicSpriteTilesTests` regenerates
the PNG and JSON and compares them to the embedded resources. An
independent decode found 165 distinct body indices and 32 drill indices.
They share 96, 97, 112, 113 and 159. For each pose in assembly order,
append its distinct tiles in ascending index order, 64 unpacked color
indices per tile. The 129,856 bytes have SHA-256
`03E8E115370314F4545CBB952573DB93A7B00E62A7FB39C02531B0B7CD29DBA7`.
These checks cover static composition. Live sprite priority and display
timing remain unverified.
