# B188 · Volt Kurageil's detached lower claw

**A normal Buster reflects. The detached claw keeps all 6 HP.** In the
private b278f85d build the same receiver loses 3 HP and the pellet enters
routine 8. The first different weapon response is at the first active
scan. The result remains different on the way back.

These are controlled actor visits from the [upper port fixture](b187-volt-upper.md).
No frame was supplied for R40. The [CPU test](../../../tools/parity/test_x3_volt_claw.py)
expands the original Doppler II foreground, including the scene grid and
collision pointers. It holds the player at offset (−64,48) or (+64,48)
from the core and runs weapons, projectiles and actors in order.
The release, turn, return, latch and removal all run on the CPU.

## Where the normal pellet goes

The control adds a separate, already active column-0 pellet at `$10D8`
for each interception. Its own update covers the last six pixels toward
the claw. The left test fires right, the right test fires left. All
other visits keep the uninterrupted trajectory.

| Visit | Detached record $1318 | Normal pellet result |
|---:|---|---|
| 171 | `$3C:BB80 → $3C:BD57` allocates ID `$1A`, subtype 4 | No claw scan |
| 172 | `$08:CC13` installs descriptor `$D42B`, contact 6, HP 6, row 13 | No claw scan |
| 173 | First movement and first submission | Reflect |
| 218 | Floor contact, outbound counter 46, substate 2 | Reflect |
| 219 | First reverse movement | Reflect |
| 264 | Counter 0, substate 4, dock timer 40 | Reflect |
| 265 and 303 | First and penultimate docking moves | Reflect |
| 304 | `$08:CE64` sets `$7F:CD96` to 1 before the last scan | Reflect |
| 305 | Slot cleared | No claw scan |

On each tested reflection `$08:CDEE` calls `$04:CB74` and the read at
`$04:CF0E` selects **`$06:E667 = $80`** for receiver row 13 decimal,
column 0. The claw keeps HP 6 and zero at `+$30`. The pellet switches
from routine 2 to 4 and sets `+$30=1`. On its next visit the pellet is
in routine 2 with `+$30=2`, reversed X speed of magnitude 1536 and
stored Y speed +768 in 1/256 px. A center distance of 14 pixels in X
still hits on both edges. At 15 it misses. These comparisons use the
**post-motion** claw center. The logical submission uses the earlier
center.

## Which pose belongs to each part

Both lower ports submit assembly `$A1`. The left attachment is at
(4576,564), the right at (4640,564). Image 5 holds on 98–113.
Images 6 through 20 follow in four-visit runs. The release on 171
still submits 20. Image 21 spans 174–203 and 22 through 25 each
hold for four visits. Image 26 starts at 220 and remains through
the last docking visit.

The child starts at (4516,548) or (4702,548). It submits before the
attachment beginning at 173 with image 27, then cycles 42 down to
27. On 264 its pre-motion image is 32. From 265 through 304 it
submits 27. These are sequence indices at `$02:D636`. The engine packs
the lower sequence at offset 19. No pixels were compared.

## Controlled engine comparison

The [compiled test](../../../tools/parity/test_x3_volt_claw_managed.py)
checks both releases at 171, with bearings 13 and 19. It executes
`VoltKurageilShot` spawn with empty frame slots and the local sequence
timing, plus the actual `NativeX3Buster` initialized by the existing
test fixture. On separate trials the test centers the two entities at
173, 219 or 265 and invokes `CheckFirstX3Weapon` directly. At each
interception the 20-pixel receiver accepts the shot, HP goes 6 → 3,
and the pellet changes from routine 2, damage 3 to routine 8, damage 0.
Check the response table for this subtype before generalizing the
reflection to any other weapon or to the core.

A second difference concerns vertical motion. To isolate the direction
rule, the compiled comparison supplies a positive solid query exactly at
218. The US foreground corrects Y by +1 pixel on that visit. With the
same reverse date the native record reaches Y=549 on 264, the controller
Y=548. Then the native stored Y speed `$FFC0` moves **down** 64/256 px
per visit. The controller uses world Y −64/256. The final logical Y at
304 is 559 versus 538, a 21-pixel difference. Both X endpoints agree
at 4546 or 4672. The controller reports Done on 304. The actor's early
exit on Done also deserves a check against the last native scan. This
experiment supplies the impact date and tests the receiver in isolation.
The engine's own terrain lookup, live owner, deletion and draw order
remain outside the comparison.

Run `python -BuP -m unittest -v test_x3_volt_claw test_x3_volt_claw_managed`
with `tools/parity` on PYTHONPATH, `XSHARP_TEST_ROM_X3` pointing to the
pinned US image and `XSHARP_TEST_B2_BUILD` pointing to the test assembly
directory. The private b278f85d build excluded
`X3GravityWellLightTests.cs` after CS0103. The compiled test verifies
the assembly, symbol files and named source files.
