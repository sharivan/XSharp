# X1 sprite order in the highway pair

This is the X1 control for [ENG-20261229-07](engine-feedback.md#eng-20261229-07).
The two owners are the Road Attacker wheels ($11) and upper shell ($12).
Both can cover the same opaque point. A second pair also exercises a
different selector combination at the same tile priority.

Use the USA 1.0 image with SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`.
The source comparison uses `ca446c283199bf107b5a92f8aff9a1259dec39bd`.
The later [3f3fef83](https://github.com/sharivan/XSharp/tree/3f3fef833eb16608a5de4328ce9b15c9f12f8373)
became available after this run. A compiled replay of that revision
remains separate.
The original [two-slot import](../../../XSharp.Tests/RoadAttackerPairImportTests.cs)
translates a stopped vehicle from a historical USA Rev 1 boundary into
the small test world. This control reads that fixture at the named Git
revision in memory, including the original fractions and countdown.
All subsequent CPU visits use USA 1.0. The [Rev 1 movie observations](../x1-intro/road-chassis.md)
remain separate.

## Two independent order decisions

Follow the [origin gate and writer](../native-code/x1/x1-service-8280b4.md)
and [assembly lookup](../native-code/x1/x1-service-819588.md). The byte at
`+$12` chooses a pointer list. The accepted low OAM index determines which
opaque OBJ wins a conflict. Only then do the priority bits at `+$11`
place this OBJ relative to backgrounds. This assumes OAM starts at zero
without priority rotation. The display control verifies that condition.

| Front to back | Source | Selector |
|---:|---|---|
| 0 | `$E7` at `$0920` | `$0A` or bit 7 set |
| 1 | `$E8` at `$0960` | `$00` |
| 2 | `$E9` at `$09A0` | `$02` |
| 3 | fixed records | `$0C38`, `$0C58`, `$0C78`, `$0BA8` in that order |
| 4 | `$EA` at `$09E0` | `$04` |
| 5 | `$EB` at `$0A20` | `$06` |
| 6 | `$EC` at `$0A60` | `$08` |

The ordinary scan starts at `$80:D500`. Both controllers tail into
`$82:80B4`. The writer at `$80:D585` reads live fields through the
stored pointers. Its `$80:D6BD` entry still has the owner in X. The
test records X there and links accepted part numbers to the
`$80:D745` attribute store. The entry at `$80:D780` checks transformed
part anchors. The corresponding Rev 1 address is `$80:D76A`.

## Publication

The first 16 entries are reserved for the gauge in this setup.
The CPU fills the low records and two high bits per item, including
partial last groups. The next ordinary NMI at `$80:8168` advances
`$0B9E` and calls `$80:83D9` before sampling inputs. With both
`$0B9D` and `$0BA0` clear, `$80:8404` calls `$80:81E3`.
The first request copies 544 bytes from `$00:0700` to the OAM port
with `$2102` and `$2103` both zero. Either pending flag skips the
transfer for that NMI. This distinguishes a change to the submission
buffer from the first display that can use it.

## What the controller selects

Two controlled right-edge camera steps claim stage 00 events 81 and
82. The test admits marker 81, walks the regular pool three times,
then repeats for 82. The [chassis](../native-code/x1/x1-actor-11.md)
executes the peer scan at `$81:D5F1`. With no peer it chooses 6
at `$81:D60F`. When the other chassis already has 6 it chooses 2 at
`$81:D60B`. The [shell](../native-code/x1/x1-actor-12.md) receives
that byte minus two at `$81:D6A3`. The chassis submits at
`$81:D5BC`. The shell copies the attributes at `$81:DCD0` and
submits at `$81:DD09`.

| First visit after claim | Ordered OAM owners starting at 16 | Counts in that order |
|---|---|---|
| 81 | 81 shell, 81 wheels | 5, 1 |
| 82 | 82 shell, 82 wheels, 81 shell, 81 wheels | 6, 2, 25, 9 |

The right edge clips individual parts here. In a second run the test
reserves the two low slots during the first claim and releases them
before the second. The high pair at `$0EE8/$0F28` now precedes the
low one at `$0E68/$0EA8` in creation time. Its physical scan position
is later. **Event 82 still goes in front** in both runs. The camera
steps and reservations are controlled. These admissions establish
the selector rule without assuming the two cars actually overlap.

The separate queue test interleaves six selectors and the two high-bit
aliases around the four fixed records, with identical geometry.
It checks all 108 accepted parts in the remaining 112 places.
A 33rd pointer in one group keeps visibility `$81` but never joins the
32 stored pointers. At 128 entries the thirteenth nine-part record
keeps its first four pieces. The writer discards two return addresses
at `$80:D77B` and `$80:D77C`. The capacity control stops before
`$80:D5F4` and verifies the restored hardware stack, bank and flags.

## Opaque overlap and map priority

The stopped control restores stage 00 foreground coordinates under
the recorded pair and subtracts camera (6912,256). The managed world
uses the same screen coordinates with camera (0,0). This preserves
the wheel origin (67.25,179.9375), shell origin (67,179) and road
surface at screen Y=192. An empty terrain fixture would already change
the integer Y on visit 2.

The CPU checks group `$1F`, [object load set](../native-object-programs/x1.md)
00/07, resource `$1D` and its actual transfer destinations. It runs
the staging worker and samples palette 4 using the OAM tile numbers,
page, sizes and flips. An independent [assembly projection](../../../tools/parity/native_obj_order.py)
checks each accepted piece and the packed high bits. At the decisive
points the two implementations also agree on the first opaque entry
and color. Every individual owner's opaque coordinates and RGB555
values agree with the local project reference. The tests use OAM
coordinates before any display-specific row offset.

For both headings the scan submits **wheels then shell**. Both have
OBJ priority 2. Selectors 6 and 4 put the shell at OAM 16–25 and
the wheels at 26–34. Wheel image 14 and shell image 3 cover 953
distinct points on the import visit. Changing the shell to image 2
on the next visit reduces this to 939. Both images share 130 opaque
points with the wheels. Drawing wheels over the shell changes 75
colors in each case. The first is (41,175) facing right or (92,175)
facing left, won by the shell at 22 over the wheels at 31.

A tie control gives both owners selector 6 and reverses the gate
calls. The first pointer wins in both orders. At (41,175), with
wheels on OBJ0 and shell on OBJ3, the first opaque wheels pixel
still excludes the shell. With an opaque low BG1 pixel, BG1 then
wins. Submitting the shell first makes OBJ3 win. High BG3 wins
either way in BGMODE `$09`. This is a conditional priority check
across all 108 combinations in that mode. Each of three backgrounds
can be absent, opaque low or opaque high for each of four OBJ
priorities. The test does not assign those pixels to the highway itself.

At relative X=-32 both origins pass. Seventeen parts clip and two
remain. At -33 neither origin passes. On re-entry all 19 pieces
return and the shell animation has advanced. The normal writer
hides every obsolete trailing entry. The grounded pair retains both
owners on visit 28 when HP falls to zero and both phases change to
8. Later defeat fragments are outside this window.

## First managed difference

A controlled second stopped pair is offset 16 pixels to the right
and faces the other way. The import uses `$0EE8/$0F28` for the low
pair and `$0F68/$0FA8` for the high pair. The selector assignments
come from the two admission orders above. Both pairs now overlap
within the scanline budgets. In the initial overlap up to 24
sprites or 30 eight-pixel tiles share one line, below 32 and 34. This is a test of the importer and
renderer, separate from the distant highway placements.

At the named revision, `Sprite.ObjectDrawGroup` agrees with the
queue mapping, including the tested negative selectors.
`RoadAttackerMotion.ImportStopped` restores heading and animation.
Neither the wheel nor shell reports a `ReleasedQueue`. The
`GetSpawnPriority` helper and actual `DrawWorldActors(0)` calls
therefore retain the enrollment order. A hidden player already on
the layer marks the insertion point. All tested parts append after
that marker, including the first pair that the CPU would place
behind X. No player pixels are tested.

A single import visits slots low to high. With selectors 6/4 on
the low pair the resulting paint order is correct. With **2/0 on
the low pair**, the native writer promotes it ahead of the other
pair. The managed import still paints the high pair last. The
first differing visit is the import itself. Restoring the high pair
first in a separate call, then admitting the low pair with the same
final records, recovers the native paint order.

| Low pair faces | Visit | Shell image | Different opaque colors | First point | Native OAM winner over other |
|---|---:|---:|---:|---|---|
| Right | 0 | 3 | 360 | 67,175 | 16 over 38 |
| Right | 1 | 2 | 362 | 68,174 | 16 over 37 |
| Left | 0 | 3 | 414 | 55,173 | 18 over 41 |
| Left | 1 | 2 | 408 | 56,174 | 18 over 41 |

The comparison covers eight setups from import through four actor
visits. All 140 pose, bounds and mirror commands match as multisets.
Ten of 40 ordered visits differ, all in the simultaneous import
with the low pair in front. The color counts above use the original
palette and the two measured paint orders. The local managed probe
uses distinct blank texture handles to identify submitted frames.
No live Windows picture, backdrop, player occlusion, palette upload,
raster timing or gameplay occurrence of the forced overlap is claimed.

## Reproduction

Use Python 3.14, the approved `XSHARP_TEST_ROM_X1` and a local Git
object for the comparison revision. The optional managed run needs
a [local .NET 9 build](../native-field-controls/README.md) at that
revision, including X1 enemies, tests and portable PDBs. Set
`XSHARP_TEST_CA_BUILD` to its output directory. The control
authenticates source checksums, assembly identities and the embedded
Road Attacker resources before using the fixture.

```sh
python -B tools/parity/test_x1_oam_order.py
python -B tools/parity/test_x1_oam_managed.py --replay
```
