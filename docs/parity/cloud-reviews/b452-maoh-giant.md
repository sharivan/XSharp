# B452. Maoh the Giant in X3 stage 00

The marker at (6688,368) had no registered actor. The initial Release checks failed on both the missing X3 selector and the empty room. B451 owns door movement, the loading event, its handoff to the fight and the scene following defeat. This change handles the `$50` actor.

## Reference

The pinned USA CPU route in [B362](b362-maoh-room.md) starts at checkpoint 2. Its time index counts gameplay visits. It does not count refreshes that do not dispatch the gameplay routine. The companion [floor study](b362-maoh-floor.md) supplies the jump and fire schedule. The diagnostics used the local cartridge and muted output.

- The door releases at 487. The body reserves `$0D18`. Parts 1, 0, 2, 3, 4, 5, 6 and 7 appear in the next eight enemy records at 489. Each visible arm uses queue 4 before the eye on queue 6. Both have OBJ priority 2.
- BG2 supplies the chassis. The preceding camera and BG2 scroll words project the eye and the two leaders. Waiting tests the event and X ≥ 6910. The rise starts at 810 and ends at Y=315 on 967. The 32 increments span 970 through 1032. Dispatch 1034 releases the player.
- `test_x3_maoh_contact_clock.py` checks the CPU during the rise and the first two impacts. The first visible offset is one visit after the request. The foreground moves two pixels and BG2 moves one. It also checks the native pointer list and random state for opposite fists.
- The native leader probes terrain before damaging a floor. Four admitted debris records consume two draws each. The crater writes run one visit later. Existing openings survive later punches. The ten cells of the level are kept separate from the extra write into unused memory documented in B362.

## Packaged checks

`MaohControlTests` covers the arm paths, hold and return, hit rows, consecutive oscillations and all ten reference craters. `MaohStageTests` exercises both allocation modes with the B451 marker. It retains the packaged frames, follows the door without a position override and checks the rendered eye and left fist, two impact pulses, debris count and the first map change. The original allocation mode also checks the nine addresses.

At 1034 the fight check sets the recorded seed `$5034` once. From there it supplies controller input only. The player wins with 16 damaging shots. During defeat, BG2 changes course at +433, the eye disappears at +552, the first and last detached parts retire at +624 and +754, and +894 transfers control to the stage. These tests stop at that handoff. The initial actor check did not exercise the later dialogue.

This is a controlled combat test. Its first two impact seeds match the CPU. The initial run found a camera bound difference at 1066 and an earlier second hit on the player at 1358 instead of 1359. The camera and final protected visit are tracked separately. The continuous 2987 defeat in B362 remains the CPU reference.

## Recoil and scroll follow-up

`$02:E8C7` writes `$80` at `$1E6E` on the first attack visit. Both the target and current left limits change from 6656 at 1034 to 6784 at 1035. When X turns left at 1066, the CPU keeps the camera at 6784 and BG2 at 3648.

The first fist hit at 1267 keeps X's current velocity of (−376, −1299) in 1/256-pixel screen units. The following player pass installs (138, −512). The contact now uses the native deferred recoil path.

On 1298 the CPU stores a 60-visit protection timer. At 1358 `$04:81FC` clears the player's flag at `$0A08`. The actor still reads 8 at `$0A62` through `$04:CB43` and cannot reduce HP again until 1359. The initial host run left 14 HP at 1358. The corrected run retains 15. The protection tests cover the original clocks, imported loadouts, the standard X1 profile and a player pass after actor motion.

## Landing and final blow

In the B362 fight, X requests idle on visit 2338 with the landing image
still visible. The next visit at `$04:82D0` installs image 0 with 80 ticks.
Left reaches pre-walk on 2340. The idle image then has 79 ticks and
`$0A28` remains `$FF`. On 2341 the first pixel of motion accompanies
image 81. Before this change, X had already moved to 6928 + 140/256 on
2340, one pixel too far. There were 68 horizontal discrepancies up to 2408.
The directed player tests hold either direction with and without Jump.

The controlled combat now reproduces these player contacts at 1267,
1359, 1602, 1945, 2037, 2301, 2622 and 2861. X retains 8 HP at the final
blow on 2987. The eye's recovery byte `$0D4F` is 60 after the previous
nonlethal hit on 2843 and zero on 2986 and 2987. The old host reloaded
60 even on the lethal hit.

In the combined B451/B452 diagnostic, all 1,953 visits from 1035 to
2987 matched the CPU for the X and Y coordinates of the player and nine
boss slots in 1/256-pixel units, both health values, the eye's recovery
timer, the random seed, the camera and BG2. This starts from the one
seed assignment described above. An independent recording from the
start of stage 00 remains outside this check.
