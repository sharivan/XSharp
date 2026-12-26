# X3 Gravity Well reactions and release timing

Across **506 enemy visits** the comparisons found 0 position or
velocity differences and 0 differences in the defeat signal.
The CPU made **16 RNG draws** and allocated
12 fragments. The managed test receiver made
0 draws and added 0 entities.
Ordinary updates differed on 3 visits.

Each pair lists **CPU / .NET** visit numbers. Visit zero starts the reaction.
Withdrawal clears the native source active byte or the test field’s active
flag immediately before the indicated visit. A dash means no event.

| Case | Native ID | Withdrawal | Visits | RNG draws | Parts | Defeat | Ordinary update |
| --- | --- | ---: | ---: | --- | --- | --- | --- |
| pullRight | `$03` | – | 61 | 38, 46 / – | 38, 46 / – | 60 / 60 | – / – |
| pullLeft | `$03` | – | 61 | 38, 46 / – | 38, 46 / – | 60 / 60 | – / – |
| pullNoParts | `$1F` | – | 61 | 38, 46 / – | – / – | 60 / 60 | – / – |
| shake | `$06` | – | 61 | 8, 16 / – | – / – | 60 / 60 | – / – |
| shakeParts | `$0E` | – | 61 | 8, 16 / – | 8, 16 / – | 60 / 60 | – / – |
| lift | `$03` | – | 67 | 8, 16 / – | 8, 16 / – | 66 / 66 | – / – |
| pullLost | `$03` | 1 | 2 | – / – | – / – | – / – | – / 1 |
| liftLost | `$03` | 1 | 2 | – / – | – / – | – / – | – / 1 |
| shakeLost | `$06` | 1 | 2 | – / – | – / – | – / – | – / 1 |
| pullLate | `$03` | 31 | 61 | 38, 46 / – | 38, 46 / – | 60 / 60 | – / – |
| liftLate | `$03` | 31 | 67 | 8, 16 / – | 8, 16 / – | 66 / 66 | – / – |

## Interpretation

- [Pull](../native-code/x3/x3-shared-02db76.md) tries a fragment after
  moving on t38 and t46. [Shake and lift](../native-code/x3/x3-shared-02dc83.md)
  try before the shake on t8 and t16. Each
  [request](../native-code/x3/x3-shared-02dc4d.md) consumes a draw before
  the fragment table or slot capacity can reject it. The seed proceeds
  from `$5678` to `$037B` and then `$0A85` even for IDs `$06` and
  `$1F`, which admit no fragment. An RNG difference persists across many
  subsequent rows. Those rows do not represent additional draws.
- On a t1 loss the native wrapper selects mode eight, posts the actor and
  exits the reaction. The historical managed `EnemyGravityWell` calls the
  ordinary frame during that visit. The t31 controls remove the source after
  the first phase and leave both field coordinates intact. They do not
  exercise reuse of the source address.
- A separate **CPU-only** control runs Blady at the first stage 03 placement
  (3184,2384), on the original foreground, with fixed camera (3056,2272),
  player (3088,2384) and supplied field (3120,2360). The full 60-count
  delay admits 59 ordinary visits. Pass 60 starts capture at (3125,2391).
  Clearing the source on pass 61 selects mode eight without moving.
  The first ordinary callback resumes on pass 62 at (3124,2392).
  This verifies the extra visit on that body and does not establish a route.

## Controlled setup

1. Use the US image. Initialize the receiver via `$02:E15C`, supply the
   source in `$10D8` and execute the binding scan at `$01:A506` or
   `$01:B9DA`. Shorten the ordinary delay to its final count, as for the
   charged delay. Dispatch the actual enemy via `$00:D9CB`. Use camera
   (0,0), initial position (128.5,100), velocity (1,2), field (248,100)
   or (8,100) for the left control, and `$09CC` equal to the visit index.
   No other actor, effect or weapon updates consume the seed.
2. The .NET 9 fixture uses a **synthetic enemy** and the field probe from
   GravityWellReceiverTests. Supply the corresponding pull, shake or lift
   response directly and call `BindGravityWell` with one remaining tick.
   Run PreThink, DoFrame and PostThink. The receiver counts OnThink and
   suppresses ordinary physics, explosions and rewards. This isolates the
   base reaction. The fixture does not load enemy art or instantiate the
   concrete Blady controller. The historical run used prebuilt assemblies.
3. The CPU defeat signal is primary mode four. The managed signal is
   `Broke`. Parts count native slot allocations or the change in managed
   entity count over the visit. Subsequent rendering and destruction are
   outside these observations.
4. With `XSHARP_TEST_ROM_X3` set, replay
   `python -B tools/parity/native_gravity_reactions.py`.
   Add `--compare-managed` for a clean managed run. Use `--write` only
   with a fresh managed run to update the recording.

Both CSV files have no header. Fields are case, visit, X, Y, VX, VY,
draw count, RNG word, parts, defeat and ordinary-update flag. Positions
and velocities are signed, in 1/256 pixels with positive Y downward.
