# X1 Flame Mammoth control review

This is an isolated, serializable model for event `0C` in stages 04 and 11.
The optional module has no new factory or room binding. The existing boss class
and the other stage actors are unchanged.

## Source evidence

The supplied X1 image has SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The local catalog identifies Flame Mammoth. The X1 object table at
`$80:F8F3` resolves through `$80:FA03` to `$87:91A7`.
The optional source test checks the body, both projectile controllers and the
marker tables by hash. It also compares all 96 attack outcomes and the two
30-column damage rows directly against that revision.

- `$87:91BA–9302` retries allocation of the trunk before the 60-update
  wait, shifts X by 64, and uses unsigned boss X minus player X below 128.
  After selector 12 reaches its marker, filling 32 HP on odd updates leaves
  the same clock at 63 for the following delay.
- `$87:939C–9474` launches on selector 1's marker at update 17. Initial
  horizontal velocity is four times the signed pixel displacement. The
  gravity helper at `$82:81E8` subtracts 48 from upward velocity before moving.
  A negative velocity selects fall. Ground contact there starts the 30-update
  player stun opportunity, consumed immediately when eligible. Selector 4
  reaches its marker ten updates later, followed by a 60-update wait.
- `$87:9475–9638` uses the control markers for selectors 13, 5 and 12.
  Oil launches at 40 and ends at 69. Fire attempts occur at 19 of each
  45-update cycle, including failed allocations. The final marker at 44
  starts the 90-update wait. Reversal changes the stage script after the
  marker and a 60-update delay. A second 60-update delay precedes resuming
  an interrupted burst or choosing again.
- `$87:9663–9793` chooses from `$86:C843` unless the player is above
  screen row 112 or fire must resume. Rejected choices consume fresh shared
  random bytes. The two-oil limit scans eight slots. The separate proximity
  override checks only the first physical slot because the next pointer
  already exceeds the comparison at `$87:978C`.
- `$87:9303–9393` applies weapon hits after the action. Columns 13 and 22
  reduce trunk strength on accepted nonfatal hits. A lethal hit switches to
  selector 20 and delegates the shared defeat sequence at `$84:A66D`.
  The refight bypasses the initial clear check and the ordinary stage script.
- Projectile entries `$87:8637` and `$87:86E2` handle immediate fire motion,
  delayed oil travel, puddle contact and ignition, the changing flame contact
  offset and the 180-update burn. Parent defeat takes precedence.

## Host boundary and coverage

Supply eligible weapon overlaps, live projectile-slot observations, terrain
corrections, player status and shared RNG draws at the indicated updates.
Positions use 1/256 pixels. Each individual launch request has integer
coordinates. The host owns allocation, including trunk actor `0E`
(`$82:959D`), trunk attachment and debris, terrain probes, collision boxes,
player damage, room scripts, camera locks, audio, rendering and the shared
defeat completion signal. The body emits trunk commands even after detachment,
as the source does. The host must apply them only to a still-attached trunk.

`X1FlameMammothControlTests` covers the admission and HP clocks, launch and
landing boundaries, decision bands, oil cap and edge override, reversal and
resumption, failed shot slots, trunk loss, defeat, projectile effects and
serialization during a burst. The source receipt uses `XSHARP_TEST_ROM_X1`.
Runtime scene parity,
whole-room progression and interaction with real moving terrain remain open.
