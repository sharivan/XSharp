# B61 · X2 Morgun, collision timing and visible layers

In [Stag Final Climb](../stag-final-climb-source.json), **none of the
six lethal contacts has a shared opaque pixel between Morgun and the
winning shot on that display**. The shot moves or changes its descriptor
before the weapon check. The picture still shows an earlier command.
By the next display Morgun is gone. The six contacts all pass the
integer rectangle test, including a horizontal tie at visit 1766.

## Weapon contacts

A visit numbered *t* ends at the low-WRAM sample with index *t*.
The last two columns count opaque in-bounds points in the two OBJ
assemblies before selecting their winners against other layers.
Morgun counts are on display *t*. Shot counts show *t* and *t+1*.
The two margins are summed half-extents minus absolute center separation
on X and Y. Zero is a hit. Pointers in the tables use bank `$06`.

| Visit | Marker | Body | Shot | X, Y margins | Morgun | Shot now → next |
|---:|---:|---|---|---|---:|---:|
| 467 | 71 | `$C805` | `$B5DA` | 2, 13 | 558 | 36 → 36 |
| 1329 | 87 | `$C823` | `$B688` | 17, 4 | 498 | 0 → 172 |
| 1542 | 86 | `$C823` | `$B68C` | 6, 31 | 518 | 804 → 836 |
| 1766 | 70 | `$C805` | `$B68C` | 0, 13 | 558 | 836 → 836 |
| 1921 | 79 | `$C823` | `$B68C` | 2, 20 | 498 | 804 → 836 |
| 2055 | 76 | `$C823` | `$B68C` | 28, 2 | 526 | 280 → 804 |

At 1766 the right-facing body has center X=2748 and radius 10.
The shot has center X=2714 and radius 24. Both meet at X=2738.
At 2055 the charge changes from `$B688` to `$B68C` without moving
its origin. The incoming body `$C823` leaves two pixels of vertical
margin. Substituting the outgoing tail would miss by 34. Across the six
hits, that substitution passes only at 1542. It is a geometric control.
The actual negative result suppresses tail publication in all six.

## Ignition and delay

The source column identifies the update whose tail the pipe sees.
Only at 721 does the actor precede the pipe in slot order. The shared
columns count actual opaque points common to both screen assemblies.
All four gas scans succeed. Replacing the tail with its source visit's
primary body misses at 261 and 421.

| Visit | Marker | Source | Tail | X, Y margins | Morgun / gas | Shared at t | Shared at t+2 |
|---:|---:|---:|---|---|---:|---:|---:|
| 261 | 87 | 260 | `$C850` | 11, 7 | 688 / 88 | 0 | 0 |
| 421 | 71 | 420 | `$C87D` | 16, 1 | 427 / 0 | 0 | 0 |
| 721 | 87 | 721 | `$C85F` | 23, 17 | 498 / 88 | 15 | 26 |
| 1310 | 87 | 1309 | `$C887` | 14, 4 | 522 / 0 | 0 | 1 |

At 421 the three gas cells begin at OAM Y=245 and do not reach a
visible row. At 1310 there is no gas submission in the displayed
command. On all four ignition visits the pipe still holds `$CDD8`.
It installs `$CDDD` on the next visit. None of the four displays at
*t+1* has visible gas pixels. The first fire command reaches *t+2*.

## Which layer wins

At 721, all 15 shared points take Morgun's color. At 723 the lower
slot still wins all 26 OBJ contests. The full image uses the background
at one of those points. The table gives a sample on each display with
overlap, physical slot / CGRAM index and the observed BGR555 colors.
The second sprite is gas at 721 and fire at 723 and 1312.

| Display | Morgun visible / shared | Point | Morgun | Pipe | OBJ only | BG only | Full |
|---:|---:|---|---|---|---|---|---|
| 721 | 15 / 15 | (64, 76) | 24 / `$EF` | 35 / `$F8` | `$18C6` | `$0882` | `$18C6` |
| 723 | 25 / 26 | (63, 64) | 24 / `$EF` | 33 / `$F5` | `$18C6` | `$67DB` | `$67DB` |
| 1312 | 1 / 1 | (86, 11) | 23 / `$EF` | 42 / `$F5` | `$18C6` | `$14E7` | `$18C6` |

Across 564 eligible displays, 5,363 matched cells yield
282,007 opaque Morgun points. 15 of the eligible displays
have no in-bounds ink. No other OBJ covers an opaque Morgun point.
Backgrounds cover 31,525, leaving 250,482 points
distinct from the BG-only view. As a diagnostic, project the two contact
rectangles at the command's world origin and count integer screen points
with both edges included. 176,644 lie in the primary body,
5,327 in the published tail and 103,368 in neither.
The first two counts can overlap. This compares geometry to art without
treating opaque pixels as a collision mask.

## Native path and host

The [actor probe](p04-stag-actors.md) supplies a replay from the
preceding low-memory sample and the [pipe study](p04-stag-vents.md)
sets out the four original ignitions. This experiment pairs them with
new display captures. In 684 calls reaching the weapon check,
the integer position changes 466 times and the pose changes
224 times. Replacing the incoming marker with the
outgoing one changes the primary descriptor 31 times.
Reversing that substitution for the tail lookup changes the candidate
43 times, including visits where publication is suppressed.

The [Morgun listing](../native-code/x2/x2-actor-morgun.md) uses
`$06:C7F7 + (marker & 15)`. The low nibble selects ten-byte records at
`$06:C805`. The high nibble selects five-byte records at `$06:C84B`.
Use the first four bytes as signed X and Y offsets then unsigned radii.
Mirror X with flag `$40`. The pointer at D+`$20` changes from the body
to the tail after a surviving contact, with D+`$3B` set to one.
The [pipe](../native-code/x2/x2-shared-02cb81.md) can consume this
pointer even when its own image is absent. Selected instructions below
use headerless offsets, DBR `$06`, M8/X8 and the current actor in D.

```text
ROM     SNES     Instruction        Role
013986  02:B986  JSR $BC62          Latch the incoming body.
01398B  02:B98B  JSR ($B9BC,X)      Advance movement and the script.
01398E  02:B98E  JSL $08D752        Check the player at the new position.
013992  02:B992  JSL $08D79A        Check weapons with the latched body.
013998  02:B998  BMI $02:B9AD       A negative result bypasses publication.
01399E  02:B99E  JSR $BC85          Select the outgoing tail.
0139A1  02:B9A1  JML $00D859        Enter the display path.
014B85  02:CB85  JSL $08D7D5        Scan candidates from the pipe slot.
014BA3  02:CBA3  STA $33            Queue ignition for the next visit.
```

At `79557df3a` the [host body latch](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/Morgun.cs#L76-L81)
and [two boxes](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/Morgun.cs#L112-L126) implement separate
incoming body and terrain descriptors. The
[buster comparison](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharpShared/Engine/Players/X2/X2BusterControl.cs#L118-L124)
includes equality, as required at 1766. The
[pipe](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/GasPipe.cs#L127-L150) queries the current
[tail](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/Morgun.cs#L359-L372) with fixed-point
[box edges](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharpShared/Math/Fixed/Geometry/Box.cs#L882-L899).
Check which slot has advanced at the time of that query, especially
at 421. The data does not establish a missed live host contact.
No Windows render or unrecorded player approach was tested.

## Reproduce

[The receipt](b61-morgun-display.json) contains counts, contact
margins, selected points and a digest of per-display observations.
[The observer](../../../tools/parity/linux_x2_morgun_display.py)
uses three muted Linux BizHawk 2.11 processes with Xvfb, Lua 5.4 and
the movie's BSNESv115+ core. All 652 sampled displays agree
on WRAM, VRAM, CGRAM, OAM, APURAM and the frame logs across all three
views. Display 0 is the initial state. Use command *t−1* on display *t*,
except that displays 254, 763, 768, 1323, 1328, 2041 repeat the
previous OAM. The marker, actor position and camera of the matched
command drive the projection. The observer checks all 128 OAM records,
the line budgets at the tested points, and isolated and composed RGB5.
The logs report Waterbox MemoryBlock / X11 BadMatch warnings by view
(background 1/2, normal 1/2, objects 1/2). All three processes completed the requested prefix.

Use Python 3.14 with Pillow. Set `XSHARP_TEST_ROM_X2` to the private
USA revision, `XSHARP_TEST_SCENE_DIR` to the existing [scene
directory](../../../tools/parity/linux_wram_reference.py) and
`XSHARP_TEST_X2_MORGUN` to the private captures. For a fresh directory
add `--capture --emulator /path/to/EmuHawk.exe --cx4 /path/to/firmware`.
Omit both path arguments for an offline check. Add `--write` to
regenerate the report.

```sh
python -B tools/parity/linux_x2_morgun_display.py --private "$XSHARP_TEST_X2_MORGUN" --scenes "$XSHARP_TEST_SCENE_DIR"
python -B tools/parity/test_x2_morgun_display.py -v
```
