# P04 • X3 firing pose after horizontal recovery

The [landing comparison](../native-x3-catfish-landings/README.md)
leaves two intervals with image 27 on the CPU and 36 in the managed
air presentation. Both intervals start when Frost Shield loses its
attachment. Holding the incoming firing timer longer fixes the later
poses. It leaves all 27 of these initial differences unchanged.

| Frost Shield | Request | First fall | Last fall | Landing | Weapon mode before release | Velocity on first fall |
|---|---:|---:|---:|---:|---:|---:|
| Steering exit | 4116 | 4117 | 4129 | 4130 | 6 | −64 |
| Recovery expiry | 5384 | 5385 | 5398 | 5399 | 2 | −512 |

Velocities are signed vertical 8.8 values in CPU units, positive
upward. Each last fall already includes the floor correction.

## CPU control and weapon attachment

[Four ROM tests](../../../tools/parity/test_x3_fall_selector.py)
exercise the player and weapon passes over a fixed stage 01 view.
A separate [recording test](../../../tools/parity/test_x3_catfish_fall_recording.py)
starts the actual stage 05 tasks at 4116 and 5384. The unmodified runs
check every low-WRAM byte over 16 and 17 observations. Two variants
reuse the same scheduler waits and inputs, then compare only the
specified outputs. No ROM is modified.

* $04:8B84 clears vertical speed on recovery entry. Steering at
  $04:8BC0 can end that visit immediately. The other exit carries
  −448 from earlier moving recovery visits.
* $04:8BB7 sets bit two of player +$87 before requesting fall.
  $04:84F7 consumes the bit. $04:84FB selects $57 directly, skipping
  both the speed initializer at $04:84F0 and the ordinary selector
  at $04:8505. The resulting pointer is $3F:CF2A. The low seven
  bits of $09EF read 27. The four-tick cell advances once that
  same visit.
* The weapon decrements its own word timer at $01:BC09, then
  increments player +$50 at $01:BBF1. The [socket lookup](../native-code/x3/x3-pool-f7a8-0b.md)
  masks off image bit seven. $39:9000 indexed by 27 gives zero.
  $01:8C42 returns carry set, so $01:BBF7 takes the release path.
  Primary mode ten follows with no new displacement.

Replacing only the incoming selector $57 by $07 at $04:B8F4 binds
$3F:CFF2 and image 36. The position, velocity, action and image
ticks still match. The socket now indexes displacement 30 and
returns carry clear. Its offset from the player is 23 pixels on
the facing side and seven up. The parent stays attached. On 4130
its timer is 112 and player +$50 is 33. On 5399 these values are
298 and 21. The original visits have parent timers 125 and 312,
with player +$50 at 20 and seven respectively.

Clearing the marker before $04:84EC also changes the initial
velocity on the second exit. The ordinary selector is $05 and
the first image is 34. $04:84F0 discards the retained speed.
On 5399 the altered player is still falling at Y 1150, while
the original is landing at 1167. This isolates the extra effect
of the earlier branch.

## Managed observation

The [managed test](../../../tools/parity/test_x3_catfish_managed_fall_selector.py)
uses the same .NET 9 `999a448e` player and shield controls as the
landing comparison. A supplementary observation runs after each
step. It compares the actual air row with a second lookup from
the same state, making `SelectedWeaponId` null only during that
lookup. The observation restores the selected ID immediately and
verifies the original result, position, velocity, dash state,
firing timer and charge game. It does not call weapon switching,
tick a second time or send a new input.

In `PlayerBusterCharge.cs`, `UsesX3DashRecoveryFallRow` requires
a null selected special weapon. In `PlayerX1AirPresentation.cs`
the flag suppresses the shooting variant of the current air cell.

| Observation | Frost Shield selected | Null during lookup |
|---|---|---|
| Recovery flag in the managed getter | false | true |
| Generic row and cell | ShootFalling 4 | Falling 4 |
| Generic image | 36 | 27 |
| Remaining ticks | native value | native value |
| Charge game | X3 | X3 |

The change is confined to exactly 4117–4129 and 5385–5398 on the
ordinary and timer-adjusted runs. Of 94 air observations, 54 change
and 40 stay equal. Controls include the subsequent jump and ordinary
fall, plus two starts directly in fall without the dash history.
`TryGetMotionGunOrigin` returns the same position in both lookups.
Its X3 path promotes a neutral air image to the firing index first.

The dedicated `FrostShieldGunPose` query is different. Supplying
the previous horizontal dash flag yields 27 on the first falling
visit. Without it the same query yields 36. The attached weapon
uses the former result on release, as verified in the [air dash
test](../native-x3-catfish-managed-air/README.md). The forced CPU
row that keeps the parent attached is a sensitivity test. It is
not an observed delayed release by the managed weapon. The tests
compare controller data and omit rendering.

## Reproduction

Apply the landing controls first. The first module needs
`XSHARP_TEST_ROM_X3`. The second adds `XSHARP_TEST_X3_CAPTURES`
for the private Frost Shield data. The third also uses
`XSHARP_TEST_X3_WALL_MANAGED` for the trusted test build.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_fall_selector
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_fall_recording
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_fall_selector
```
