# P01 · X2 USA · Two interrupted player updates in Begin with Neons

## Same-input replay

Use the [paired recordings and unassisted traces](p01-x2-moth-submissions.md#reproduction).
With Pillow installed, run the following command once for each of
`neons`, `burner` and `slope`, setting the video directory and trace for
that movie. The optional task directory contains the per-movie
`tasks.csv` and `scene-memory.bin` produced by
[the scheduler observer](../../../tools/parity/x2_stage_task_clock.py).

```sh
python -B tools/parity/x2_movie_submissions.py "$VIDEO" --movie "$MOVIE" \
  --trace "$TRACE" --tasks "$XSHARP_TEST_X2_TASKS"
(cd tools/parity && python -B -m unittest test_x2_movie_submissions test_x2_stage_task_clock)
```

The [offline check](../../../tools/parity/x2_movie_submissions.py)
compares successive values of `$09CC` modulo 256. On these three
recordings every increment requires a `$CEA4` call and every call
requires an increment. The engine supplies its own dispatcher counter.
The initial state has no preceding update. Missing counter values
make that transition unavailable. The display number, READY visibility
and raw engine frame cannot supply it. With task observations enabled,
the entire low WRAM stream and all shared `$8105`, `$CEA4` and `$D36D`
callbacks must agree by display, site, master tick, X and logic counter.

| Recording | Inputs | CPU player calls | Engine increments | Equal steps | Different | Unavailable |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Begin with Neons | 917 | 727 | 729 | 915 | 2 | 0 |
| Begin with Burner | 797 | 609 | 609 | 797 | 0 | 0 |
| Slope Jumps | 568 | 568 | 568 | 568 | 0 | 0 |

An equal step means equal increments on that input, including waits.
Earlier extra updates can still leave the counter values different.
The command remains on the display on which the CPU constructed it.

| Input | CPU / engine counter | Player call | Command | Interrupt return with pending post |
| --- | --- | --- | --- | --- |
| 483 | 182 / 182 | Yes | No | |
| 484 | 182 / 183 | No | Yes | `$DD18` at 2,401,091,800 |
| 490 | 188 / 189 | Yes | Yes | |
| 491 | 188 / 190 | No | No | `$817E` at 2,403,593,372 |

Both interrupts found `$09CE = $FF`. The first resumed an event scan
in column `$19`, before the HUD and command. The second resumed the
scheduler return after the command. The
[clock tests](../../../XSharp.Tests/X2AirborneSearchTests.Approach.cs)
reach these two continuations from the original entrance.
[BeginDisplay](../../../XSharp.Gameplay.X2/X2NormalGameplayClock.cs)
consumes the interrupted display without admitting another player.
The independent [engine loop](../../../XSharp/Engine/BaseEngine.cs)
still advances. The paired playback clock remains disabled.

## Remaining order differences after the slot changes

The dispatch report groups all known inversions by the engine counter
minus the native one modulo 256. It preserves the ordinary and
supplementary totals. A selector difference requires the same active
weapon slot, dispatcher, visible satellite and variant. Each pair counts
once, even when both satellites disagree.

| Counter difference | Ordinary | Additional | Different satellite selector | Both observations in attached flight |
| ---: | ---: | ---: | ---: | ---: |
| 1 | 8 | 1 | 9 | 9 |
| 2 | 51 | 10 | 61 | 59 |

On 483 the satellite pattern indices in `$1118` and `$1158` agree at
48 and 6. On 484 only XSharp advances them to 54 and 12. The two
timers still read 1. On 490 the original indices are 84 and 42
with selectors 6 and 2. XSharp has already reached 6 and 48 with
selectors 2 and 6. The first inversion against X follows.

Two pairs on 520 also differ in the satellite's movement state.
The core is already gone in XSharp. The CPU still holds its slot
until 521. The [surviving satellite](../../../XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs)
in `$1158` retains selector 2 in detached state 2 in XSharp while
the CPU reaches selector 6 in state 0. These are separate observations
to retest when the host carries the live dispatch clock. No row was
shifted or dropped, and no whole-scene result follows from these counts.
