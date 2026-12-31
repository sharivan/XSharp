# P04 · X3 Tornado Fang wall effects

The original [drill control](p04-x3-drill-debris.md) checked 16,132
same-plane pairs. Adding dash dust, wall dust, wall kick flashes, dash
sparks and recoil sparks exposed a further 10,570 pairs on the same
unassisted replay. At `df235529d` all three new packaged assertions
failed. The two wall effects had no defined queue, and their order after
reusing a lower slot followed their creation order.

## Live queues

The [CPU probe](../../../tools/parity/test_x3_wall_effect_order.py) follows
the US X3 recording over 864–873. At `$03:8EB3`, the charged drill
`$10D8` is in queue zero. At 865, the first wall puff `$1858` enters
queue two. At 869 the second puff `$1878` follows. At 871 and 872 the
kick flash `$1898` comes last in that queue. The three effects have
selector `$10`, sheet `$17` and OBJ priority two. The puffs had drawn
over the held drill since 865. The game submits the drill first and
paints it in front. The wall actors now retain their original slots,
so the lower slot also wins a tie within the list.

| Packaged trace | Equal pairs | Different | Unavailable |
| --- | ---: | ---: | ---: |
| Before, end of task | 17,216 | 1,298 | 8,188 |
| Before, live lists | 23,524 | 3,178 | 0 |
| After, end of task | 18,514 | 0 | 8,188 |
| After, live lists | 26,702 | 0 | 0 |

The [full CPU check](../../../tools/parity/test_x3_drill_live_order.py)
compares all 2,035 inputs with the 2,036 recorded states and retains
the earlier 16,132 pairs separately. It finds 1,350 wall dust records,
950 dash dust, 96 dash sparks, 17 recoil sparks and three kick flashes.
All 2,416 positions, sheet numbers, subtypes, image selections and
visibility flags match. Hidden objects account for 103 unavailable
priority comparisons. The two sparks and the flash expose their own
116 script and timer observations. Older traces lacking the spark
projection only support 2,303 image comparisons and no script clocks.
The check measures submitted actors and leaves final pixel comparisons
to the separate video test.

## Reproduction

With the private X3 US ROM, recordings, BK2 directory and packaged
assets configured, export just `Tornado Fang.bk2` through
`PackagedMovieTraceTests` using the original slot allocator and no
capture clock. Point `XSHARP_TEST_X3_TORNADO_TRACE` at that trace.
Run `python -B -m unittest test_x3_drill_live_order test_x3_wall_effect_order`
in `tools/parity` and run
[`X3WallEffectOrderTests`](../../../XSharp.Tests/X3WallEffectOrderTests.cs)
for the two allocation modes and slot reuse.
