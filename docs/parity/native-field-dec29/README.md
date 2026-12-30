# B37 and B72 at ec8ed7b1

The control programs accept either of two source revisions.
Running without `--dec29` keeps the original comparison at
`999a448e642383ac27becbd99b747a622864db12`.
The option selects
`ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7`
for each source digest and resource lookup in that process.
Each managed run verifies the assembly identities against the
portable PDBs and compares the named source checksums with the
chosen revision. The flag selects reference files for the check
and leaves both engine builds unchanged.

## What changed in the measured paths

| Control | Source documents | Changed between the two builds |
|---|---:|---:|
| X1 Kuwanger focus | 16 | 3 |
| X1 Kuwanger entry, including focus dependencies | 29 | 7 |
| X2 Slidame drawing | 65 | 13 |

`BaseEngine`, `Entity` and `Player` changed in all three lists.
The entry control also includes `CameraEventSpawner`,
`JsonLevelLoader`, `LevelEntityLoader` and `LevelPackage`.
The camera and its lock trigger kept their sources. The Slidame
control includes new lethal-hit tests, the defeat-time item roll,
changes to slot helpers, player contact, package loading and the
X2 color dispatcher. The three level packages, the Slidame art
and side device controllers and the three checked resource hashes
are identical across revisions.

## X1 stage 07

The [focus test](../native-x1-kuwanger-focus/README.md) uses
historical Rev 1 positions and scrolls. The [entry test](../native-x1-kuwanger-entry/README.md)
compares with CPU controls in X1 USA 1.0 using historical Rev 1
inputs and a release fork. Neither is a fresh playback on Rev 1.

The exact and integer focus controls reproduce all 418 scrolls.
Supplying the previous visit's position changes 92, first at 95.
The entry comparison covers 1,482 camera visits, including 1,007
with player physics. Both loader policies first trigger event 65
on input 63. With `UseOriginalObjectSlots` the event carries index
7 and the approach and release match. Without the index, the
approach disagrees on 36 scrolls and the release disagrees on 49
post-camera player X positions from 79 through 127. The indexed
path is already enabled in the X1 movie command. This check
isolates the package's event and player. It omits distant terrain
and competing actors.

## X2 stages 00 and 09

The [actor-layer comparison](../native-x2-slidame-draw/README.md)
uses all five placements. Both mounted resources and fallback
resources agree with bounded and ordinary slot pools. The 3,635
fronts agree in both builds. The 142 differing upper visits per
placement affect attachments and joints. Applying all three
timing controls gives matching poses and bounds on 1,901 upper
visits. The 1,040 submission order differences still do not
reverse any overlapping component pairs. This control checks
numeric arguments to the renderer, including the selected
palette. The body texture, profile DLL and Windows output remain
untested. These visits take no lethal hit.

## Reproduction

Use the [local field build procedure](../native-field-controls/README.md)
with the chosen source revision, .NET 9, portable symbols and the
required dependencies of the named fixtures. The isolated second
test project used a global alias for
`XSharp.Engine.Graphics.PrecacheAction` to satisfy missing imports
in three tests. The checked source files were unchanged. Set
`XSHARP_TEST_CLOCK_BUILD` to that build's output directory.
The Slidame control also requires the approved USA X2 image in
`XSHARP_TEST_ROM_X2` and the three verified resources in both
the X2 enemy and test assemblies. See the actor-layer notes above.

```sh
python tools/parity/test_x1_iceless_camera_managed.py --dec29
python tools/parity/test_x1_kuwanger_entry_managed.py --dec29
python tools/parity/test_x2_slidame_drawing.py --replay --dec29
```

Omit only the final argument to repeat each test on the first build.
