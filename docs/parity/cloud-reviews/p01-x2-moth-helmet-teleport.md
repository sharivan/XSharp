# X2 helmet during teleport

The first Neons difference after [stage presentation](p01-x2-moth-stage-presentation.md)
was the materializing player at 252. The engine kept the bare teleport's
expansion while drawing the X2 helmet. The runtime script, position and
armor followers already selected the right images.

The component directory at $0D:8000 distinguishes the two presentations.
For images $3E through $42 group $00 uses 7, 14, 14, 21 and 27 pieces.
Group $18 retains eight. In $40–42 tile $12 moves one row up from
(+5, −7) to (+5, −8). Groups $5D, $5E and $5F keep the same components.
The source test compares each multiset, allowing the native lists to
reorder components.

The packaged renderer reuses the terminal helmet cut and prepares the
raised tile once from the installed atlas. It selects the same cuts when
departing through the reversed image sequence. A new test exercises both
directions with the helmet alone and all four X2 parts. Bare and mixed
sets keep their existing renderer. This rule uses the live image and
equipment independently of the optional stage admission clock.

| Display | Neons before | Neons after | Burner before | Burner after |
| --- | ---: | ---: | ---: | ---: |
| 252 | 356 | 0 | 477 | 121 |
| 253 | 251 | 0 | 372 | 121 |
| 254 | 140 | 0 | 261 | 121 |
| 255 | 68 | 0 | 189 | 121 |

Counts are differing RGB24 pixels. The residual in Burner lies entirely
in its weapon meter. These four displays were the only changed stage
hashes in each replay. Slope Jumps 1–568 and Gator Capsule 1–512 retained
their prior outputs. Neons now matches through 260. Three pixels differ
at 261. The separate projectile difference at 485 remains open.
