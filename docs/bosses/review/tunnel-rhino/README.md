# Tunnel Rhino in Quarry Stage

The optional X3 module binds the existing event `$55` in stage 07.
The export already places the boss at (5920,384) and identifies the door
that starts the battle. No additional level edits or runtime ROM are required.
The stage 12 rematch is still excluded from the registry callback.

- [Body actions, selector timing and cues](Timing.md)
- [Body, drill and carry terrain probes](Terrain.md)
- [Damage and contact order](Contact.md)
- [Line, spread and carry slots](Drills.md)
- [Body and drill atlas regeneration](Art.md)

## Packaged regression

Run `tests/XSharp.LevelSmoke` on `X3/07.xlevel 2 --tunnel-rhino` using
the X3 profile and installed Sandbox assets. This case is included in the
graphics host section of `tools/Test-Regressions.ps1`. The host is muted.

The clock below starts after landing at checkpoint 2. These values are
observations of the scripted XSharp test, independent of a BizHawk movie.

| Update | Observation |
| --- | --- |
| 296 | Second door closed, boss assigned and X locked |
| 297 | Descent begins at (6096,224) |
| 363 | Ground correction places the body at Y 424 |
| 460 | Health fill starts |
| 526 | 32 HP, control released, battle music requested |
| 562 | Braking charge crosses the midpoint |
| 596 | Three spread drills visible. A save is replayed for 90 updates |
| 886 | Three line drills visible |
| 2566 | Low-health rush with receiver `$0D` and contact damage 5 |
| 3619 | Final buster hit |
| 4222 | Single defeat notification |

The regression sets GodMode after battle admission, uses fixed seeds to
exercise both attack patterns and places basic X3 buster shots at the body
while it is vulnerable and clear of drills. The save comparison checks
the observed body and drill state, owner references, player motion, camera
and RNG. The two impacts also check the distinct 2 and 3 pixel offsets.

The rush shares Gravity Beetle's rotation and restoration routines.
The body rotates visible colors 1 through 15. Drill art retains a copy
of the initial row. The wall-slide restraint uses the engine's encounter
hold. Moving carry slots write integer player coordinates independently.
GodMode and NoClip bypass those forced movements and the restraint.

## Open validation

- Route the stage 12 rematch and record the corresponding progress bit.
- Compare normal player damage, airborne restraint, special player states,
  transient effects and the defeat sequence with a consecutive reference
  trace. The implementation uses shared smoke and boss explosion effects.
- Verify the displayed frame composition, palette priority, audio panning
  and simultaneous weapon slots against the original. The automated test
  checks sound requests. No full-scene parity claim is made.
