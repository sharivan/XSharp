# Sky Claw deferred blast contact

The [X1 USA source packet](../sky-claw-controller-source.json) records the
hostile blast at `87:C70A`. Initialization selects the animation and returns.
On later dispatches `87:C747` checks the end marker, tests bit 0 for player
contact and only then advances the script. The first four durations (2, 2,
4 and 6) give fourteen damage checks. The fourteenth draws image 4 after
checking contact with image 3's flag. Update 15 starts harmless.

`Entity.DoFrame` handles overlaps before `UpdateController`, and `Enemy` applies
contact damage only for sustained overlaps. The old blast therefore entered
its first active collision pass with zero damage and missed players entering
on the last active update. `SkyClawBlast` now sets contact damage in
`OnPreThink` and uses the same player damage path for first contact.

`SkyClawBlastChecksContactBeforeAnimationAdvances` covers initialization,
continued overlap, first contact on updates 1, 14 and 15, the animation
boundary, position and velocity. The test uses the engine fixture's damage
probe. Player immunity, capture release ordering and original gameplay
timing remain outside this check.
