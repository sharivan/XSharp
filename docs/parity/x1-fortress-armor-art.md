# X1 first fortress, armor tiles and pose directory

The stage 09 load list at $86:AEC0 contains overlapping uploads for
the armor. The first upload alone produced a different digest and
omitted fourteen tiles required by group $52. The final sixteen colors
also come from the later entry.

| Entry | Graphics | OBJ tiles | Palette selector | Row offset |
|---|---|---|---|---|
| $86:AED2 | $49 | 0 through 191 | $E6 | $40 |
| $86:AED8 | $50 | 144 through 205 | $1FA | $40 |

The [build rule](../../build/X1FortressArmor.targets) scatters both
resources in order. The second replaces all 48 shared tiles, retains
the first 144 tiles and adds 14. Existing single-resource callers keep
their previous transfer lists and digests. The resulting intermediate
resource stays in the local build directory.

The [source comparison](../../XSharp.Tests/X1FortressArmorArtTests.cs)
constructs the two spans independently and checks the bounds, origins
and pixels of all 66 poses from their 2,177 parts. This includes the
eight [carry poses](x1-fortress-carry.md) at indices 58 through 65.
This checks the resource against the source directory. Live transfer
timing, selection by the room actor and composition with other objects
need separate checks.
