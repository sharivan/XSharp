# X2 jumping during an airborne stored shot

[ROM notes](../native-code/x2/x2-shared-08ae2b.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_stored_air.py) ·
[.NET test](../../../tools/parity/native_arm_kick.py) ·
[Comparison](comparison.json)

Enter the requested air script at visit 0. Hold B from visit 1 in the
Jump cases. Leave both horizontal buttons clear throughout. Pairs show
ROM / C#. Action 16 is the wall kick. Actions 78 and 80 are the first
and second airborne shots. Velocity is in 1/256 pixels per visit.

| Stock | Wall | Button | Action at 1 | Reservation visit | Gun pose | Horizontal speed at 6 |
| ---: | --- | --- | --- | --- | --- | --- |
| 1 | none | B | 78 / 78 | 7 / 7 | 120 / 120 | 0 / 0 |
| 1 | left | — | 78 / 78 | 7 / 7 | 120 / 120 | 0 / 0 |
| 1 | left | B | 16 / 78 | 2 / 7 | 54 / 120 | 376 / 0 |
| 1 | right | B | 16 / 78 | 2 / 7 | 54 / 120 | -376 / 0 |
| 2 | none | B | 80 / 80 | 8 / 8 | 132 / 132 | 0 / 0 |
| 2 | left | — | 80 / 80 | 8 / 8 | 132 / 132 | 0 / 0 |
| 2 | left | B | 16 / 80 | 2 / 8 | 54 / 132 | -376 / 0 |
| 2 | right | B | 16 / 80 | 2 / 8 | 54 / 132 | -376 / 0 |

## First changed decision

At visit 1 the CPU checks a fresh Jump edge at $08:AE25 or $08:AF77.
With a side cell in range it requests the kick immediately. The stock
is cleared and +$59 holds 8 or 6. No weapon exists yet. On the next
visit the new action passes that request to $08:B79A. The allocated
weapon has pose 54. Visit 6 sets the impulse and visit 7 first moves X.

In the recorded managed run, GetWallJumpDir and CanWallJump already
recognize the expected wall after visit 0. AdvanceNativeArmFiring checks
side contact against held directions. With no horizontal input, the
Jump edge reaches SnesArmFiringControl.Step in the air. The active
script continues. Its ordinary emission at visit 7 or 8 uses pose 120
or 132. The four controls without a wall or without Jump agree on all
compared visits.

## Which direction survives the call

At a left wall, the side search returns Y=$40. For the first shot this
reaches $08:BA47 unchanged. Its exclusive OR stores zero in +$4F, so
the kick eventually moves right. With the second stock pending, the
palette restore through $08:BD51 and $01:8011 returns Y=0. The same
exclusive OR stores $40. Both walls then give negative horizontal
velocity. Clearing that stock in the input or setting the spent marker
prevents the restore. These controls preserve the side result.

## Reproduction and limits

- Start at (136,192) with zero velocity and facing right. Both stocks
  are at level 2 for the first script. Only the second remains for the
  second script. Install arm equipment and the normal X2 air limits.
  The injected wall is one 16-pixel solid cell at (112,192) or (144,192).
  The [CPU fixture](native.csv) sets up the foreground lookup and enters
  the player dispatcher. The [C# fixture](managed.csv) uses a device-free
  player, real armor and the production X2 physics profile. It restores
  the corresponding air controller from Begin and steps player input,
  animation and physics.
- Compare player coordinates and velocity in 1/256 pixels, positive
  axes right and down, orientation bit, stocks, normalized action, weapon
  identifier and pose. Compare script address and remaining duration
  while both sides run the same air script. Inspect the managed state
  number separately. Columns after the case name in managed.csv are
  `t x y vx vy facing first second state script remaining weapon pose playerState`.
- No weapon flight, full terrain correction, ordinary entry from a stage
  route, display timing or live input capture is included. Additional
  CPU tests use the static stage 9 map for the side spike samples. Those
  use separate positions and do not enter this comparison.

Run `python -B tools/parity/native_arm_kick.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` to remeasure
the .NET 9 player and `--write` to update the recording.
