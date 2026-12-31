# B195. Charged releases at the first landing

The [wall study](b195-kaiser-wall.md) measured 27 possible releases with
X at (1857,2735), 11 HP, no armor and no stored shot. Keep the room in
its first combat update, with both clocks starting at zero, a zero seed
and periodic selector zero. The [opening replay](b195-kaiser-engine-missiles.md)
starts with different clocks, a fractional position and less health.

## Contact windows

The packaged test repeats each input through the response or through
14 further visits. It checks the actual charged shot's direction,
position, descriptor and routine, player health and boss health.
At each eligible visit it compares the rectangles of the body and
parts 4, 0, 2 in that order. Stop at the first inclusive hit.

| Release | Outcome | Decisive check |
| --- | --- | --- |
| 183 | Leftward, no Kaiser hit | Destroys the periodic missile on t184 |
| 184–187 | Two damage | Body on t192 for release 187, gap Y = 0 |
| 188–200 | Passes above | First gap Y = 2 on t193, last gap Y = 1 on t205 |
| 201–208 | Two damage | Gap Y = 0 on t206, shot at (1860,2643) on t213 |
| 209 | Reflected by part 2 | Body misses by one pixel on X. Part 2 touches at Y = 2646 on t212 |

The [27 signatures](b195-kaiser-engine-wall.json) contain the 980
rectangle returns at $04:CBAE. In each row the digest covers the visit
and receiver index as bytes, shot coordinates as unsigned words,
signed horizontal and vertical gaps as words, and carry as a byte.
Words are little-endian. The CPU reader checks every carry against the
independent bank $06 descriptor calculation. The packaged test derives
the same gaps from actor and weapon boxes after integer rounding and
checks the live intersection predicate. The comparisons measure the
geometry and the first accepted receiver. They do not count calls
inside the managed collision loop.

## Left release

The original four-receiver study excluded missiles. Following the
response at $04:CF0E also identifies a fifth receiver on this branch.
The periodic missile at $1358 has one HP when X fires on t183. The
next visit reads $06:E4A5 + $00BB, returning nine damage. The missile
stays at (1812,2625) with the defeat flag on the contact visit and
retires on t185. The weapon remains eligible to pierce because the
lethal hit leaves +30 clear. Its routines are 6 on t184 and 2 on t185.
The shot crosses the retirement boundary on t193 and releases on t194.

## Repeat

Set `XSHARP_TEST_ROM_X3` to the private USA image. Run
`python -B -m unittest test_x3_kaiser_wall` from `tools/parity`.
Regeneration uses `python -B test_x3_kaiser_wall.py --write-engine`
and requires the original report to match. The Release filter is
`FirstLandingUsesTheMuzzleAndTheFirstInclusiveReceiver`. It covers
all 27 releases with native slots and seven boundary controls without
them. No new BizHawk playback or full video comparison is involved.
