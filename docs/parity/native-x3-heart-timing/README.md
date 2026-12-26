# X3 Heart Tank acquisition

The stage 01 Heart Tank is compared at the acquisition boundary.
Visit 0 ends the contact pass or the call that starts acquisition.
Each later row samples one item pass or one screen-clock update.
The five inputs provide 460 observations on each side.

| Case | Start HP/max | Side | HP changes | Capacity changes | First free | End HP/max |
| --- | --- | --- | --- | --- | --- | --- |
| heart-partial | 8/16 | SNES CPU | 84, 88 | 84, 88 | 89 | 10/18 |
| heart-partial | 8/16 | XSharp | 85, 90 | 85, 90 | 90 | 10/18 |
| heart-full | 16/16 | SNES CPU | 84, 88 | 84, 88 | 89 | 18/18 |
| heart-full | 16/16 | XSharp | 85, 90 | 85, 90 | 90 | 18/18 |
| heart-last | 30/30 | SNES CPU | 84, 88 | 84, 88 | 89 | 32/32 |
| heart-last | 30/30 | XSharp | 85, 90 | 85, 90 | 90 | 32/32 |
| heart-odd | 8/31 | SNES CPU | 84 | 84 | 85 | 9/32 |
| heart-odd | 8/31 | XSharp | 85, 90 | 85, 90 | 90 | 10/33 |
| heart-capped | 8/32 | SNES CPU | none | none | 0 | 8/32 |
| heart-capped | 8/32 | XSharp | 85, 90 | 85, 90 | 90 | 10/34 |

Differences are counts of unequal visits with the first such visit in
parentheses. The hold compares a single native area flag with the engine
freeze flag. It cannot establish whether every actor or input was serviced.

| Case | HP | Capacity | Hold |
| --- | --- | --- | --- |
| heart-partial | 3 (84) | 3 (84) | 1 (89) |
| heart-full | 3 (84) | 3 (84) | 1 (89) |
| heart-last | 3 (84) | 3 (84) | 1 (89) |
| heart-odd | 3 (84) | 3 (84) | 5 (85) |
| heart-capped | 7 (85) | 7 (85) | 90 (0) |

## Interpreting the boundaries

- In the reviewed X3 image, acquisition tests the low seven HP bits and
  commits the ownership mask before testing capacity. Below 32 it waits
  80 visits, then counts down four visits per award. Capacity changes
  before current HP. The area hold is released on the next visit.
  See [the motion and contact controls](../native-code/x3/x3-shared-01e8ed.md)
  and [the acquisition handlers](../native-code/x3/x3-life-cycle.md).
- In the recorded managed path, HeartTank.OnCollecting calls
  StartHeartTankAcquiring. The X3 profile uses Freeze(84), then Freeze(4).
  The initial counter is zero. HandleScreenEffects checks its threshold
  before incrementing and the callback restarts the counter. The second
  callback does not schedule a separate release visit. HeartTankAcquiringStep
  increments current HP before capacity. The full case checks whether
  both points still reach current HP.
- The last ordinary gain starts at 30. Odd capacity and an additional
  unowned item at 32 are explicit stress inputs. The recorded generic
  callback has no 32-point guard. Normal campaign capacity can be derived
  from a count of distinct Heart Tanks in two-point steps. Item.OnStartTouch
  and GameManager.TryCollect can reject previously collected IDs. These
  tests enter after that decision and do not demonstrate a natural ninth
  pickup or odd capacity.

## Reproduce

1. The native test uses stage 01 event 86 at (5856,1096). Drive the
   camera-column loader, run 14 player-free item passes, then supply a
   standing player at (5856,1095). Run the item scheduler through visit
   91. Only the seven observed CX4 attribute bytes read back prior stores.
   No interrupts, chip execution or player motion are simulated.
2. The managed test reuses PlayerWeaponSchedulingTests, sets the X3
   profile and supplies the same current and maximum HP. Call
   StartHeartTankAcquiring once, then BeginEntityUpdateFrame and
   AdvanceScreenClock once per later visit. This isolates the method and
   its callbacks from collision, campaign inventory, scene updates and
   rendering. The initial recording used existing research assemblies
   and a separately compiled .NET 9 test fixture.
3. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_x3_heart_timing.py`. Add
   `--compare-managed` to execute the .NET fixture. Include `--write`
   only when replacing the recorded result.

CSV rows have no header. Columns are case, visit, HP, capacity and hold
(0 or 1). In comparison.json each first difference gives the visit,
native value and managed value, or null when equal.
