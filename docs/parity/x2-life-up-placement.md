# X2 placed extra lives

## Evidence and scope

The [USA controller review](native-code/x2/x2-pool-f59a-04.md) identifies
family zero, selector `$04`, as the extra life. The
[ordered placement inventory](native-placements/x2.md) contains 19 such
records in ten stages, all with subtype `$80`. The separate drop creator
at `$08:E060` writes no subtype. A stale high bit in a reused dynamic
slot cannot establish a placement.

The camera writes integer coordinates, ID, subtype and a five-byte row
link at [`$00:DD66..DD92`](native-code/x2/x2-actor-2e.md#00dd66). The
link identifies a marker within one stage. It is independent of the
current item position and the selected slot in the shared `$1518..1817`
bank. For example, event 45 at `$FAE3` has the same family, ID and
subtype in stages `$01` and `$0B`, but the two origins differ.

In the [Moth neon search](x2-graphics-interrupt-clock.md), stage `$01`
event 10 at `$29:D673` maps to `$FA02 + 5 × 10 = $FA34`. Its marker
(848, 688) is in column `$1A`. The interrupted ninth column is `$19`.
The marker test belongs to the **following** column. A valid marker
helps explain the cost of completing the search. It does not identify
the interrupted instruction phase or prove which item occupied which
slot on that frame.

## Controller checks

| Visit | Reviewed behavior |
| --- | --- |
| Reservation | Share 16 records of 48 bytes. Use the first vacant record, preserving fractions, both speed words and the vertical contact flags. A full bank rejects this visit. |
| Setup at `$01:D91D` | Initialize the timer to `$FF`, test the narrow viewport and select group `$11`, sequence zero. |
| Launch at `$01:D964` | Clear velocity for a placed item. No movement, draw or contact. |
| Apex at `$01:D982` | Move down by 55/256 pixel unless the old ceiling bit suppresses movement and draw. Clear the resulting speed and defer contact. |
| Descent at `$01:D9BD` | Consume the previous floor bit, integrate one final time before support and clamp stored speed after movement. Test submission before resolving terrain. |
| Support at `$01:DA17` | Recheck the floor before submission or pickup. Lost support clears speed without a second movement. The placed timer does not expire. |
| Contact at `$01:DA6D` | Require nonzero health bits. Grant one life below nine. At or above nine consume the item at nine. Release on the next item visit without rearming. |
| Outside `$00:D813` | Release the linked slot immediately and allow a future camera crossing to readmit the marker. |

The uncollected descent and supported paths advance the
[animation cursor](native-code/x2/x2-pool-f653-0a.md#08c673) once.
The [group graph](native-animation-graph/x2.json) has four visits each
at `$2F:BB29` and `$2F:BB2C`. A successful pickup skips that step.
The combat rectangle at `$06:E34D` has center offset (+1, −2) and
half extents (6, 9). The five-byte terrain descriptor at `$06:E352`
has the same center and extents and an inset of three. The placed item
passes this descriptor to the shared resolver regardless of the animation
frame's dimensions. Both descriptors were checked on the supported X2
USA revision.

## Ownership and restart

The managed placement uses its immutable admission origin and its
actual stage slot. Current position remains a separate observation.
On a partial X2 movie import, the saved player must be initialized.
The package revision and stage, ordered source row, family, selector,
subtype and integer X must agree. Before descent the integer Y must
also agree. The importer accepts a pending allocation or a reviewed
unattached active phase, provided a single dormant placement and a
vacant target row exist. It leaves duplicate links and existing owners
alone. The normal camera scanner still handles placements that were
not restored. A missing active row cannot prove a prior collection.

The movie observer resolves the link against the separately hashed
event stream. A match of slot and dispatcher alone does not prove a
matching subtype or marker. The measured fields include both
coordinates, both speed words, phase, movement, launch, attachment,
vertical contact bits, draw request and animation tick. A pending
record contributes no draw, terrain or animation comparison. A stale
link, wrong subtype or duplicate live claim cannot prove a marker match.

## Repeatable checks

From the repository root, use muted tests with the checked-in packages.

```sh
export XSHARP_MUTE_AUDIO=1
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2PlacedLife'
python3 -B -m unittest discover -s tools/parity -p 'test_movie_scene*.py'
```

The [controller tests](../../XSharp.Tests/X2PlacedLifeTests.cs) cover
fresh reservation, a full bank, repeated strips, stale motion, player
contact, delayed release, support loss and re-entry. The small-frame
fixture verifies contact on descent and the final displacement before
support. The
[import tests](../../XSharp.Tests/X2LifeUpImportTests.cs) compare all 19
placement origins with their existing exported entities and exercise
synthetic slot records. The [observer tests](../../tools/parity/test_movie_scene_life_x2.py)
include the two stages with a shared row number, hidden and pending
owners, selector conflicts and the eight animation ticks. Set
`XSHARP_TEST_ROM_X2` to the local supported image to repeat the
independent descriptor check.

## Placement during the Moth ascent

In the [moving camera control](x2-moth-interrupt-boundary.md#from-the-preceding-horizontal-strip-to-the-marker),
the horizontal strip claims $FA34 on the call before the second shot.
The first dispatch is hidden, even though computing visibility with
the updated camera would show the item. A full item bank keeps the
row open for the rising strip to retry. The original scan and the
managed task agree through setup, descent, support and the first
animation change on the real foreground. The slot at this controlled
join starts empty. Its earlier contents in the movie remain unknown.

## Pending original checks

Use the private muted BSNES run on Windows to compare every occupied
stage row, including hidden and pending owners. Check the five-byte
event link and the camera timing independently on both sides of
samples 479, 483–484 and 490. Follow the same owner through support,
pickup or retirement and the next allocation. The later life-count
difference also needs a direct comparison with `$1FB3`.
The synthetic cases do not certify those movie samples, terrain behavior
on every slope, attached-item motion, dynamic drops, the full scheduler,
or whole-scene parity.
