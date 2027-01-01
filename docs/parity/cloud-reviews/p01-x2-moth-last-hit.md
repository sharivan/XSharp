# P01 · Last draw of the hanging Reploid

Neons 438 and 443 failed in the extended video test after the walking
layers were corrected. A separate window failed at 531. Each difference
was confined to the actor. The shared enemy flash selected OBJ palette
zero, while the OAM entries for the last draw still carried $2B.

| Display | Slot | Descriptor | Weapon | Original HP byte | Pixels |
| --- | --- | --- | --- | --- | ---: |
| 438 | $0D58 | $C2E0 | $10D8, $B688 | $80 | 536 |
| 443 | $0D58 | $C2FE | $10D8, $B68C | $80 | 508 |
| 531 | $0D58 | $C2E0 | $1158, $BA51 | $80 | 533 |

The $01:C2A5 call to $08:D79A sets the hit bit at +$27. The low seven
bits are zero on depletion. Probes in test_x2_charged_reploid_clock
and native_x2_neons_impact retain +$11 at $2B. The paired OAM and RGB
checks confirm the final palette. Only a depleted support or released
body cancels the single-hit flash. The delayed unlink, HP transition,
weapon processing and explosion remain on their own updates.

Run X2ImportedScanoutTests with the same [paired recordings](p01-x2-moth-submissions.md).
All 1,577 changed pixels match in each configuration. No other display
changed in Neons or Burner. The banked Neons windows now cover 1–443
and 483–540. Totals are 791/917 with banks and 725/917 without.
The 30 Python tests for charged contact, Neons, burst, entrance work,
Burner and native Hanged Reploid passed.

## Next check

At Neons 444 inspect slot $1838, sheet $08. X2EnemyExplosion centers
the common 38 by 48 crops. On images 05 and 06 the native masks have
208 and 812 opaque pixels. Their upper edges sit 13 pixels above the
current crops. Compare every later mask separately before changing
the pivots. The later smoke silhouettes differ as well. Keep the
existing [queue order](p01-x2-moth-submissions.md) and the arm overlap.
The separate window first differs at 541. Burner still differs at 403.

At 541 the 64 differing pixels are in the player area, image $2A,
with attributes $62. Image $2B has two extra outline pixels at 546
and one at 568. Check each equipment assembly independently before
changing any crop. At Burner 403 the low RAM record $0DD8 has actor
$4A, HP $80, attributes $2F. Its 319 differences overlap the shield.
Check the shield's own handler and the nonlethal branch before
extrapolating the Reploid rule.

The clean Release run passed 176 tests, including X1 dash, X2 walk,
armor, draw order and both bank configurations, Slope Jumps links,
and X3 Frost Shield task admission and clock evidence.
All three paired X2 videos passed the pinned checks. Each run
reported the known Waterbox hash warning and two X11 BadMatch messages.
Only partial display coverage is claimed.
