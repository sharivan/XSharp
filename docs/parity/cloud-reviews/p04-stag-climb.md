# P04 and B61 · Stag Final Climb from the suspended wait loop

At display **216** the program resumes an unfinished submission.
The player keeps the coordinates from 215. The [archived XSharp
comparison](../stag-camera-request-fix-autonomous-audit.json) is
already at the coordinates and velocities of 217. The first hold
begins inside the packing loop, before the CX4 command is issued.

## Start with the saved CPU and controller log

The [predictor](../../../tools/parity/native_x2_stag.py) consumes
the [pinned recording](../stag-final-climb-source.json) and USA X2
revision. It takes initial CPU and WRAM state from the archive,
rebuilds stage 04's active map and checks the active extents against
the save. The saved PC is $8102 with the bus at $8101. The Waterbox
CPU thread has the second read half active at stack offset $ED8,
returning to module offset $10EBB8. CPU debt two and the coprocessor
phase agree. Fourteen clocks of the 32-clock absolute load have
elapsed. The next line-225 origin is **13124215884** and the
branch at $8103 is the first saved return PC. The vector starts
18 + 94 = 112 clocks after that origin.

The complete run uses the remaining 3,487 controller states. No
later low WRAM, player position, interrupt PC or wait count drives
the run. Compare the final predictions to all **28,573,696
low-WRAM bytes** across 3,488 samples, including the initial state.
Every byte agrees. The [receipt](p04-stag-climb.json) counts
3,478 player calls, 9,236
submissions, 63,972 components, 11,615,754
CX4 ticks and 214,185 status reads. The transfer sizes
total 3,466,960 bytes. The comparison measures low WRAM.
The instruction times and intervening stores below are predictions.

## First loss of a player call

Player coordinates and speed are in 1/256 pixel units. Positive
vertical velocity points upward. Camera coordinates are in pixels.

| Display | Logic | $09CE | X | Y | VX | VY | Camera | Image timer | $09D6 |
|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|
| 215 | 169 | 255 | 697341 | 310562 | −885 | 1107 | 2560, 1117 | 4 | 6892 |
| 216 | 169 | 0 | 697341 | 310562 | −885 | 1107 | 2560, 1117 | 4 | 6892 |
| 217 | 170 | 0 | 696456 | 309519 | −885 | 1043 | 2560, 1113 | 3 | 20540 |

The second STA $14 at $00:D47E starts at usable clock 346864 on
215. X is $09D8, Y is $0010, A is 24, P is $04 and S is $0132.
The store completes eight clocks into 216. ASL at $00:D480 tests
interrupts at +16. Its final cycle becomes an eight-clock read,
leaving A at 48 on completion at +24. The vector starts at +118.
The program resumes at $00:D481 at +5454 and enters $7E:2680 at
+6634. Two submissions and nine components cost 2,363 CX4 ticks.
The status loops read 13 and 33 times. The task reaches its wait
at +13402. The next player visit is on 217.

One control holds the same PC at the preceding interrupt but moves
the vector on 215 from +134 to +118. The next saved PC becomes
$D482 with vector +116. Both runs miss the same player call. The
only differing low bytes on 215, 216 and 217 are $0014, $0130 and
$02FD respectively. Matching position alone cannot distinguish
the two phases. The older [assisted diagnostic](../stag-camera-request-fix-cadence-diagnostic-audit.json)
matches all 3,487 motion results with reference cadence.

## All nine holds

The entry column gives the previous vector offset. Start and test
are relative to the next line-225 boundary, in usable clocks. The
saved PC is in bank zero. Command means the display of $7E:2680.

| Display | Entry | Interrupted PC | Start | Test | Saved PC | Vector | Command | CX4 ticks |
|---:|---:|---|---:|---:|---|---:|---:|---:|
| 216 | 134 | $00D480 | +8 | +16 | $D481 | 118 | 216 | 2363 |
| 254 | 118 | $00817A | -20 | +10 | $817C | 112 | 253 | 4125 |
| 763 | 130 | $00D38B | +0 | +16 | $D38D | 118 | 763 | 6102 |
| 768 | 116 | $00D3D1 | -10 | +6 | $D3D3 | 108 | 768 | 5266 |
| 1276 | 116 | $00D4EC | +12 | +20 | $D4EE | 122 | 1276 | 3272 |
| 1323 | 122 | $00D44A | +0 | +30 | $D44D | 132 | 1323 | 5878 |
| 1328 | 114 | $009905 | -22 | +16 | $9F3E | 118 | 1328 | 4431 |
| 2041 | 128 | $7E26D4 | +1470 | +1506 | $D2AA | 1608 | 2040 | 4334 |
| 2616 | 124 | $7E26D4 | +2754 | +2790 | $D2AA | 2892 | 2615 | 2362 |

* On 254 the command already finished. The scheduler resumes at
  $817C. On 2041 and 2616 the command ran with NMI masked. The
  restored mask and RTL permit entry after +1514 and +2798.
* On 216, 763, 768, 1276 and 1323 the task needs its earlier
  submission state. The numbers packed before and after the
  interruption are 2+0, 1+3, 4+0, 0+3 and 3+1.
* The only change in $09D0–1E61 on a hold occurs on 1276. A store
  at $D4C7 on 1275 changed $09FF from $12 to $92. The HUD store
  at $D520 on 1276 clears the high bit. $D566 writes $12 again.
  Both samples have 18 HP.
* Displays 244, 2358 and 2367 interrupt the task scan. On 3211
  $1F18 changes from 3 to 4. The load then accounts for 26 further
  returns on 3212, 3215–3228 and 3236–3246. All 29 resumptions
  reach $CEA4 once. An interrupted worker does not imply a repeated
  logic count.

## The first health difference is a separate question

The December 27 movie metrics at 999a448e first differ in health
on 499 and invincibility on 527. Native HP stays at 18 throughout
this recording. The [earlier pipe study](p04-stag-vents.md) tested
each moment independently. Here the control starts at the end of
497, changes only +$33 to 2 and +$02 to zero on **one** nearby
emitter and follows the same input without supplying later player
positions. The controls are hypothetical.

| Display | Native Y and HP | Armed $0D98 Y and HP | $09DA | $0A43 |
|---:|---|---|---:|---:|
| 498 | 876, 18 | 876, 18 | $08 | 0 |
| 499 | 882, 18 | 882, 16 | $08 | 0 |
| 500 | 888, 18 | 882, 16 | $0E | 0 |
| 527 | 911, 18 | 911, 16 | $0E | 0 |
| 530 | 911, 18 | 911, 16 | $00 | 60 |
| 531 | 911, 18 | 911, 16 | $00 | 59 |

The last two columns refer to the armed control. At 499 $08:D9E9
subtracts two, $08:D9FF sets bit seven and $00:D566 acknowledges
the result. $08:C664 sets the hurt action on 500. $08:9A2D sets
invincibility on 530. Arming $0E18 separately preserves HP and
the original player positions through 501. The first control
reproduces the onset of the HP difference, but misses the historical
timer difference by three displays. The engine's damaging object
remains unidentified.

## Marker 76 between live gas scans

The weapon and actor tests on 2055 use the same uninterrupted
visit. The [earlier isolated check](p04-stag-actors.md) records
the historical fixed rectangle at 999a448e. The newer XSharp
revision ec8ed7b1 selects a body from the incoming marker.

1. The lower pipe at $0E18, marker 78, tests the tail $C85F in
   $0E58 with publication 1. Carry is clear at $08:D805.
2. The Morgun at $0E58, marker 76, still holds $C85F at $02:B986.
   The incoming marker is $43. By $02:B989 the body is $C823 and
   publication is zero. This remains true after movement at
   $02:B98E. Its origin is (2648 + 16/256, 298 + 200/256).
3. X at (2653,344) misses this body. $02:B992 starts the weapon
   check. ID $03 at $10D8 stays at (2628,331) but its descriptor
   advanced to $B68C. It wins for damage eight. The second shot,
   ID $06 at $1118, has moved from (2622,333) to (2616,333).
4. The upper pipe at $0ED8, marker 77, overlaps the body with
   carry set. Publication is zero so gas continues. The earlier
   actor slot is already empty at this comparison on 2056. This
   explains why the prior-sample control previously found a
   candidate one display later.

Retaining only $B688 at the weapon-to-actor boundary leaves the
Morgun alive through 2055. The same shot moves left eight and
kills it on 2056. Without that shot the published tail survives
through 2057. Its center (2659,270) and the gas center (2658,295)
differ by 25 vertically for combined radius 21. Raising the pipe
three pixels still misses. Raising it four queues ignition. A
separate control restoring +$3B to 1 on the retiring body just
before the later scan also queues ignition. Both controls enter
the 90-count burn on 2056. Neither ignition occurs here in the
recording.

## Simultaneous contact controls

The [slot-order probe](../../../tools/parity/native_x2_stag_contact.py)
uses the two active weapons. On a separate fork move the second
weapon before its update to (2646,299). It reaches (2640,299)
on the body. Change the player's starting Y by −14. All three
slots remain active at the start of their normal updates.

| Test after weapon motion | Scanned shots | Winner | Response address | Damage |
|---|---|---|---|---:|
| Both eligible | $10D8 | $03 | $06:F4CB | 8 |
| First +$30 set | $1118 | $06 | $06:F4CE | 5 |
| Swap the two records | $10D8 | $06 | $06:F4CE | 5 |
| First still $B688 | $10D8 then $1118 | $06 | $06:F4CE | 5 |

Before the weapon scan, the player's $A153 and body $C823
rectangles separate by 13 and 30 in integer centers. Both are
equal to the sums of the radii. $08:D963 accepts the corner.
HP is already $91 at $02:B992. X finishes 2055 at 17 HP in
action $08 and starts the hurt action $0E on 2056. The same
order holds with the original second shot left at its recorded
position. The two extra controls below separate each axis.

| X and Y after movement | CPU | Entity.CheckTouching | Closed sides at floored origins |
|---|---|---|---|
| 2653, 331 | Miss | Miss | Miss |
| 2653, 330 | Hit | Miss | Hit |
| 2654, 330 | Miss | Miss | Miss |
| 2652, 329 | Hit | Hit | Hit |

The [compiled comparison](../../../tools/parity/test_x2_stag_contact.py)
supplies the same player and actor rectangles to the generic
Entity methods. These compare individual parts after flooring
their origins. Testing closed sides on both boxes admits the
corner. At ec8ed7b1 Morgun enables touching after its initial
visits. The control isolates rectangle eligibility. It does
not run the engine's complete spatial query or damage callbacks.

The last weapon variant also crosses a timing boundary. On
2055 the store at $00:812B starts 30 clocks before line 225 and
finishes two clocks after it. The boundary sample still reads
$09CE = $FF. The next instruction sees zero. The vector on 2056
starts at +126 with return $8130 and reaches the player once.
A rule based solely on the sampled latch would add a false hold
in this synthetic branch.

## Reproduce

Run `python -m unittest test_x2_stag test_x2_stag_contact` in
`tools/parity`. Set `XSHARP_TEST_SCENE_DIR` and
`XSHARP_TEST_ROM_X2` for the private replay. Set
`XSHARP_TEST_CLOCK_BUILD` for the compiled comparison.
`python native_x2_stag.py` checks the public files. The
`--private` option accepts the recording root. Visible layers,
the full XSharp actor pass and the missing autonomous hold in the
historical build require separate checks.
