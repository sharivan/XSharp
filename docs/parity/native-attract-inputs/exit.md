# X3 first demo through its natural exit

On the USA revision, the first demo in stage 00, checkpoint 1, consumes
**6,417 reader calls in 6,419 video frames**, counting both endpoints.
The two gaps are continuations of a running task. The trace contains
no new dispatcher call in either gap, no execution of the cadence skip
at `$00:8D57` and no blocked call at `$00:8D5A`. Do not advance the input
cursor just because a new image is available.

| Video frame | Reader count | Observation |
| ---: | ---: | --- |
| 11594 | 0 | Enter `$00:89EC` with the prior word `$04FF` |
| 11930 | 1 | First `$05:88B2` call, zero-based dispatch visit 176 |
| 17667 | 5737 | Visit 5912 finishes, task byte changes from 3 to 2 |
| 17985 | 6054 | Visit 6229 finishes, task byte changes from 3 to 2 |
| 18348 | 6417 | Input reader stops. Visit 6592 selects phase six |
| 18349 | 6417 | Visit 6593 runs `$00:8DE1` then `$00:8DFA` and clears the title index |
| 18361 | 6417 | Twelve more frames without another read, brightness shadow 8 |

At both gaps the video byte at `$09CB`, logic clock at `$09CC`, repeat
counter and cursor stay unchanged from the previous frame end. The RNG
word changes. The two gaps alone do not identify the slow instruction.

## Exit order

- At the [last call](../native-code/x3/x3-service-0588b2.md), state two
  becomes four, the byte counter reaches zero, the word cursor reaches
  794 and the three controller words clear. The saved RNG word `$F822`
  is visible at `$00:8D63`. It has already changed to `$E80A` at `$00:8D97`
  on the same video frame. Compare at the return site to test restoration.
- The [scene dispatcher](../native-code/x3/x3-service-0089f3.md) selects
  phase six with 28 HP remaining and zero in `$1F36` and `$1F1C`. The next
  visit sees reader state four. It takes the shared [exit](../native-code/x3/x3-shared-0084ca.md)
  without requiring either a death or an external completion flag.
- A separate CPU replay uses the real table and loader. The first
  captured input boundary supplies eleven fields. Subsequent entries
  supply only the intervening game RNG. The probe carries its own cursor,
  state, counter and controller words, and advances the byte clock once
  between calls. It checks 134,747 other field values at
  entry and return. All 6,416 intervening seed values differ from the
  preceding return. This does not independently simulate the intervening
  enemy or player updates.

The final scheduler visit advances the clock twice. The INC at
`$00:8DE1` produces 199. The [actor scan](../native-code/x3/x3-event-dispatch.md)
then increments it at `$00:D970` to 200. An isolated phase-six control
with an empty actor pool and an active player reproduces the two
increments, cancellation of the words at `$60` and `$70`, and the [fade](../native-code/x3/x3-shared-008641.md).
It matches 91 clock, task, playback and brightness values
on the first 13 grants from frames 18349–18361. The control reaches
forced blank on grant 31, beyond the captured interval.

In this control, player phase `$09D9 = 2` bypasses
[`$04:80C5`](../native-code/x3/x3-service-04b645.md). Meter mode
`$1F22 = 0` therefore clamps 28 HP against an unchanged capacity of 28.
Setting the player phase to zero calls `$04:DBA6` and rebuilds capacity
as 16 plus twice the population count of `$1FD4`. With an empty mask,
mode zero clamps HP to 16. Supplying meter mode two would leave 28 HP
against a capacity of 16 and hide that difference. Player phase, mask,
identity, capacity and meter mode are supplied outside this capture.

## Connection to the earlier tests

The first 343 frames match the [short test](movie.md)
after projection to its four callback sites and field set. The verifier
also checks its pre-roll, memory and image hashes. Frame 11594 is shared
with the [opening capture](intro.md). The loader and frame-end fields,
five memory hashes and image hashes agree at that boundary.

A second CPU check runs from the opening selector through the first
seven reader calls with a continuous scheduler stack. It uses the
preceding scene's observed inputs and two old work areas from the
loader boundary. All 3,294 fields across 183 visits
agree, including the inherited high byte of `$D6` that the shorter CPU
test left unspecified. This comparison uses task visits and still makes
the synthetic grants and device assumptions described in the opening
test. Neither comparison injects the demo into XSharp.

## Repeat with the project X3 revision

Two private BizHawk 2.11 Linux processes started the cartridge on
BSNESv115+ with CX4, Lua 5.4, muted audio, a 100% throttled clock and
zero frame skip. Neither injected any controller input. Each used its
own Xvfb display with MIT-SHM disabled. A continuous run and a second
run paused before each sample agreed on all 6,768 images
(PNG and decoded RGBA), 19,596 bus callbacks and one hash
per frame for WRAM, VRAM, CGRAM, OAM and APURAM. The normal and paused
logs contain 2 and 2 X11 BadMatch warnings, respectively.
Waterbox hash warnings total 0. This checks repeatability on
one core. No full XSharp scene was compared.

Run from the repository root with Python and Pillow. Use a new private
directory outside Git. Replace `--capture` with `--write` on an existing
capture to regenerate the public report. For the optional regression,
set `XSHARP_TEST_X3_EXIT_PAIR` to this directory.

```sh
p=tools/parity/linux_x3_attract_stop.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Keep all ROMs, firmware, states, inputs, images and raw logs private.
