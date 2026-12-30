# B164 and B165 • Earth Commander draw order in XSharp

The first discrepancy in this [X3 Catfish example](b164-b165-x3-object-order.md)
arises when the rotor joins the body. Both objects lack an explicit queue
selector in `ca446c28`. Later, both arcs also lack one. The resulting list
puts the body first for drawing. On the console it has the earliest opaque
OAM entry of this group and wins the tie.

## An isolated engine observation

The [control](../../../tools/parity/test_x3_managed_earth_draw.py) runs
`LadderGapPhysicsTests.PrepareDrillReceiver` with the X3 profile and
original slot allocation. Two earlier body slots are occupied, so the
body receives $0D98. With eight free projectile slots the rotor and two
arcs get $1318, $1358, $1398. With just the last three slots released
at fractional coordinates (.25,.75) they get $1458, $1498, $14D8.

Local visit 0 starts after `CompleteGameplaySpawns`. Each observation
uses `ObserveMovieDrawQueues` before advancing the live actors in controller
priority order and completing new spawns. All 104 records across the two
runs have layer 0, no `ReleasedQueue` and no `OriginalObjectPriority`.

| Object | Index in the actor list | First queued | First visible |
| --- | ---: | ---: | ---: |
| Body | 0 | 0 | 0 |
| Rotor | 1 | 0 | 2 |
| First arc, mirrored | 2 | 10 | 12 |
| Second arc | 3 | 10 | 12 |

`Sprite.GetSpawnPriority` leaves these actors in insertion order.
`Sprite.ObjectDrawGroup` handles explicit selectors, but neither
`EarthCommander` nor its parts supply them. `BaseEngine.DrawWorldActors`
in `SnesColorComposition.cs` draws visible actors in increasing list
order, so the later opaque contribution covers an earlier one.
Reversing all of layer 0 would also change unrelated queue relationships.
The tie within each selector matters independently of the layer.

## Keeping the console shapes fixed

At local 12 all four integer origins coincide. The poses are 1, 4, 13,
13 and the directions match the recorded actors submitted on visit 275.
At 13 the poses are 2, 5, 14, 14. The recorded rotor still has pose 4
on visit 276. To isolate order, the comparison always keeps the console
poses, camera, graphics memory, palette, reserved entries and other actors
fixed. It changes only the relative precedence of these four records,
then repacks their parts. Colors below are 15-bit words.

| Display | Pixel | Recorded front OBJ and color | Using host precedence |
| ---: | --- | --- | --- |
| 276 | (245,70) | $0D98 $111C | $1398 $123E |
| 277 | (242,71) | $1358 $123E | $1398 $039C |
| 277 | (245,70) | $0D98 $111C | $1358 $039C |

The first row already changes with matching pose numbers. This predicts
the effect of precedence on those console pixels. Actual XSharp colors,
complete scene timing and the cause of the later rotor offset remain open.
The `ShieldResponse` addition in `3614f0cf` concerns weapon contact.
The measured queue observations here use the earlier `ca446c28` build.

## Reproduction

Use the three private paths and Pillow from the
[console check](b164-b165-x3-object-order.md#reproduction). Set
`XSHARP_TEST_X3_DRAW_MANAGED` to a trusted .NET 9 build of `ca446c28`
containing XSharp.Tests, XSharp.Enemies.Common, XSharp.Enemies.X3 and
their dependencies. The isolated projection compiled unchanged enemy
source with the usual EarthCommander.json resource name and preserved
logical indices, timing and hitboxes. It used a zero palette and empty
one-pixel frames as in the [movement control](../native-x3-catfish-earth/README.md).
No engine graphics are used. From the research root run

```sh
python -B -m unittest discover -s tools/parity -p 'test_x3_managed_earth_draw.py' -v
```
