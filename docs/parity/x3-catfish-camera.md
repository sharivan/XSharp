# X3 Catfish camera regions

X3 USA runs the region update at `$03:DDF3` after publishing the new
scroll and before `$00:DE3A` scans the entering band. The update can
return a record in the `$1D18` pool. The placement scan may reclaim it
immediately, even for the same marker. Retiring on the actor's earlier
update instead leaves that marker absent when it is needed later.

In the BSNESv115+ recording from the neons to the heart tank, the
record at `$1D48` is empty through 371. The camera rises five pixels
per visit. From 372 to 377 the marker at (1408, 1664) is in the top
band. Its record is active and the action remains zero. At 378 the
rectangle is within the retention window and action two survives.
The later overlap at 460 must keep the requested left edge at 1280.

| Comparison from the initial state | Before | With native retirement |
| --- | ---: | ---: |
| Requested bounds | 460/702 | 702/702 |
| Effective bounds | 461/702 | 702/702 |
| Camera position | 702/702 | 702/702 |
| X position, velocity, HP and image timer | 702/702 each | 702/702 each |

The old request moved the left edge to 768 and the effective edge
first diverged at 1278 on 461. The same run still had 12 differences
and 186 unread states in the raw player action comparison. Same-layer
ordering had 517 matching, 559 different and 98 unread comparisons.
These partial results leave whole-scene parity open.

The isolated tests vary the number of resident slots, retire the old
owner before a different marker claims its record, and keep the
ordinary actor update for a stage without original slots. The X2
horizontal and vertical edge cases remain covered.

```sh
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~Camera|FullyQualifiedName~AscendingBand|FullyQualifiedName~PreviousX3Owner'
```
