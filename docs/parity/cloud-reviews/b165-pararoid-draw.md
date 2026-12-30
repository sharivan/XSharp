# B165 · How the seven Pararoid pieces enter XSharp's actor list

**The center covers the near arm in the isolated host.** With native
slot order, that arm can cover the center. The far arm stays behind
both on this host path. Test the two arms independently, and check
which part the field image identifies before changing their order.

## A comparison in a common direction

Read both columns from front to back. The CPU visits the
[seven entries of list `$07C0`](b164-pararoid-stacking.md#which-arm-is-on-which-side-of-the-center-in-the-command)
in increasing slot order. At an opaque overlap, the first retained
OBJ pixel wins among sprites. In the host,
[DrawWorldActors](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/SnesColorComposition.cs#L153-L167)
visits the actor list in increasing index order. With ordinary opaque
drawing the *last* sprite covers those already drawn.

| Rank | Native slot, ID/subtype | Host part, list index | Host controller priority |
| ---: | --- | --- | ---: |
| 1 | `$0D98` 15/00 upper guard | 15/02 side, 6 | 0 |
| 2 | `$0DD8` 15/02 side | 15/04 opposite side, 5 | 0 |
| 3 | `$0E18` 15/06 near arm | 14/04 center, 4 | 0 |
| 4 | `$0E58` 14/04 center | 15/00 upper guard, 3 | 1 |
| 5 | `$0E98` 15/04 opposite side | 15/06 near arm, 2 | 1 |
| 6 | `$0ED8` 15/08 far arm | 15/08 far arm, 1 | 1 |
| 7 | `$0F18` 15/0A feet | 15/0A feet, 0 | 1 |

Six of the 21 pairwise relationships change. Four of those
relationships can be tested at pixels with different colors in
the opening or walk. In particular, on the primary continuation
the first distinguishable near-arm win over the center occurs at
+605. The first visible far-arm point at +607 is a different test.
In the first pose neither direction changes the order of the seven.

## Seven opaque controls

The [paired BizHawk check](b164-pararoid-display.md) verifies
these coordinates against both the composite and isolated OBJ
images. Holding the native geometry and fetch fixed, the host
order changes the near arm versus center result at four points
on the primary route and 257 on the alternate one. Count the
lateral plate separately from the rear arm in the +727 check.

The coordinates below are screen pixels. Start after the 568 inputs
of [Slope Jumps](b94-moth-approach.md). Follow the [fight](b96-moth-finish.md)
or, after +425, hold Right with Jump on +509 through +531 inclusive.
Each row pairs the command on +`n` with the picture on input
`568 + n + 1`. These are control clocks, unrelated to any timestamp
in R13. The native column lists every opaque OBJ at that pixel, in
OAM order. All have priority 2 and the native winner is visible
with backgrounds on. The last column changes only the order of
the seven components. It predicts which owner would supply the
pixel at **unchanged console geometry**.

| Input path and visit | Pixel | Native owners in OAM order | OAM indices | Host order winner |
| --- | --- | --- | --- | --- |
| Primary +31 | (254,165) | E58, E98 | 58, 64 | E98 |
| Primary +32 | (254,157) | D98, E58 | 41, 60 | E58 |
| Primary +404 | (183,188) | E98, ED8 | 62, 68 | E98 |
| Primary +605 | (221,184) | E18, E58 | 67, 75 | E58 |
| Primary +727 | (153,84) | E58, E98, ED8 | 53, 58, 65 | E98 |
| Turn +668 | (228,151) | E98, ED8 | 72, 78 | E98 |
| Turn +703 | (170,102) | E18, E58 | 45, 53 | E58 |

In particular, +727 is a three-owner intersection. Moving E98
across the center changes the visible winner while ED8 remains
behind **both**. The paired samples at +404 and +668 retain E98
in front of ED8 on opposite headings. The near arm loses the
two center intersections at +605 and +703. Those points separate
the lateral piece, the arm itself and the center before any
attempt to change the actor's facing.

## What chooses the order

The [compiled control](../../../tools/parity/test_x2_pararoid_draw_managed.py)
uses the same memory sheets and chassis setup as
[the component fixture](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Tests/X2PararoidS38SmokeTests.cs#L13-L43).
It calls `CompleteGameplaySpawns` to install sprites in the live
lists and reads `ObserveMovieDrawQueues` after each update.
All seven are visible, use selector 4, have no explicit
`OriginalObjectPriority` and occupy plane 0 of the actor list.
The test uses tag `$84` for the group-23 center so the two parts
with subtype 4 remain distinct.

1. [Initialize](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs#L19-L31)
   requests the two decorative sides in order 02, 04. The first
   [Advance](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs#L87-L125)
   requests the guard, arms and feet in order 00, 06, 08, 0A,
   followed by the separate center.
2. [GetSpawnPriority](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/Entities/Sprite.cs#L171-L185)
   resolves ties inside one draw group through
   [SubmittedAfter](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs#L33-L58).
   These components lack a submission index. The effective comparison
   on X2 is `ControllerPriority >= other.ControllerPriority`.
   The limbs use their parent priority plus one. The sides and
   center stay at zero.
3. [Insertion](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/BaseEngine.cs#L2156-L2176)
   places each later request ahead of earlier entries in the list
   within that priority. This gives the back-to-front sequence
   feet, far arm, near arm, guard, center, side 04, side 02.

For a local check, keep selector 4 and the existing movement
priorities. Compare the seven pieces using their native positions
in the submission list, including both sides of the center.
Then test partial allocation or a recycled actor separately.
Comparing only the layer number or changing the global actor
order would miss the tie inside this selector.

## Scope and reproduction

Both slot policies start with a fresh mock X2 runtime. The fixture
holds motion pose 2, supplies six integer positions from (100,100)
to (110,95), turns right on step 2 and left on step 5. It checks
the current origin for center and feet, a one-step delay for
the sides and guard, and two steps for both arms. The draw order
stays fixed. Each build supplies 84 observations.

The level, the parasite's own sprite, other actors, contact and
actual GPU output are outside this test. This is an insertion
comparison with real components. Unmeasured stage overrides or
another allocation history can still change what appears on screen.
The observations do not date the user's images.

From `tools/parity` run
`python -B -m unittest -v test_x2_pararoid_draw_managed`.
Set `XSHARP_TEST_CA_BUILD` and `XSHARP_TEST_B2_BUILD` to matching
.NET 9 test output directories with the X2 enemy package, its
metadata and portable symbols. The control checks the assemblies
and source hashes at `ca446c28` and `b278f85d`. The private test
build at the latter revision omits `X3GravityWellLightTests.cs`
because of CS0103 in that unrelated fixture.
