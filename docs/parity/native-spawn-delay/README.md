# X1 checkpoint collision timing

The last decrement can reopen terrain in the same update. With the recorded checkpoint delays and explicit empty cells, all eight strict-profile traces match the original through entry to the landing animation. Standard X1 enables the terrain check one update later on all eight.

## Checkpoints with the recorded delay and all cells present

Each triple gives the first world check, the first floor bit and the start of the landing pose. Distances are vertical pixels from the checkpoint. The last column compares standard X1 to the original at the end of the first update on which the original checks terrain.

| Stage / point | Delay | Original | x1-strict | x1 | Y at expiry, original / x1 |
|---|---:|---|---|---|---|
| 00/0 | 14 | 14 / 14 / 15 | 14 / 14 / 15 | 15 / 15 / 15 | 111 / 112 |
| 06/0 | 8 | 8 / 18 / 19 | 8 / 18 / 19 | 9 / 18 / 18 | 64 / 64 |
| 06/1 | 8 | 8 / 8 / 9 | 8 / 8 / 9 | 9 / 9 / 9 | 63 / 64 |
| 06/2 | 8 | 8 / 14 / 15 | 8 / 14 / 15 | 9 / 14 / 14 | 64 / 64 |
| 07/0 | 8 | 8 / 20 / 21 | 8 / 20 / 21 | 9 / 20 / 20 | 64 / 64 |
| 07/1 | 18 | 18 / 22 / 23 | 18 / 22 / 23 | 19 / 22 / 22 | 144 / 144 |
| 07/2 | 8 | 8 / 12 / 13 | 8 / 12 / 13 | 9 / 12 / 12 | 64 / 64 |
| 0B/5 | 12 | 12 / 18 / 19 | 12 / 18 / 19 | 13 / 18 / 18 | 96 / 96 |

The two entries that land on the last decrement are 00/0 and 06/1. At t14 and t8 respectively, standard X1 descends one pixel farther. Its next tick clamps to the same height with vertical velocity zero. The original and x1-strict retain +8 pixels per update. In the remaining six, standard X1 starts the landing animation on contact, one visit earlier.

## Why a missing map matters

The only sparse-layout differences with the recorded delays and x1-strict are below. All three foot probes leave a solid cell on the final decrement. The next cell exists with collision code zero in each Sandbox package. The map number is decimal, including the valid map zero. The synthetic sparse case omits every cell of material zero. A dash means no pose transition within the paired test window.

| Stage / point | Old map | Next map | All cells, x1-strict | Sparse, x1-strict | Sparse last Y |
|---|---:|---:|---|---|---:|
| 06/2 | 18 | 131 | 8 / 14 / 15 | 8 / 8 / 9 | 56 |
| 07/0 | 53 | 0 | 8 / 20 / 21 | 8 / 8 / — | 47 |
| 0B/5 | 262 | 203 | 12 / 18 / 19 | 12 / 12 / 13 | 88 |

Player.DoPhysics checks whether the old foot is in a solid block and the next map explicitly reports a nonsolid material. With a missing map, the nullable comparison to false fails. This reproduces an early catch in the sparse harness. The corresponding packaged cells are present.

## Inputs and limits

The 8 checkpoint strips cross two delays, two terrain representations and two player profiles. A zero delay is a separate forced control, including cases that begin embedded in terrain. The original's late pass can detect that floor on t0. The managed t0 is the state after BeginTeleport, before any Tick. These controls do not describe a new route to the checkpoint.

The CPU measurement uses the original foreground, the checkpoint address at $80:E6A4, player entry at $81:8136 and terrain at $81:9D5D. [Action $22](../native-code/x1/x1-shared-8189f0.md) documents the device boundary and the separate active-player test. Each checkpoint seed stops before $81:8246. Tick zero initializes script $47. Subsequent ticks integrate until contact. The next player prologue reads the saved support bit. The harness ends on entry to step 4.

The managed fixture reuses LadderGapPhysicsTests.Probe. Each run creates a fresh player at (128,128), with an integer translation that preserves the map grid. The three-column strip starts one cell left of the checkpoint and extends one row below the expected floor. Every material is checked against $84:90A0, the package layout and the supplied test values. The fixture calls Tick with no keys and animation enabled. It stops at the first SPAWN_END or one update after the normal guarded floor tick. This excludes later animation duration, actor contacts, changing terrain, campaign setup and visual timing.

## Reading the records

Case names in `managed.csv` end in decimal stage, checkpoint, delay, complete-layout flag and strict-profile flag. `native.csv` omits the final two flags because all four managed variants share the same CPU measurement. The columns after the case name are tick, dx256, dy256, vy256, counter, world, support, substate. X and Y are relative subpixels. Down is positive. The world flag is the late terrain call on the CPU and CheckCollisionWithWorld on the managed side. Support is bit 2 of +$2B or Landed. SPAWN and SPAWN_END map to 2 and 4. `comparison.json` separates unpaired ticks from differences between observations at the same tick.

## Reproduction

Set XSHARP_TEST_ROM_X1 to the approved private image. A fresh managed comparison requires .NET 9.

~~~sh
python -B tools/parity/native_spawn_delay.py
python -B tools/parity/native_spawn_delay.py --compare-managed
python -B tools/parity/test_x1_spawn_delay.py --complete
python -B -m unittest discover -s tools/parity -p 'test_native_spawn_delay.py'
~~~
