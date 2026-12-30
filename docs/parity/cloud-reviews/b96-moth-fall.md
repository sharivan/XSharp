# B96 · Camera height changes the life of a falling Pararoid part

**The first released limb can retire on visit 33, 34 or 37.**
All three outcomes use the same X2 USA instructions and integer
world origin. Count the first release as visit one.

## Controlled CPU comparison

The [test](../../../tools/parity/test_x2_moth_fall.py) starts from
the existing aligned first room and supplies one released
`$15/06` slot at `$0E18`. It sets (2912, 406) and a selected
fraction of a pixel in Y, holds camera X at 2816 and sets the
parent request byte to one. The limb's local action and +`$37`
start at zero. Two nonzero velocity words check that the release
clears them. Each visit starts at `$04:8DF4` with D equal to
the slot, DBR 6 and byte indices. X holds the lifecycle byte.
This control tests motion, bounds and priority submission directly.
It supplies no incoming player, shot or arena timeline.

| Initial Y fraction in 256ths | Camera Y | Visit 33 screen Y | Retirement visit |
|---:|---:|---:|---:|
| 0 | 256 | 290 + 64/256 | 33 |
| 64 | 256 | 290 + 128/256 | 33 |
| 64 | 258 | 288 + 128/256 | 33 |
| 64 | 259 | 287 + 128/256 | 34 |
| 224 | 259 | 288 + 32/256 | 33 |
| 64 | 286 | 260 + 128/256 | 37 |
| 0 | 286 | 260 + 64/256 | 37 |

The adjacent rows at camera 258 and 259 isolate one pixel of
scroll. The two rows at camera 259 isolate the earlier subpixel
value. At camera 286 a zero fraction yields screen Y=286 on
visit 36 and 295 on visit 37. This reproduces the timing of
the [aligned teardown](../../../tools/parity/test_x2_pararoid_teardown.py).

## Three distinct tests

1. The [release action](../native-code/x2/x2-shared-048f7b.md)
   at `$04:8F7B` increments +`$37`, clears the two velocity words,
   and selects acceleration 64. It enters `$04:8F8D` immediately.
   The saved Y velocity is `−64 × n` and world Y in 256ths is
   `406 × 256 + initial_fraction + 32 × n × (n + 1)`.
2. After integration, `$00:D813` uses 16-bit A to compare the
   biased integer coordinates. X stays inside [−64, 320).
   The upper endpoint 288 of [−64, 288) in Y sets carry and
   `$04:8F9B` calls `$00:DB5C`. This retires the slot.
3. The common tail `$04:914E` still runs. With +`$37` set and
   the initial clock 210, only even visits call `$00:D859`.
   Its Y interval is [−16, 240). At camera 256 with fraction 64,
   visit 26 still adds the word `$0E18` at `$07C0` at screen
   Y=238. Visit 28 reaches the range check and writes no word.
   The slot remains allocated until visit 33.

These are per-visit CPU controls. A queue entry still has to pass
the [command's component tests](b95-moth-parts.md) before it can
advance the object cursor. No display output was inspected.
