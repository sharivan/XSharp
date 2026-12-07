# Penguin left-wall contact while following a slope

The user recorded the remaining walking-animation failure in XSharpDemo on
2026-12-07. The movie has 1211 inputs and SHA-256
`6F43077F10F15350C34F83BD5317AC7FFEBCE5FFE6F89A574383750D3C814655`.
Its header selects strict X1 player/buster/physics and disables original object
slot limits. The initial engine frame is 14517. This is an XSharp regression
recording, not an original-game golden trace.

The initial diagnostic replay used exactly the recorded engine build
`408a8560-21d7-4beb-8e41-cd967965ba57`. No initial-state migration, substituted
input, position correction or live-original emulator was needed to reproduce
the problem. Relative movie frames 141..297 retain `Walking` while Left is held
and the left wall probe is blocked. X/Y oscillate by fractional pixels at the
join between a rising quarter-height slope and a solid vertical wall near
world X 4551/Y 913. The earlier flat-wall tests did not exercise this path.

`Sprite.MoveAlongSlope` performed its diagonal sweep/floor adjustment without
publishing the final horizontal contact through `OnHorizontalCollision`.
The ordinary flat `MoveX` path already publishes that contact. Strict player
control consumes the preceding contact on its next update, so the missing
notification left the player in walking control indefinitely. Generic current
contact queries could still see the wall, explaining the contradictory trace.

Slope movement now publishes a horizontal contact when its final left/right
probe is blocked and movement was requested in that direction. A ceiling-only
contact does not qualify. The existing player callback retains its integer-X
and collider admission checks. No trajectory offset or animation-only override
is introduced, and the base sprite callback remains empty for ordinary actors.

The corrected 1211-input diagnostic replay acquires Left contact at 141, enters
`Stand` at 142 and remains there through 297 with exactly constant X and Y. The
rightward wall encounters retain at most one walking/contact transition update.
The corrected run explicitly permits inspection of the older snapshot using
`--diagnostic-cross-build`; its format/fields were unchanged by this repair.
The production movie build guard is unchanged.

## Automated coverage and retained evidence

`XSharp.Tests/X1WallStopRegressionTests.cs` imports the actual terrain and the
pre-contact walking state, holds the direction for 100 updates, requires prompt
idle admission and checks that standing animation and X/Y position remain stable.
The source case failed before the fix. Ten cases cover the original and mirrored
geometry across legacy, general X1, strict X1, X2 and X3 profiles. Existing native
Kuwanger clips and flat walking/dash wall checks remain part of the suite.

`fixture.json` retains only collision cells, the raw fixed-point starting state,
translation and source hashes. Recreate it with:

```powershell
python tools/parity/retain_x1_slope_wall_fixture.py --movie <user-demo.bk2> --trace <baseline.csv>
```

`baseline.csv.gz` / `fixed.csv.gz` retain all 1212 sampled engine states, including
frame zero. Their metadata distinguishes matching-build baseline playback from
the explicit corrected-build diagnostic. These are evidence of the reported
engine behavior; they do not establish new original-game slope timing parity.

The complete user movie is retained locally as ignored `user-demo.bk2`, outside
the Git history. `WallContactMovieSmoke` in the existing level test host can
inspect it with actual rendering and muted audio:

```powershell
tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.exe --penguin 0 --demo-assets-only --diagnostic-cross-build --wall-contact-movie=docs/parity/x1-left-slope-wall/user-demo.bk2 --content-root=XSharpDemo/bin/Debug/net9.0-windows7.0
```

Run it hidden, as with the other automated engine probes. It prints the generated
CSV path and actual build identities, and fails if grounded walking persists
against a held wall for more than the single contact-consumption update. Always
retain all inputs and distinguish
an engine regression check from native-game movie equivalence.

The final run passed this movie gate, all 7431 managed tests in nine projects,
and 164 Python tests. The Iceless production replay preserved its validated
Y/VX/VY/HP/RNG values across 418 inputs and X through input 318; its existing
later horizontal and camera differences remain open. Demo, Sandbox and the
movie test host compiled with zero warnings/errors. See `validation.json` for
the per-project results and coverage boundaries.
