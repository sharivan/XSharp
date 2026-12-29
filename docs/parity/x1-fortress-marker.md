# X1 fortress, first door and actor $66

The stage 09 catalog contained $64 but had no actor for placement
$66/06. With ordinary right input from checkpoint 1, the player crossed
the first door on updates 375 through 628 of the packaged route. On 629
X was already past the trigger and kept walking, with no ambush record
or player hold.

[The event registration test](../../XSharp.Tests/X1FortressCatalogTests.cs)
checks the package counts and the game boundary. [The playable
approach](../../XSharp.Tests/X1FortressAmbushIntegrationTests.cs) uses
the ordinary checkpoint, door, camera column and enemy-bank admission.
It waits for actual door release before following the actor. The
coordinate and clock rules come from [the original actor](native-code/x1/x1-actor-66.md)
and the [controller tests](x1-fortress-armor.md).

* The level marker at (2432,1424) selects parameter 6 only. The first
  live visit initializes the actor at (2176,1280). The subsequent
  mirrored wall probe resolves the requested X = 2688 to 2683.
* Crossing the threshold at X = 2304 arms the sequence. The hold lasts
  180 visits. The command clock continues independently through its
  tenth dispatch on visit 289. The actor enters retirement on visit 290
  and leaves on the next dispatch.
* Progress two selects the later handoff on entry. Its camera wait
  observes the effective left limit, which can still be converging after
  the request. The message, portrait and equipment checks use the same
  [dialogue path](x1-fortress-portraits.md) as the other fortress actors.

The packaged regression covers the first approach. The command index
does not verify sound playback. The later handoff has separate controller
controls. Its full playable approach, visual effects, graphics transfers
and positions relative to every other actor still need independent
measurements.

A separate catalog probe found no factory for stage 09 actor $67 or
stage 12 actor $65. The [armor controller](x1-fortress-armor.md) has
independent tests. Neither actor is enabled by this marker. Both still
need a complete live path with their linked actors.
