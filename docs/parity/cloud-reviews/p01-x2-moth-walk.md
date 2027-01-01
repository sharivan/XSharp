# P01 · X2 walking layers

The first banked mismatch at Neons 316 also occurred at Burner 315.
The player selected Walking image 03 from the script at $2F:A4F7.
Image 04 followed at Neons 367 and Burner 316. For both poses the
three assemblies match consecutive OAM entries. The actor position
and the two camera words come from the preceding low RAM sample.

| Image | Helmet $18 | Arms $5D | Legs $5F | Opaque pixels by layer |
| --- | --- | --- | --- | --- |
| 03 | $0D:F355 | $10:A657 | $10:AFD9 | 397, 83, 133 |
| 04 | $0D:F36E | $10:A660 | $10:AFDE | 425, 52, 163 |
| 05 | $0D:F383 | $10:A669 | $10:AFE7 | 516, 79, 199 |

To reproduce, run the paired Neons and Burner captures described in
[the video notes](../x2-moth-interrupt-boundary.md). For each display D
pass the D-th OAM, VRAM and CGRAM blocks to
`extract_player_armor_pose_map.native_pixels` for each sheet separately.
Use the right-facing attributes $62, zero tile offset, CPU D−1, PPU D
and player origin (128,119) for Burner 315–318. Image 05 uses 318.
Hash the palette indices in row-major order from (−32,−32) inclusive
to (32,32) exclusive, with zero for transparency. The Neons checks
for 03 and 04 give the same hashes at (128,119) and (128,151).
`X2MotionArmorTests` covers all nine planes without private files.

The first helmet outline was missing three pixels. Three boot pixels
obscured the base, two of them indistinguishable in the composite.
The next arm overlay needed a one-pixel pivot correction to the right.
The engine applies these changes to X2 layers at precache time.

| Run | With player banks | Without player banks | Corrected pixels per configuration |
| --- | --- | --- | --- |
| Neons | 770 → 788 of 917 | 704 → 722 | 367 |
| Burner | 628 → 634 of 797 | 509 → 515 | 198 |

All changed pixels match the original and all previous exact displays
remain exact. Burner 559–561 still differ outside the corrected pixels.
`X2ImportedScanoutTests` covers the continuous banked prefixes through
437 and 402. The next differences are the impact colors at Neons 438
and Burner 403. These are partial video checks, separate from the CPU
clock and from full movie verification.

## Wall poses

The same test now checks the three layers of each of these poses as well.
Use the Neons capture with the same hash procedure and the attributes
below. Counts are opaque indices before composition, ordered by sheet
$18, $5D, $5F. Capture display D uses CPU D−1 and PPU D.

| D | Image | Animation and cell | Pivot | Attributes | Assembly pointers | Counts |
|---|---|---|---|---|---|---|
| 541 | $2A | WallJumping 0 | 128,120 | $62 | $0D:F870, $10:A87E, $10:B282 | 593,113,212 |
| 546 | $2B | WallJumping 3 | 128,115 | $62 | $0D:F89D, $10:A88B, $10:B28B | 522,109,171 |
| 590 | $28 | WallSliding 5 | 128,96 | $22 | $0D:F822, $10:A864, $10:B26C | 564,115,186 |

The first kick needs the lower boot one pixel farther right and down.
Tile $0E starts at (0,7) behind $0D, including the last row.
The slide needs three pixels on the helmet edge. These fixes apply
to X2 during precaching and leave the player's movement unchanged.
