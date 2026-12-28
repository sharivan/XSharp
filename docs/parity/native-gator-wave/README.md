# X2 Wheel Gator arena and shoulder timing

The stage 08 checkpoint 3 CPU run first reaches the arena service on gameplay
pass 203. The first movement is on 204, while the final door still owns the
player. Admission follows on 349. Both the door and the arena run before the
body on that pass. See [door](../native-code/x2/x2-pool-f59a-07.md),
[oscillator](../native-code/x2/x2-wheel-gator.md) and
[body](../native-code/x2/x2-actor-3c.md) for the instruction listings.

## Measured branches

The .NET fixture drives `WheelGatorArena.OnThink` with a real player and boss
from a device-free host. It initializes the control once, as in `OnSpawn`.
The **approach** control gives it every subsequent native service visit. The
**crossing** case sets only the player's crossing flag and the **waiting** case
keeps only the owner inactive. Each gate is released before the call on 349.
These are controlled schedules. No XSharp level or game movie is played here.

| Case | Passes | Different rows | First difference | Ring differences | Landing differences |
| --- | ---: | ---: | ---: | ---: | ---: |
| gator2-approach | 476 | 0 | none | 0 | 0 |
| gator2-crossing | 146 | 146 | 204 | 140 | 116 |
| gator2-waiting | 146 | 146 | 204 | 140 | 116 |
| gator2-held | 50 | 0 | none | 0 | 0 |
| gator2-three | 50 | 0 | none | 0 | 0 |
| gator2-four | 50 | 46 | 684 | 46 | 11 |
| gator2-five | 50 | 0 | none | 0 | 0 |
| gator2-swap | 50 | 46 | 684 | 46 | 11 |

Each pair below reads CPU / managed. Height is the oscillator in units of 1/256
pixel. The ring sample is an unsigned byte. The probe at (3867,1492) tests the
same projected landing independently of whether the host permits movement.
The CPU route's actual player Y agrees with this projection from 293 onward
through the measured switch paths. The full checkpoint test verifies this
separately. WheelGatorSmoke expected Y=1472 at the time of this comparison.
The [current room test](../x2-gator-room.md) checks Y=1469 on admission.

| Case | Pass | Delay | Cursor | Height | Sample | Landing Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| approach | 349 | 0 / 0 | 92 / 92 | 65071 / 65071 | 253 / 253 | 1469 / 1469 |
| crossing | 349 | 0 / 0 | 92 / 126 | 65071 / 65581 | 253 / 0 | 1469 / 1472 |
| waiting | 349 | 0 / 0 | 92 / 126 | 65071 / 65581 | 253 / 0 | 1469 / 1472 |
| four | 680 | 4 / 4 | 72 / 72 | 63607 / 63607 | 249 / 249 | 1465 / 1465 |
| four | 684 | 4 / 0 | 66 / 64 | 63535 / 63519 | 248 / 248 | 1464 / 1464 |
| four | 705 | 0 / 0 | 24 / 22 | 64039 / 64107 | 248 / 249 | 1464 / 1465 |
| swap | 705 | 0 / 0 | 24 / 22 | 64039 / 64107 | 248 / 249 | 1464 / 1465 |

## Order and controls

- The CPU initializes the arena at 203. Its first two motions each start at
  speed 48 and subtract three. Keep the phase changes at both 204 and 205.
- On 540 the arena runs before the boss requests a pulse. Present that request
  to the arena on 541. The control changes to profile zero on 604.
- After this aligned prefix, press L on 680. **held** holds it through 687.
  **three**, **four** and **five** release it immediately and press it again
  on 683, 684 or 685 respectively. **swap** uses R on 684 as its second edge.
- The native player checks the switch delay at `$08:BECC`. A countdown of
  one becomes zero with an immediate return. The later `$05:863D` gate can
  consume that same pass's pressed bits and reset the delay to four. Player Y
  correction still runs. In the measured host, the arena checks its local
  delay before decrementing. Track the earlier player visit separately, since
  omitting one countdown also changes eligibility.

## Reproduction and limits

From the repository root, supply the configured original X2 USA image and run
`python -B tools/parity/test_x2_gator_wave.py` for the complete CP3 path. It
uses the decoded foreground, HP 16 and seed $634B. Pass zero starts at the first
normal $D2=4 visit. Hold Right on 20 through 97 inclusive, then leave movement
neutral. The test models task boundaries, video queue consumption, NTSC status
and an idle coprocessor. It retains CPU writes to the 128 wave bytes and uses
blank device output for the presentation copy. No pixels or VBlank duration
are inferred.

`python -B tools/parity/native_gator_wave.py` checks a shorter paired service
replay against the recorded managed rows. Use `--compare-managed` to run a
fresh .NET comparison. The CPU checkpoint test checks each reduced row against
the player and arena calls, with projection and request timing as above.
The fixture supplies mapped shoulder inputs and the observed request visit.
It excludes host physics, asset loading, boss decisions and rendering.

The columns of [managed.csv](managed.csv) are case, t, pressed, delay, cursor, phase, profile, height256, velocity, sample, landing, wave, then
eight signed little-endian words from SHA-256 over the 128 logical samples
ordered left to right. Each corresponds to two adjacent pixels. The phase is
the native byte offset or twice the managed step index. The wave column means
a request is outstanding when the arena returns. [comparison.json](comparison.json)
binds this measurement to its source inputs and the cartridge revision.
