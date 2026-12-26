# X3 handoff to Zero, suspended loader and fade

In stage 00 of the [first title demo](exit.md), **frame 16242 switches
to Zero**. The initial Y is written twice in the same actor pass. A
frame-end screenshot alone misses the intermediate position. See the
[opening actor](../native-code/x3/x3-shared-03aae9.md), [handoff](../native-code/x3/x3-shared-03ac7c.md)
and [CPU experiment](../../../tools/parity/test_x3_intro_identity.py).

## Which write to follow

The active actor has direct page `$0CC8` with M8 and X8. `$03:AC79`
sets bit one at `$1FFF`. The next stores select `$09DA/$09DB = 04/00`,
write 28 to `$1FD2` and `$09FF` and clear `$1F22`. Command `$80`,
then `$9E`, goes to `$0A7B`. The player with direct page `$09D8`
loads action `$1E`, clears the command and reaches step two. All
12 writes agree in order with the CPU experiment.
BizHawk's write callback reports the next PC. For example, `$03:AC7C`
is the PC logged for the store by `$03:AC79`.

| Frame and observation point | Integer X, Y | X, Y fractions | Vertical velocity word |
| --- | --- | --- | --- |
| 16242 at `$03:AC7C` | 4415, 1711 | `$05`, `$C2` | `$0000` |
| 16242 at `$03:AC9D` | 4464, 1504 | `$05`, `$C2` | `$0000` |
| 16242 after `$04:B5A7` | 4464, 1520 | `$05`, `$C2` | `$0000` |
| 16243 at the end | 4464, 1521 | `$05`, `$02` | `$FFC0` |
| 16244 at the end | 4464, 1521 | `$05`, `$82` | `$FF80` |

The new coordinates replace the integer words and preserve the low
fractional bytes. The correction accepts 1504 + 16 below the word 1536
at `$1E6A`. The subsequent vertical acceleration is `$40`. Dropping the
fraction changes the first fall. From 16242 through 16324 all 996
field comparisons agree at frame end and again on the next main
dispatch. Each pass checks integer and fractional position, velocity,
gravity, both player action bytes, both worker states and `$1F18`.
The order finishes at Y 1703 with the player in action zero,
step two. The test supplies the actor state and the original ceiling
edit before the measured handoff. It does not simulate the whole stage.

## Loader suspensions and spin-loop samples

The task for resource `$81` runs 20 times. The other job
occupies eight grants. From 16244 through 16260 the loader suspends
17 times at `$00:818F`. The [checkpoints](zero.json) record the
cumulative `$00:8187` polls and remaining word at `$FB`. Replay feeds
only those interruption boundaries to the probe. The two return stacks
remain separate. The CPU recovers every remaining count, starting at
6,130 and ending at ten. The two paths `$00:B762` and `$00:B7DD`
account for 392 and 1,175 checks respectively. Without interruptions
the same resource takes three grants. The replay validates the response
to the observed schedule. It does not predict interrupt timing.

The long window has two split visits. On 17666 and 17984 the actor scan
reaches `$00:D970` after the reader returns. Each next frame reaches
`$00:8D72`, then the meter, with the same visit and read counts as the
preceding frame. This narrows the boundary to the object or event scan.
The callbacks do not identify the exact interrupted instruction.

## Meter and forced blank

The observer checked 6,951 writes to selected bus aliases. In
2,106 meter updates from the switch through the last
actor pass, `$03:9011` sets bit seven of 28, `$03:9077` restores 28,
and the indirect store at `$03:90BF` writes 28 again. The instantaneous
value `$9C` includes a flag. Sampling it as a new HP total is incorrect.

At the final player pass the directly observed `$09D9 = 2` bypasses
`$04:80C5`. `$1FD4` is zero, `$1F22` is zero and capacity remains 28.
The [phase-six control](../../../tools/parity/test_x3_title_exit.py)
matches 217 fields across **all 31 fade grants**.
The brightness byte becomes `$80` on 18379 and stays there on 18380.
The title index changes to two on 18381, clearing player phase and HP.
This extends the earlier 13-grant observation.

## Reproduce from private runs

Each window compares an uninterrupted power-on run with another paused
after every frame. BizHawk 2.11 on Linux used BSNESv115+, CX4, Lua 5.4,
muted sound and Xvfb without MIT-SHM. Throttle was on at 100% with
zero frame skip. Every pair agrees on WRAM, VRAM, CGRAM, OAM, APURAM,
PNG bytes and decoded RGBA. The windows overlap. Their 2,336
pairs represent 2,176 distinct frames. The
entire meter window also agrees with the earlier exit trace on the five
domain hashes and PNG bytes. Counts of X11 BadMatch warnings are shown
in continuous and paused order.

| Window | Pairs | Execution callbacks per run | Cross-check | BadMatch | Waterbox mismatches |
| --- | ---: | ---: | --- | --- | ---: |
| meter | 2,152 | 23,419 | Earlier exit capture | 2 / 2 | 0 |
| jobs | 39 | 85,959 | 624 shared WRAM values | 2 / 2 | 0 |
| drop | 99 | 1,415 | 5,049 shared WRAM values | 2 / 2 | 0 |
| fade | 46 | 143 | 1,122 shared WRAM values | 2 / 2 | 0 |

Use a fresh directory outside Git. `$REFERENCE` holds the earlier
[exit pair](exit.md). Configure the project X3 image for the CPU tests.
Run the command without `--capture` for a read-only check. Add `--write`
to regenerate these two documents. Keep every private input, log,
state and image outside Git.

```sh
python -B tools/parity/linux_x3_attract_zero.py --reference "$REFERENCE" \
  --meter "$OUT/meter" --jobs "$OUT/jobs" --drop "$OUT/drop" --fade "$OUT/fade" \
  --capture --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
```

The paired passes measure repeatability and compare selected CPU
effects. They do not establish whole-scene parity with XSharp.
