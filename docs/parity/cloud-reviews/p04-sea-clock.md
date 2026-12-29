# P04 · Why the Sea Canthller player skips display 249

The game finishes the previous display's sprite command after the next
vertical blank has started. The vector sees `$09CE=$FF` and returns to
`$00:D2AA`. On display **249** it never reaches `$00:CEA4`. The first
missing player visit depends on both the CX4 page loads and the CPU
time spent servicing two window HDMA channels.

The [wait trace](p04-sea-wait.md) found a separate controller reporting
difference on display 239. This test predicts the schedule, including
the first **five** holds in the wait, from the pinned X2 USA game,
firmware and read-only Sea Canthller archive. It runs 660 of the 6,086
inputs, counted from one.

## What to compare on the engine side

Record the player and actor turns separately. A display can contain
CX4 work and a pad read without advancing either actor. Sample the
current task, logic counter and outstanding post at the vector. Save
the player turn and the accepted wait pose before the actor can issue a
new request. At the integration boundary, keep both signed velocity
words and both 24-bit positions. In the table, Y and downward speed
are in 1/256 pixel units. The stored word at `$09F4` has the opposite
sign from the speed shown here.

| Display | Held / previous / newly pressed after RTI | End `$09CB/$09CC/$09CE` | Y | Down | Player |
| ---: | --- | --- | ---: | ---: | --- |
| 247 | 0 / 0 / 0 | CD / DD / 00 | 303073 | 264 | Admitted |
| 248 | Right / 0 / Right | CE / DE / FF | 303370 | 297 | Admitted |
| 249 | Right / Right / 0 | CE / DE / 00 | 303370 | 297 | Held |
| 250 | Right / Right / 0 | CF / DF / 00 | 303700 | 330 | Admitted |

On 249, retain the wait object's cell 27/4 and the existing movement
record. The key edge has already been consumed. An extra tick produces
the position and velocity expected on 250. The first five held
displays are 249, 259, 266, 272 and 279. Other holds in this prefix
are every odd display 511–627, then 630, 633, 635, 638, 640, 642 and 657.
The loader predicts 569 returns to the idle poll and 20 returns to
active work with a cleared post. Both groups admit the player. The 71
blocked returns have three distinct causes.

| Holds | Work still in flight at the display boundary |
| ---: | --- |
| 21 | The masked sprite wrapper finishes and the vector stacks `$00:D2AA`. |
| 5 | The command has returned. The scheduler stacks `$8177` on 553 and 623, `$8179` on 627 and 633, and `$817C` on 642. |
| 45 | The interrupted CPU path still needs to issue the sprite command. |

On 279, 607 and 617 all submissions have already happened, yet the
command remains ahead. Keep the pending submissions across the
interrupt. For instance, 279 starts with all ten entries from 278 and
adds none. On 619 the command uses eight earlier entries and three
more from the resumed turn.

## Predicting the time

[Restore the suspended CPU](../../../tools/parity/native_x2_field_seed.py)
at master clock 5,333,279,720 on an odd field. The loaded CPU is partway
through a taken branch with PC/MAR `$8105/$8104`. The active Waterbox
frame confirms the second half of the slow fetch and a debt of two.
The branch sample precedes the edge. The following load accepts the
interrupt with `$8103` stacked. Counting the remaining branch cycles,
the load and the vector entry gives `22−(8+4+2)+32+94 = 134` clocks.
The loader verifies the active reconstructed layers through exclusive
ends `$9E00` and `$E200`. Its earlier even-field callers keep that default.

The [device model](../../../tools/parity/native_x2_sea_clock.py) reads
the wait and cache controls at Waterbox offset `$52B878+$209C` for this
BSNESv115+ build. With program base `$028000`, slot zero holds locked
page 3. Slot one starts on page 0. Each replacement reads 256 words at
five device steps per word, **1,280 steps**. The executed paths switch
between page 2 and one helper three times, finishing back on page 2.
The first page costs another load when slot one was on a different page.
Execution charges one step per instruction, two more on each taken
jump, call or return and one more for a taken skip. The test rejects
unexpected bus waits and page paths.

| Direct command | Helper page | Calls | Six loads | Seven loads | Execution steps before loads |
| --- | ---: | ---: | ---: | ---: | ---: |
| `$02:10` velocity | 9 | 274 | 188 | 86 | 89–109 |
| `$02:1F` heading | 9 | 384 | 311 | 73 | 726–1,976 |
| `$02:22` window | 4 | 370 | 144 | 226 | 6,256–14,623 |

For these 1,028 direct requests the CPU writes `$7F4F` at `$7E:26F4`
without the sprite wrapper's preliminary `$7F48`. The debit starts at
the preceding line synchronization. The test converts elapsed master
clocks at 21,477,272 Hz to 20 MHz device steps, preserving the absolute
phase. It verifies the first whole-line interval with a debit strictly
above the cost, bounding the CPU step overrun by six clocks at either
end. An ambiguous interval fails the test. The sprite wrapper at
`$7E:2680` has a separate page wait before command submission. It
pays for restoring page zero after direct work. On 619 a resumed wait
crosses the four-clock short line at V240. The correct count is 152
command reads. Assuming full-length lines gives 153.

The first [window output](../native-cx4-windows/movie.md) is prepared on
220. From 221 through 660, `$420C=$0C` enables two indirect mode-zero HDMA
channels to `$2126/$2127`. Tables at `$090C/$0913` specify 112 and then
113 transfers each. Per display, count 56 clocks for setup, 40 for
each ordinary transfer, 72 at zero-based line 111 and 64 on line 224.
The last channel skips the final indirect high byte. At each request
the model finishes the pending CPU step, aligns the transfer and resumes
on a six- or eight-clock CPU step. The resulting debit ranges from
11,218 to 11,530 master clocks, including idle time, and totals
4,996,942 over the 440 enabled displays.

## The first hold and two independent controls

Display 248 starts at 5,421,549,120. At V43 H306, `$7E:26F4` issues the
window operation. It takes 9,632 steps plus seven loads, 18,592 steps
in all. The first eligible completion is fifteen lines later. The CPU
makes 231 status reads through the window transfer stalls. The whole
display spends 11,476 clocks servicing HDMA.

| Display | PC | V/H | Absolute master clock | Meaning |
| ---: | --- | --- | ---: | --- |
| 248 | `$7E:2700` | 58/20 | 5421678780 | Window result ready |
| 248 | `$00:D36D` | 203/148 | 5421877074 | Nine submissions enter packing |
| 248 | `$7E:2680` | 218/178 | 5421897652 | Sprite wrapper starts |
| 248 | `$7E:26C1` | 219/30 | 5421898424 | Four page polls, then the command |
| 249 | `$7E:26CD` | 227/11 | 5421909262 | 130 command polls completed |
| 249 | `$7E:26D4` | 227/29 | 5421909332 | Final return |
| 249 | `$7E:2000` | 227/63 | 5421909470 | Outstanding post blocks a new turn |

[Branch the CPU](../../../tools/parity/native_x2_sea_replay.py) after
247 with the same two recorded pads. Change the charge for just one
display. The table counts elapsed clocks to `$7E:2680` **excluding**
refresh. All nine trials keep the same player record at the end of
248, the 64 sprite parts and the 9,958-step sprite command.

| Synthetic change on 248 | Sprite entry | Stacked PC on 249 | First player call on 249 |
| --- | ---: | --- | ---: |
| None | 338292 | `$D2AA` | Held |
| Waive 1 window load | 336952 | `$D2AA` | Held |
| Waive 2 | 335644 | `$D2AA` | Held |
| Waive 3 | 334246 | `$817C` | Held |
| Waive 4 | 332914 | `$811A` | Held |
| Waive 5 | 331598 | `$8100` | 5421937686 |
| Waive 6 | 330266 | `$8100` | 5421937690 |
| Waive 7 | 328968 | `$8103` | 5421937728 |
| Keep all seven loads, waive only the 226 HDMA stalls | 328854 | `$8103` | 5421937694 |

Finishing the sprite command earlier still permits a late vector
during the scheduler's own return. With four charges waived the post
is still outstanding. With five waived it clears in time. The separate
HDMA control retains the registers and the window program. It changes
the page and command retry counts to 6 and 136. Each admitted control
reproduces Y 303700 and down speed 330 one display early. These forks
are timing experiments. Only the unchanged path represents the movie.

## Verification and scope

The [regression](../../../tools/parity/test_x2_sea_clock.py) first runs
the uninterrupted CPU prediction. Only then does it open the
[private observer](../../../tools/parity/linux_x2_sea_timing.py) output.
The check compares all 661 low-WRAM blocks and all 20,401 callbacks,
including PC, clock, V/H, D, A, X, Y, P, S, task, logic, post and player
request. It also checks each grouped poll's first time, count and last
time. The four loops at `$7E:26D6`, `$7E:26F8`, `$7E:26B8` and
`$7E:26C5` account for 1,028, 183,185, 5,936 and 61,057 reads. The prefix
has 660 vectors, 589 player turns, 224 wait turns and 4,407 visits to
`$00:D42A`. The CPU still assumes the
[ready peripheral](p01-moth-nmi.md) at `$2142`. This is a schedule and
state check under that assumption. It does not establish
compositing order, the rest of the movie or timing on other emulator
builds.

Use the same private capture directory and environment described in
[the wait test](p04-sea-wait.md#reproduce-privately). Set
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SEA_TIMING` for the full replay.
The smaller arithmetic and HDMA tests also run without these inputs.

```sh
python -B -m unittest discover -s tools/parity -p test_x2_sea_clock.py
```
