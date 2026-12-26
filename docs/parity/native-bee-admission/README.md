# X1 highway Bee Blader admission

The two type 3, ID `$22` records are event 40 at `$85:841A` and event 48
at `$85:8459`. The first record selects deck 0 at (2804, 320), the
second deck 1 at (3444, 320). This comparison covers the reservation,
initialization, first rotor request and beginning of descent. The
[rotor listing](../native-code/x1/x1-pool-f3cf-1f.md) also covers its
later use. See [deck impacts](../native-bee-capacity/README.md) for
the separate wreck comparison.

12 of 32 cases agree on every sampled field. Each pair
below gives USA 1.0 first, followed by the recorded .NET run. Visit 0
is the camera scan. Visit 1 is the first opportunity to update the
body. A dash marks an event absent from this short interval.

| Deck | Control | First difference | Rotor visit | Phase 4 | First motion |
| --- | --- | --- | --- | --- | --- |
| 0 | recorded | Match | 1 / 1 | 14 / 14 | 15 / 15 |
| 0 | front | Match | 1 / 1 | — / — | — / — |
| 0 | threshold | Match | 1 / 1 | 3 / 3 | 4 / 4 |
| 0 | early | Visit 1, phase 2 / 4 | 1 / 1 | 2 / 1 | 3 / 2 |
| 0 | last | Match | 1 / 1 | — / — | — / — |
| 0 | actorsFull | Match | — / — | — / — | — / — |
| 0 | effectsFull | Visit 1, phase 0 / 2 | — / — | — / — | — / — |
| 0 | retry | Visit 1, phase 0 / 2 | 2 / — | — / — | — / — |
| 0 | retryLate | Visit 1, phase 0 / 2 | 3 / — | — / — | — / — |
| 0 | equal | Visit 1, phase 2 / 4 | 1 / 1 | — / 1 | — / 2 |
| 0 | past | Visit 0, slot 3688 / 0 | — / — | — / — | — / — |
| 0 | enter | Visit 0, slot 3688 / 0 | 1 / — | — / — | — / — |
| 0 | leave | Visit 1, slot 0 / 3688 | — / 1 | — / 1 | — / 2 |
| 0 | leaveOnRetry | Visit 1, phase 0 / 4 | — / — | — / 1 | — / 2 |
| 0 | lastTop | Match | 1 / 1 | 2 / 2 | 3 / 3 |
| 0 | pastTop | Visit 2, phase 2 / 4 | 1 / 1 | — / 2 | — / 3 |
| 1 | recorded | Match | 1 / 1 | 15 / 15 | 16 / 16 |
| 1 | front | Match | 1 / 1 | — / — | — / — |
| 1 | threshold | Match | 1 / 1 | 3 / 3 | 4 / 4 |
| 1 | early | Visit 1, phase 2 / 4 | 1 / 1 | 2 / 1 | 3 / 2 |
| 1 | last | Match | 1 / 1 | — / — | — / — |
| 1 | actorsFull | Match | — / — | — / — | — / — |
| 1 | effectsFull | Visit 1, phase 0 / 2 | — / — | — / — | — / — |
| 1 | retry | Visit 1, phase 0 / 2 | 2 / — | — / — | — / — |
| 1 | retryLate | Visit 1, phase 0 / 2 | 3 / — | — / — | — / — |
| 1 | equal | Visit 1, phase 2 / 4 | 1 / 1 | — / 1 | — / 2 |
| 1 | past | Visit 0, slot 3688 / 0 | — / — | — / — | — / — |
| 1 | enter | Visit 0, slot 3688 / 0 | 1 / — | — / — | — / — |
| 1 | leave | Visit 1, slot 0 / 3688 | — / 1 | — / 1 | — / 2 |
| 1 | leaveOnRetry | Visit 1, phase 0 / 4 | — / — | — / 1 | — / 2 |
| 1 | lastTop | Match | 1 / 1 | 2 / 2 | 3 / 3 |
| 1 | pastTop | Visit 2, phase 2 / 4 | 1 / 1 | — / 2 | — / 3 |

## Controls

- `recorded` reads the first 19 consecutive player X positions and the
  two initial actor fractions from each USA Rev 1 clip in
  [bee-blader.csv](../x1-intro/bee-blader.csv). The native tests verify
  the corresponding body phase, position and horizontal camera limits.
  The cartridge under test is USA 1.0. The traces contain no controller
  replay. They hold the camera fixed after crossing the placement strip.
- `front`, `last` and `actorsFull` use a rightward camera step at Y=256,
  with player X held 148 pixels before the marker. Preoccupied actor
  and effect counts are 0/0, 14/30 and 15/0 respectively.
  `effectsFull` holds 31 effects. `retry` and `retryLate` free the last
  slot just before visit 2 or 3. Occupied records are inert.
- `threshold` and `early` put the player at marker X minus 128 or 127 on
  visit 1. These controlled jumps isolate when the wait check begins.
  `lastTop` and `pastTop` compare camera tops 304 and 305 after the
  body moves to Y=240. The near window includes relative Y of -64.
- `equal`, `past`, `enter` and `leave` use a synthetic upward scan from
  Y=353 to 352. Player X at scan and visit 1 is respectively equal/equal,
  +1/+1, +1/equal or equal/+1 relative to the marker. `leaveOnRetry`
  keeps X equal for the first full-pool attempt and places it one pixel
  beyond for the second. These are controlled inputs. Reachability from
  ordinary highway play has not been established for these camera heights,
  jumps or saturation cases.

## Decision order

1. `$80:DC4C` reserves an actor. The first body visit reaches
   `$82:B8E9` through `$80:D546`. The integer X comparison rejects a
   player strictly beyond the marker. `$82:8387` clears both the actor
   header and its placement flag. Equality goes to the rotor allocator.
2. `$82:82D3` needs a zero **word** at one of 31 effect slots. On
   exhaustion `$82:B8DC` resets the phase to zero, preserving the
   placement and original Y. The next visit samples player X again.
   On success the actor and child point at each other. The full pass
   reaches the new rotor later on the same update. The rotor copies the
   body coordinates only on its next attached visit.
3. Initialization leaves phase 2 and Y=240. A subsequent visit inside
   the near window advances to 4 only when player X is strictly greater
   than body X minus 128. The first movement is 1512 subpixels on the
   following visit. The two recorded starts enter 4 at visits 14 and 15.
4. To diagnose a difference, inspect `CameraEventSpawner.Scan`,
   `BeeBlader.CanSpawnFromProximity`, `OnPostSpawn` and `OnThink`.
   Sampling at reservation or post-spawn precedes the player's movement.
   The initial `BeeBladerRotor.Emit` call and the first motion check need
   separate observations. A failed request can leave a live actor without
   a rotor. Compare the later free count and recheck of player X.

## Measurement boundaries

The fixture sets the X1 profile and original slot mode, uses the two
registration values from the boss module, then runs the camera observer,
spawn completion and the body's real `PreThink` and `DoFrame` callbacks.
The player is repositioned between those callbacks. The first player
position also applies at spawn completion. Resource metadata is prepared
without rendering. The comparison counts the managed child's reservation
and parent address. The child stays queued and receives no managed tick.
The CPU tests separately exercise the child and verify its preserved
fractions and speeds. No whole-stage, weapon, contact-damage, camera
motion or visual parity is claimed.

[Native rows](native.csv) include the header. [Managed rows](managed.csv)
use the same column order without a header. Slot addresses are decimal
and zero means absent. Body X and Y are in subpixels, 256 per pixel.
Counts are free records after the callback. [Inputs and outcomes](comparison.json)
include player X for every sample, camera coordinates, capacities,
first differing fields, source hashes and the cartridge identity.

Run `python -B tools/parity/native_bee_admission.py` to repeat the native
half and check the existing record. Use `--compare-managed` to repeat the
.NET half and append `--write` only to replace the historical observation.
