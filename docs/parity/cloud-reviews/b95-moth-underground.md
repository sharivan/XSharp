# B95 · The second deployment has 36 lower requests with zero commits

**The lower receiver enters the command on fixture visit 2388.
Its first component advances the cursor on 2424. All eleven
advance on 2486.**

This is the aligned second-room fixture at stage 01 marker 118.
Its visit numbers belong to the existing [receiver controls](../../../tools/parity/test_x2_pararoid_receivers.py).
The [first room](b95-moth-parts.md) and the later
[second-room continuation](b164-pararoid-return.md) both start at
the same recorded boundary. The continuous second room allocates
the parent after the chassis in slot order. The isolated fixture
below places the parent first.

## Shared origin and delayed parts

The [CPU test](../../../tools/parity/test_x2_moth_second_parts.py)
starts at fixture visit 2197 with camera (3840, 1792), supplies
neutral input and leaves the room positions to the actors.
On each visit from 2386 through 2486 it forks low WRAM, runs
`$00:D25A` to `$00:D29D` and checks all X registers at
`$00:D42A` against the six priority lists, fixed group and player.
These independent packets do not feed results into a later visit.

| Slot | ID and subtype | Attempts per submitted record | First request | First positive count | First complete count |
|---|---|---:|---:|---:|---:|
| `$0D98` | `$15/00` | 4 | 2389 | 2389 | 2389 |
| `$0DD8` | `$15/02` | 4 | 2389 | 2389 | 2407 |
| `$0E18` | `$15/06` | 2 | 2390 | 2406 | 2422 |
| `$0E58` | `$14/04` | 12 | 2388 | 2388 | 2438 |
| `$0E98` | `$15/04` | 6 | 2389 | 2389 | 2429 |
| `$0ED8` | `$15/08` | 2 | 2390 | 2422 | 2438 |
| `$0F18` | `$15/0A` | 11 | 2388 | 2424 | 2486 |
| `$0D18` | `$12` | 2 | 2389 | 2389 | 2389 |

At 2387 the chassis still has screen Y=240. On 2388 the new
screen Y=239 admits the center and lower receiver. Three
one-visit followers arrive on 2389 and two two-visit followers
on 2390. The test compares their integer positions with the
corresponding chassis history on every visit in the window.

## Command clipping

Once the two current-origin slots enter, their screen Y follows
`239 − floor((visit − 2388) / 2)`. An independent [55-height
control](../../../tools/parity/test_x2_moth_clipping.py) uses the
**first** room's fixed pose with horizontal displacement 96.
The resulting intervals predict both counts on all 99 admitted
visits in the second room, even as its horizontal displacement
changes. The center starts with six commits at Y=239. It reaches
twelve at 214. The first lower commit occurs at 221. The lower slot reaches
eleven at 190.

These counts are successful object cursor increments in the
[resident command](../native-cx4-programs/program.md). They do
not establish the final upload, visible pixels or an exact
second-room movie clock. A missing lower actor and a submitted
lower actor with no committed components require separate checks.
