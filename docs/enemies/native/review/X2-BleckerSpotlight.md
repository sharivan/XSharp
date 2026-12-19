# X2 Spotlight alarm for Blecker

Local X2 revision `637079014421563283CDED6AEAA0604597B2E33C`. The stage 05 event stream starts at $29:E59E, referenced by the level table at $29:D3D1. Its type-3 records contain eight event 37 blocks and eleven event 55 alarm sources. The first block at (784, 287) and moving source at (825, 376) are the pair at $29:E5E9 and $29:E5F1. The automatic record at $29:E894 is at (6104, 1463), before the two blocks at (6320, 1328) and (6382, 1328).

The existing ROM loader dispatches type 3 through `BaseEngine.AddObjectEvent`. The level exporter writes `original_object`, whose loader also uses the optional game registry. The X2 enemy module now registers event 55 as a logical sprite. The earlier Sea Canthller searchlight belongs to another encounter.

## Source checks

- $00:FE03 selects $29:9975. The ten records at $06:D893 contain signed 8.8 X and upward Y velocities and a period byte. $29:9989..99AD initializes the first timer to half this period, truncated. The regular update moves before testing the player. Uninterrupted sweeps reverse on expiry and reload the full period.
- $06:D88F and $08:D865 use a centered 16-pixel radius on both axes with inclusive edge comparisons. The terrain lookup at $29:99CA..99FD temporarily substitutes the player's location. Collision code 0F suppresses detection. Stage placement 80 bypasses both the moving overlap and the terrain tests.
- $29:99FF raises the shared $1F57 value. $03:A6E3 samples it before release and $03:A742 during reload. A light pauses with its velocity retained. Newly admitted blocks observe the same alarm. Each light has its own recovery timer. The first completion clears the shared value even if another light is still recovering.
- $29:9A6C..9AA6 increments the initial 0F to 90, giving 129 recovery updates. A 7A request occurs at 21, 41, 61 and 81 hex. The supplied X2 Overlay-5B manifest includes the cue, as well as Blecker shot 7C. The normal scan window uses $29:9ABA and the stage exit comparison is 1BC0.
- The regression methods in `X2BleckerSpotlightTests.cs` cover registry dispatch, all ten sweep routes, first and later reversals, tile suppression, inclusive edges, recovery, alarm cues, sharing and the automatic route. They use the companion `X2BleckerReviewTests.cs` fixture helper.

This bridge models activation and sound requests. It does not recreate light graphics, palette changes or SPC playback. The original slot scan order, the engine's player hitbox versus exact native pose geometry, exit/residency interactions, and complete stage behavior remain unverified. The adapter discards an alarm when its last source is removed to avoid leaking a signal across levels. The source retains a shared byte during certain exit paths.
