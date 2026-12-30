# B72 • X3 lock records already live at entry

Several recordings begin with holes in the type-two event list.
A new scan at the first known camera position cannot recover
the history of those slots. This control extends the [camera
streaming test](../native-x3-catfish-managed-locks/README.md)
with the four recordings below. Counts include the shared
resident lines and background markers.

| Recording | Initial occupied slot indexes | Last sample | Lock contacts |
|---|---|---:|---:|
| Heart Tank | 2, 3, 4, 5 | 481 | 175 |
| Climb | 0, 1, 2, 3, 4, 6 | 1363 | 371 |
| Tornado Fang | 0, 2, 3, 5, 6 | 2035 | 0 |
| Frost Shield | 0, 1, 2 | 5515 | 0 |

Index zero is $1D18, with stride $10. For locks, the active
position bytes are already table state. Decode the original
rectangle from +$0B and match its four edges to a package entry.
The sibling types $04, $15, $17 and $18 retain their marker
coordinates. $04 changes background offsets, $15 and $18 select
object resources and $17 selects palettes. Only their occupancy
and lifetime are in scope.

## Three starts from the same camera

The [managed control](../../../tools/parity/test_x3_catfish_managed_residents.py)
uses XSharp `999a448e` and its level 05 event metadata. Each start
gets the same player motion, primary scroll and pickup gate. With
no logic update it leaves the rows alone. With $1F2A set it lets
the camera scan run but defers the ordinary slot callbacks. The
two external capsule signals on Climb save the host's own box
and pin its upper left on 920, then restore it on 1313. Their
native sources are checked [here](../native-x3-catfish-restore/README.md).
No later camera limits are supplied.

* **Recorded slots.** Match each initial owner to a distinct marker
  and call `TryRestoreUntilDeath` with its original address. Finish
  spawning entries already in phase two. The 9,394 observations
  match on all 10,813 occupied records, the four request words
  and 546 lock callbacks. For occupied records the compared fields
  are address, spawn phase and the rectangle or marker coordinates.
* **Compact list.** Keep each initial owner and phase, but reserve
  the first available slot in ascending original order. This
  changes slot addresses even on updates with identical geometry.
* **Restart.** Begin with no checkpoint actors. Put the occupied
  records back into an otherwise empty private scene buffer and
  call `BaseEngine.RestartImportedCameraEvents`. The initial scan
  can miss a lock or line the CPU still retains. All four cases
  differ on the first visit.

Each range in the table below is inclusive. The middle column
compares markers and phases independent of address. The final
column includes address. All three runs give the same request
words and contact counts throughout.

| Recording | Compact address differences | Restart marker or phase differences | Restart address or marker differences |
|---|---:|---:|---:|
| Heart Tank | 1–481 | 1–349 | 1–481 |
| Climb | 1–99 | 1–108 | 1–108 |
| Tornado Fang | 1–388 | 1–205 | 1–388 |
| Frost Shield | none | 1–84 | 1–263 |

On Heart Tank the restart has three records instead of four.
It misses the rectangle from (1312, 1536) to (1520, 1599).
On Climb the restart has four instead of six. On Tornado Fang
it misses the rectangle from (1119, 768) to (1264, 1008). On
Frost Shield it lacks the line at (1664, 1152), and the two
other markers are pending on the first frozen visit.

## Import boundary and reproduction

In `Demos/BizHawkImport.cs`, `RestartImportedCameraEvents` takes
the shared X2/X3 path. `RestoreX2CameraTriggers` tests
`HasStationaryX2MovieCamera` first. In `Demos/X2EnemySlotImport.cs`
that predicate requires `CurrentGame` to be X2. The later restart
therefore has no recorded owners from that call on X3. Prior
checkpoint occupants can still change the outcome. This is a
controlled start from an empty host. It does not reconstruct the
whole import, advance all marker side effects or show a wrong
camera limit on these inputs.

Combining the recorded-slot runs with the earlier Begin and
Neons controls gives 11,210 distinct subsequent observations and
1,651 lock contacts across the six recordings. Exclude Climb
361–919 from the earlier run to avoid counting it twice.

Use the [existing level metadata instructions](../native-x3-catfish-managed-locks/README.md)
and its four private inputs, `XSHARP_TEST_ROM_X3`,
`XSHARP_TEST_X3_CAPTURES`, `XSHARP_TEST_X3_CATFISH_LEVEL` and
`XSHARP_TEST_X3_WALL_MANAGED`. Only the local test process receives
the resident bytes.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_residents
```
