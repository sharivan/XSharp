# B76. Crystal Snail projectile crossings and impact timing

**The crossing projectiles retain the same state as isolated shots.** The first wall-script position differs by 16 pixels from the XSharp controller in both directions. A separate one-pixel difference can change who is captured just before a wall hit.

The [CPU tests](../../../tools/parity/test_x2_snail_crossing.py) use the [B73 room](README.md), DBR $06, and the same volley at visit 7. The main movement controls run the eight projectile slots at $00:D15A with the rest of the room held fixed. The escape comparison runs the complete $00:CE73 passes through 96. Visits count from zero. In the independently requested volleys, step zero is the first scan after reservation.

## Three exact crossings

To test actual overlap, request two volleys via $07:BEC7. Give the body the two positions and facings that launch at (5480,640) toward the right and (5540,640) toward the left. Seed one selects directions 3, 2 and 1 in both cases. Inhibit player contact with $1F1D. The test preserves the room material map and native acceleration. Each control copy keeps just one of the same six slot addresses active.

| Step | Direction | Pair | X | Y | Moves remaining |
|---:|---:|---|---:|---:|---:|
| 6 | 3 | $1318 and $13D8 | 5510 | 635 + 80/256 | 234 |
| 10 | 2 | $1358 and $1418 | 5510 | 623 + 112/256 | 230 |
| 15 | 1 | $1398 and $1458 | 5510 | 602 + 128/256 | 225 |

On every scan from 0 through 98, all 64 bytes of each slot match the isolated copy, including the crossing visits, later impacts and cleanup. The two calls are a deliberate overlap experiment. Their occurrence in a naturally played fight remains unmeasured. Separate seed controls also exercise all four direction rows and both facings. New shots sharing one center do not move or test contact on initialization.

## Ordinary volley with player contact inhibited

| Slot | Wall result | Wall selected | Script 3 begins | Y | Timer stops at | Mode four | Cleared |
|---|---:|---:|---:|---:|---:|---:|---:|
| $1318 | 32 | 33 | 34 | 675 | 216 | 59 | 60 |
| $1358 | 48 | 49 | 50 | 652 | 200 | 75 | 76 |
| $1398 | 68 | 69 | 70 | 615 | 180 | 95 | 96 |

Each wall result first corrects X to 5402. The following visit consumes bit one of +$2B, disables contact and further sweeps, and leaves the timer unchanged. The next starts the impact at X 5394. After 24 more visits the end marker is set. The next visit selects removal, with actual clearing one visit later.

A separate direction-zero shot at (5540,640) reaches the ceiling at step 36. Bit three alone leaves the shot in flight. The floor result arrives at 134 with Y 693 + 80/256 and 106 moves remaining. At 135, the old mask selects floor. At 136, script 2 adds eight to the low Y byte. At 161 the mode changes to four, then the slot clears at 162. Forced combined masks establish priority of floor, positive side, negative side.

## First differences from XSharp snapshot `999a448e`

| Event | Native CPU | Managed source under the same wall result |
|---|---|---|
| Left wall, main volley visit 34 | $02:DAD9 clears bit six. $02:DAE0 subtracts eight from low X. Result 5394 facing left. | `CrystalSnailProjectile.cs` lines 78–79 and 163 choose right and add eight. Result 5410. |
| Right wall, opposing control step 28 | $02:DAB4 sets bit six. $02:DABB adds eight. Result 5613 facing right. | Same branch chooses left and subtracts eight. Result 5597. |
| Player at X 5416, visit 32 | Contact reads incoming X 5401. Horizontal separation 15 misses. After correction X is 5402. The next scan clears eligibility before testing contact. | `CrystalSnailShot.cs` lines 186–197 and 223–225 test after the sweep. At X 5402 separation is 14, an inclusive overlap if the player is eligible. |

The contact experiment keeps the player at Y 687 and inhibits contact until visit 32. At X 5414 and 5415 the CPU accepts capture. At 5416 and 5417 it misses. The radii 8 and 6 agree with `CrystalSnailShot.cs` lines 113–114 and `Consts.cs` line 126. `X2BusterControl.Intersects` lines 119–123 floors both origins and includes equality.

The existing managed test `SolidSpawnIsRejectedAndWallImpactWaitsForFollowingDispatch` in `X2CrystalSnailProjectileTests.cs` expects the reversed wall facing and offsets. Its timing assumptions hold in the native controls. The source comparison concerns positions and state. It does not resolve final graphic placement.

## Ownership and deadlines

* Starting with all three shots in range, only the lowest eligible slot sets $1F55 to eight and requests $96. Removing the earlier slots lets each later shot win in turn. The other shots still integrate and age.
* With the usual B73 input, the first shot captures on 30. The next two still hit the wall on 48 and 68. Their clear dates stay 76 and 96. The first releases on 91, requests nine fragments on 92 and clears on 93. The third continues its own wall script through that breakup.
* With +$37 forced to one and player contact inhibited, all three shots keep moving outside the display window. The 240th move sets mode four. Scan 241 clears all three. A forced counter of one during overlap can still set the latch after mode four. The isolated next projectile scan clears that slot while the latch remains set. This is a diagnostic ordering check. No ordinary room shot in these tests reaches its deadline during a hit.
* At Y 640, centers X 5391 and 5616 fail the initial material check. The adjacent X 5392 and 5615 initialize. A rejected spawn never tests the player.

See the [annotated flight path](../native-code/x2/x2-shared-02da5d.md), [full dispatcher](../native-code/x2/x2-pool-fa37-0b.md) and [side material handler](../native-code/x2/x2-service-08ceb5.md).
