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

## Wall kick action and image

On X3 USA, `$04:A77D` selects action `$10/00`. The outgoing animation
survives the request. The row change occurs at `$04:8876` on the next
visit. In the neons recording the slide at 48 still has image `$27`
and three ticks. At 49 its last advance leaves two ticks and the raw
action is already a wall kick. At 50 the action is `$10/02` with
image `$2A` and three ticks. A repeat at 58 retains the outgoing
`$2B` and its timer. Holding the old action as well as the image hid
this discrepancy when comparing only the effective action or motion.

| Recording | Compared states | Raw action differences before | After ordinary kick dispatch | Unread |
| --- | ---: | ---: | ---: | ---: |
| Catfish neons to heart tank | 702 | 12 | 0 | 186 |
| Catfish heart tank | 482 | 4 | 1 | 119 |
| Tornado Fang | 2,036 | 2 | 0 | 0 |

All three runs start from the movie state. Position, stored velocity,
camera, requested and effective bounds, HP, effective action, image
and timer agree throughout. The remaining raw action difference at
Heart 264 is the separate airborne arm interruption. Matching these
fields does not verify the unseen actors or their drawing order.

The controls cover direct kicks, slides, repeated kicks and the
adjacent X1, X2, custom-profile and scripted-walk paths.

```sh
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~WallKick|FullyQualifiedName~FirstFallKick|FullyQualifiedName~SlideSpendsItsLast|FullyQualifiedName~ScriptedWalkDrops'
```

### Airborne arm interruption

`$04:A77D` also requests the kick when the player interrupts the first
or second arm shot. The pending attack and debit survive the change
to `$10/00`. In the heart tank recording, update 263 is `$50/02` with
image `$5F` and timer two. Update 264 is already `$10/00`, still showing
that same cell with the same timer. Update 265 selects `$10/02` and
image `$2F` with timer three. Restoring the old image after the state
change keeps it through the first kick update.

The previous interruption path still reported a fall in the eight
focused cases, including direct and fresh input and both arm sides.
The corrected run from the movie state removes the last readable raw
action difference on heart tank. Across that recording, neons to heart
tank and Tornado Fang, 2,915 of 3,220 raw actions are now readable and
agree. The same 305 remain unread. No other field count changed in
those three comparisons. On the separate 1,364-state climb control,
motion and camera still diverge first at 155 after the hold at 154.
These comparisons do not establish full scene parity.

```sh
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3InterruptedArm|FullyQualifiedName~WallKick'
```
