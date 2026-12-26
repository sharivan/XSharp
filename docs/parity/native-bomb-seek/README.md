# X3 Parasitic Bomb steering and target retention

The seven controlled trajectories contain **91 paired weapon visits**.
Position differs on 84, velocity on 56
and selected target on 14. The last column gives the first
visit where the two implementations choose different targets. An en dash
means the field agreed throughout that path.

| Path | CPU t→slot | XSharp t→slot | First position | First velocity | First target |
| --- | --- | --- | ---: | ---: | ---: |
| empty | 0→0 | 0→0 | 1 | 1 | – |
| single | 0→0, 4→1 | 0→0, 4→1 | 1 | 1 | – |
| later | 0→0, 8→1 | 0→0, 8→1 | 1 | 1 | – |
| farFirst | 0→0, 4→1 | 0→0, 4→2 | 1 | 1 | 4 |
| nearFirst | 0→0, 4→1 | 0→0, 4→1 | 1 | 1 | – |
| retired | 0→0, 4→1 | 0→0, 4→1, 8→2 | 1 | 1 | 8 |
| coincident | 0→0, 4→1 | 0→0, 4→1 | 1 | 1 | – |

Slot 0 means no lock. Slot 1 is the first eligible address in the two-slot
fixture ($0D58). Slot 2 is the next ($0D98). Positions and velocities below
are in 1/256 pixels with Y increasing down.

| Path | t | CPU position, velocity, slot | XSharp position, velocity, slot |
| --- | ---: | --- | --- |
| empty | 1 | (32768, 28672), (0, 0), 0 | (32814, 28486), (46, -186), 0 |
| empty | 4 | (32768, 28672), (46, -186), 0 | (33149, 28027), (135, -135), 0 |
| empty | 5 | (32814, 28486), (46, -186), 0 | (33302, 27912), (153, -115), 0 |
| farFirst | 4 | (33682, 29128), (914, 456), 1 | (34038, 28162), (1024, 0), 2 |
| nearFirst | 4 | (33792, 28672), (1024, 0), 1 | (34038, 28162), (1024, 0), 1 |
| retired | 8 | (37338, 30952), (914, 456), 1 | (36727, 29031), (818, -614), 2 |
| later | 8 | (33820, 28570), (914, 456), 1 | (34573, 28237), (914, 456), 1 |

## What to check in the controller

* At $01:9835, a carrier without a lock attempts a scan on each fourth
  visit. Failure advances the angle once, halves signed speeds and jumps
  to $01:979C. It skips movement and pose advancement on that visit.
  The three intervening visits use the existing velocity. The historical
  XSharp OnThink increments angle and moves on each targetless visit.
* A successful scan uses $01:9927. The comparisons at $01:99C7 and
  $01:99CF leave the list offset at zero for ordinary distances. The
  historical FindTarget uses Improves if either absolute difference falls.
  Compare farFirst against nearFirst and coincident before changing order.
* After lock, $01:987D uses the original address on each fourth update
  without rescanning. In retired its old coordinates stay in memory.
  ValidTarget lets the historical managed controller choose the new enemy.
  An additional CPU control writes different coordinates at the same
  address and observes a new heading despite an ineligible mode.
* Independent no-target runs measured entry into termination. Seek reports
  **180 CPU / 180 managed**, Anchor
  **241 CPU / 240 managed**. The first native
  Anchor visit at $01:98C2 initializes the latch before countdown begins.
  The CPU signal is $01:99EF switching to mode $0A. The managed signal is
  MarkedToRemove. The later pool cleanup is outside these counts.

## Controlled inputs and replay

1. Supply one overlap at (128,112), VX +3 pixels per update, fixed camera
   origin (0,0). Run $04:CB74, attachment and the weapon walker. Earth
   Commander gives Seek and Wall Cancer gives Anchor. Time zero is the
   transition to carrying after the wrap animation. The CPU supplies
   eligible row-three targets without advancing their controllers.
2. Far is (208,144) and near is (144,112). Empty omits both. Single
   provides far in the first slot. Later activates that slot before t5.
   Retired disables it and activates near in the second before t7.
   FarFirst and nearFirst vary insertion order. Coincident uses far twice.
3. The historical .NET 9 fixture uses prebuilt XSharp assemblies, an
   isolated Receiver, TryAttach and OnThink. Entity indices preserve
   insertion order. A synthetic pose program changes phase at update 27.
   The two signed movement arrays already compiled as Pull and Speeds
   supply the 64 words at $06:E10E and the 64 words at $06:E18E. No art,
   player route, target physics, subsequent damage or rendering is tested.
   Rolling terrain has separate CPU controls in test_x3_weapon_pool_gaps.
4. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_bomb_seek.py` to replay the CPU against
   recorded managed inputs. Add `--compare-managed` for fresh managed
   execution. Only add `--write` when updating the recording.

CSV rows have no header. Trajectories store case, t, X, Y, VX, VY and
target slot. Each lifetime case stores only case and first termination t.
