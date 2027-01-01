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
Hash the palette indices in row-major order from (−24,−24) inclusive
to (24,24) exclusive, with zero for transparency. The Neons checks
for 03 and 04 give the same hashes at (128,119) and (128,151).
`X2WalkArmorTests` covers all nine planes without private files.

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
