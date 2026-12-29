# B99 · Ordinary health and the return to idle

## What changed

An ordinary refill used to release X on the last award. It also
removed an X2 item before the native slot was free. Tests with a held
action, a full meter partway through recovery and a save in progress
exposed the early return. Separate recovery tests exposed a second
difference at exactly one quarter HP. The player selected the healthy
row and the projected image could miss the tired stance.

The X2 USA item handler at `$01:D5EE` saves the current action and
step and initializes a four-visit countdown. `$01:D62A` checks for
zero life *before* decrementing. Each award clamps to current capacity.
A full meter or the last unit schedules the distinct release at
`$01:D65F`. X and the weapon pass have already seen the hold that
visit. Later actors can run. X2 keeps ownership of the pickup slot
through release even though the item stops requesting a picture.
The charge palette still runs before the gate at `$08:BBD4`.

With contact at zero and capacity 16 the native and managed checks give
these boundaries. An intervening hit or capacity change has its own
controls.

| Initial HP | Nominal gain | Last award | Release | Next motion |
| ---: | ---: | ---: | ---: | ---: |
| 15 | 2 | 4 | 5 | 6 |
| 14 | 2 | 8 | 9 | 10 |
| 4 | 2 | 8 | 9 | 10 |
| 11 | 8 | 20 | 21 | 22 |
| 8 | 8 | 32 | 33 | 34 |

## The idle images differ by game

X1 `$81:9A70`, X2 `$08:BFAD` and X3 `$04:B104` all include the last
whole HP at one quarter of capacity. The selector alone cannot say
which cell is on screen.

* X2 starts with 4 HP in the stage 12 control. A small recovery item
  enters through its real contact pass. The bias clears on visit 5,
  while the saved idle cell stays at `$A54B`, image 30, timer 7 through
  visit 9. `$08:962B` resumes that same step on 10, timer 6. The image
  becomes neutral on 16, returns to 30 on 46–47 and becomes neutral
  again on 56. Steering across release and then stopping selects the
  new healthy row instead. The projection follows the selected script
  even when the HP selector has changed.
* X3 starts at 4 HP in the stage 6 control. The image at `$CF56`
  holds with timer 2. On 10, the ordinary standing path binds
  `$CEBD` with the full 80 ticks of the first healthy cell. The fall
  restart remains separate. A shot, a capture or a scripted walk does
  not take this standing path.
* The X1 native threshold is unchanged. No X1 movie was converted or
  used as a replacement for a Snes9x measurement.

## Reproduction and limits

Run the image-backed `test_x2_health_recovery.py` and
`test_x3_health_stance.py` in `tools/parity`, with the pinned USA
images selected. The managed checks are in `X2HealthRecoveryTests.cs`,
`X2RecoveryTimingTests.cs`, `X2RecoveryPresentationTests.cs`,
`X3RecoveryTimingTests.cs` and `IntroTransferTimingTests.cs`. They cover
the action, palette, live item slot, timing, restored callback, drawn
cell and neighboring life values. The controller and presentation
checks are separate from a pixel comparison. Airborne contacts,
moving platforms and the entire field route still require an independent
scene comparison. Heart Tanks are outside this report.
