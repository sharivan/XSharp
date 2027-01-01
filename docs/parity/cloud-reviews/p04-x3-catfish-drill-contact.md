# P04 · X3 Tornado Fang receiver contacts

The [opening wall kicks](p04-x3-catfish-wall-kicks.md) left 90 fragment
positions different. The first was a vertical error of three pixels on
display 1,015. All six affected allocations came from the ordinary drill.

## Where the contact comes from

The receiver computes each axis independently. A deep overlap keeps
the weapon coordinate. A shallow overlap uses the edge of the selected
receiver box and half the overlap. On the ceiling the flipped offset
determines the overlap and side. The stored edge uses the original
offset. This is the same calculation already used by the X3 Buster.

The CPU stores the two integer coordinates at weapon offsets `+$33` and
`+$35` while the corresponding receiver region is selected. The writes
execute at `$04:CFD2` and `$04:CFD8`. On the following visit `$01:ABDC`
places the effect from those words. Moving X by +3 and Y by −2 in the
stored pair moves the tested spawn point by that amount. The C#
test moves the receiver between contact and emission to rule out a
second overlap test.

| Emission | Receiver | Earlier origin | Stored contact |
| ---: | --- | --- | --- |
| 554 | Head Gunner | (1282, 2676) | (1282, 2676) |
| 1,015 | Ceiling Crablaster | (1666, 2144) | (1666, 2141) |
| 1,096 | Head Gunner | (1457, 2208) | (1445, 2208) |
| 1,156 | Head Gunner | (1453, 2208) | (1439, 2201) |

The ordinary weapon saves the point once, clears it on its next update
and resets it on reuse. Charged drilling keeps its own spawn displacement.
The added field is confined to named snapshots. Legacy states without a
pending point retain the previous fallback.

## Reproduction

Repeat the [private opening export](p04-x3-catfish-shaft-actors.md) and
export Tornado Fang from its own initial state. Set
`XSHARP_TEST_X3_CATFISH_BEGIN_TRACE` and `XSHARP_TEST_X3_TORNADO_TRACE`
to those independent files. Run the
[edge tests](../../../XSharp.Tests/X3CatfishDrillContactTests.cs)
with the Crablaster, Head Gunner and Tornado Fang controls. In
`tools/parity`, run

```sh
python -B -m unittest test_x3_catfish_drill_contact test_x3_catfish_shaft_actors test_x3_drill_live_order test_x3_drill_submission
```

Both C# edge cases failed before this change. Deep overlap already
passed. The opening previously matched 105 of 195 fragment positions.
It now matches all 195 across thirteen allocations. All 12,330
comparable actor positions agree, including 4,578 in the final stretch.
The seven held displays and the advance at 833 remain intact. The
separate Tornado Fang recording retains all 360 fragment positions
across 2,036 states.

The earlier startup gaps remain. There are 164 unlinked READY records,
66 claims on empty slots during initialization and 240 displays with
unavailable player observations. This is a partial regression.
