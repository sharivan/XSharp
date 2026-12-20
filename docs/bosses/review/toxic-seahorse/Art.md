# Toxic Seahorse pose uploads

The supplied X3 USA source has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
All addresses, resource IDs and lengths below are hexadecimal unless marked otherwise.

## Regeneration

Run the two invocations against the same supplied source. Use fresh packet and output directories.

```text
EnemyExtractor --rom <supplied-X3> --ids 57 --all-palettes --output <packets>
EnemyExtractor --rom <supplied-X3> --packets <packets> --recipe runtime-art.json --output <output>
```

The intermediate packet knows the static bias only. Its missing tile warning
for assembly $92 describes the initial static sheet. The contextual recipe
rebuilds every pose with its own uploads, checking referenced subtiles
before composing the atlas. It rejects requests that depend on unreviewed
retained VRAM, additional palette rows or indirect $7F sources.

## Static object transfers

* Event $57 at $06:E43C uses assembly $92, graphics $99. Stage 04 load
  $0B at $08:8BA9 and stage 12 (decimal) load $07 at $08:905A both supply
  the same record `99 00 10 82 01 40`. The extra $19 resource in stage 04
  starts at $7F00. The body and its projectiles never touch that resource.
* $00:B730 takes the descriptor at $06:F732 + 5 × $99 = $06:FA2F.
  Decoding $167C bytes at $28:9372 ends exactly at $28:A9EE. It yields
  $1A00 bytes, or 208 decimal 4bpp tiles. $00:B2DB resolves $08:D7C9
  plus the word at $08:D8FB to $08:DCA6. The 20-byte list is
  `40 62 FF 40 64 FF 40 66 FF 40 68 FF 40 6A FF 40 6C FF 20 EE`.
  Lengths count 16 bytes. FF splits batches and destination bit 7 ends the list.
  With destination base $1000, static transfers occupy VRAM words $7200–$7EFF,
  OBJ tile indices $20–$EF. Assembly $93 uses only these tiles.
* Palette $0182 resolves through $86:86F7 to $8C:EF08. Every body and
  projectile part selects row zero. The engine handles the liquid transition
  separately from the initial atlas palette.

## Dynamic transfers

$13:E56B sets +$31 to $F34E. Entry and combat dispatch to $04:BCA2 at
$13:E5A2 and $13:E6C4, after $04:B94A updates the image index. The helper
loads data bank $05, clears bit 7 of +$17 and reads the relative word at
$05:F34E + 2 × pose. $02:E1A7 clears +$10. The corresponding $7F:8000
base is zero and neither stage binds graphics ID zero. The low object
offset byte at +$18 is zero for $1000. Each nonempty list consists of
six-byte records with a length in 16-byte units, a direct source address,
and a VRAM word destination. Bit 15 ends the list. The two transfers
target $7000 and $7100. They provide the first 32 decimal tiles.

| Relative offset | First raw source | Bytes | Poses (decimal) |
| --- | --- | --- | --- |
| $54 | $2F:DC80 | $400 | 0–5, 8, 36–41 |
| $60 | $2F:E080 | $400 | 9–14 |
| $6C | $2F:E480 | $400 | 7, 15, 16 |
| $78 | $2F:E880 | $3C0 | 6, 17–19 |
| $84 | $3B:DF00 | $400 | 27, 31 |
| $90 | $3B:E300 | $400 | 32 |
| $9C | No transfer | 0 | 20–26, 28–30, 33–35 |

The short upload supplies tiles 0–29 decimal. None of its poses requests
tile 30 or 31. The 13 poses with no upload use only static data. Across
42 body poses, 214 distinct indices are read. The ten projectile frames
read the complementary 26. All indices 0–239 are accounted for.

## Reproducible checks

Set `XSHARP_TEST_ROM_X3` for the source-backed test in
`X3DynamicSpriteTilesTests`. A separate static extraction computed the
SHA-256 of the 107,136 bytes obtained by visiting body poses in order,
appending the 64 unpacked color indices of each distinct referenced tile
in ascending order per pose. The expected digest is
`295DEAAC7B0B5C71F355F881C0A59DEA61A02CE87E7649CD3FB45DE90A7979F1`.
This checks the tile sources independently of PNG encoding, rendering
priority or live PPU timing. The latter two still need separate checks.
