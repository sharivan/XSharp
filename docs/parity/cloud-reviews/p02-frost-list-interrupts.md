# P02 · Frost Shield list interruptions on X3 USA

The [earlier survey](../x23-movies/task-boundaries.csv) names the sample
before an interrupt. The following display identifies the interrupt here.
Of the 22 pending observations after player dispatch, **21 lose a new
task pass**. Eleven interrupt the sprite builder, eight return from the
masked command and two have already saved the task. One control at
display 828 has completed the acknowledgement.

## Decide the slot before decoding the return

1. At 778 the saved PC is `$03:8F19`. The comparison just tested index
   one against count four. Carry and zero are clear, negative is set.
   The branch falls through. X still contains the previous `$1318`
   and the next word at `$0802` is `$1358`. The old `$8F22` at
   `$0132` is outside the live task stack. Its former slot is already
   part of the interrupt frame. The value in the survey is the upcoming
   slot, which has yet to be loaded by `$03:8F1D`.
2. At 757 and 4337, `PHX` at `$03:8FA4` has saved the slot at `$0130`.
   The emitter's return at `$0132` is live. X currently indexes the
   directory at `$0D:8000` in units of three bytes. Group 9 gives
   `$001B`, group 32 gives `$0060`. Read the saved word before looking
   up an actor. The private check compares A with the applicable directory
   word. No pointed-to graphics are needed.
3. At 788 execution returns to `$03:8FDF` in the first queue with
   X = `$10D8`. That is a list interruption between the two spans in the
   [earlier clock study](p02-frost-clock.md). Its return to the emitter
   is 52 clocks after the RTI callback. A command-only calculation starts
   too late to select this instruction.

See the [six lists and fixed slots](../native-code/x3/x3-shared-00dd55.md)
and [other Catfish controls](p04-catfish-interrupts.md). The snapshot
precedes the interrupt callback. It may still lack the writes of the
instruction in flight. Use the observed PC and registers for that boundary.

## State at the native interrupt vector

S is sampled at `$7E:2000`. Add four to obtain the interrupted task S.
The widths are A and index bits derived from stacked P. DBR is `$06`
and direct page is zero. File positions are headerless LoROM offsets.
The instruction at the saved PC runs after RTI.

| Display | File | PC | Next instruction | P | Widths | S | X | Meaning |
| ---: | --- | --- | --- | --- | --- | --- | --- | --- |
| 734 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |
| 757 | $018FB7 | $03:8FB7 | `LDA $0D8002,X` | $84 | 16/16 | $012B | $001B | Group 9, saved X $0D98 |
| 762 | $018FD7 | $03:8FD7 | `STA $6227,Y` | $84 | 16/16 | $012D | $09D8 | Live slot $09D8 |
| 778 | $018F19 | $03:8F19 | `BCS $03:8F27` | $A4 | 8/16 | $012F | $1318 | Test index 1 before $1358 |
| 781 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |
| 784 | $018FA7 | $03:8FA7 | `AND #$00FF` | $84 | 16/16 | $012B | $13D8 | Live slot $13D8 |
| 788 | $018FDF | $03:8FDF | `SEP #$20` | $04 | 16/16 | $012D | $10D8 | Live slot $10D8 |
| 790 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |
| 792 | $018FAA | $03:8FAA | `STA $14` | $04 | 16/16 | $012B | $1978 | Live slot $1978 |
| 794 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |
| 796 | $018F93 | $03:8F93 | `LDA $18,X` | $24 | 8/16 | $012D | $09D8 | Live slot $09D8 |
| 801 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |
| 805 | $018F85 | $03:8F85 | `LDA $11,X` | $24 | 8/16 | $012D | $1898 | Live slot $1898 |
| 817 | $018F7B | $03:8F7B | `AND #$00FF` | $04 | 16/16 | $012D | $1318 | Live slot $1318 |
| 828 | $000131 | $00:8131 | `LDA $30,X` | $37 | 8/8 | $0134 | $0060 | Post already cleared |
| 2905 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |
| 2911 | $00017F | $00:817F | `SEP #$30` | $14 | 16/8 | $0134 | $0000 | Task already saved |
| 2917 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |
| 3985 | $018FA5 | $03:8FA5 | `LDA $16,X` | $04 | 16/16 | $012B | $1418 | Live slot $1418 |
| 4012 | $00017F | $00:817F | `SEP #$30` | $14 | 16/8 | $0134 | $0000 | Task already saved |
| 4337 | $018FBD | $03:8FBD | `PLX ` | $84 | 16/16 | $012B | $0060 | Group 32, saved X $18F8 |
| 4355 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | $B5 | 8/8 | $0130 | $0001 | Command returned |

At 2911 and 4012, the saved task has `$30=02` and `$31=01` but `$09CE`
is still FF. The stack at `$00:817F` has S = `$0138`. From the RTI
callback to `$00:812E` there are 1,372 elapsed clocks including a refresh.
At 828 the same STZ has already cleared the post. The first `$00:8131`
after RTI sees FF and the second sees zero after the newly admitted task.

## Controller and return timing

The measured acceptance phase is the usable CPU time from V225 H0 to
native interrupt acceptance. The vector callback is 94 usable clocks
later. The [controller loop](p02-frost-clock.md) predicts the RTI clock
in all 21 held cases. Handler cost includes entry and RTI and excludes
refresh. The last column measures elapsed time between the callbacks at
`$7E:2000` and `$7E:2042` and includes intervening refreshes.

| Display | Vector V/H | Acceptance | Busy retries | Handler | Vector to RTI |
| ---: | --- | ---: | ---: | ---: | ---: |
| 734 | 226/62 | 1,480 | 20 | 3,846 | 3,820 |
| 757 | 225/30 | 28 | 42 | 5,298 | 5,312 |
| 762 | 225/32 | 36 | 43 | 5,364 | 5,378 |
| 778 | 225/28 | 18 | 45 | 5,496 | 5,510 |
| 781 | 229/72 | 5,492 | 0 | 2,526 | 2,460 |
| 784 | 225/36 | 50 | 42 | 5,298 | 5,312 |
| 788 | 225/38 | 58 | 42 | 5,298 | 5,312 |
| 790 | 234/75 | 12,122 | 0 | 2,526 | 2,460 |
| 792 | 225/29 | 24 | 44 | 5,430 | 5,444 |
| 794 | 233/78 | 10,812 | 0 | 2,526 | 2,460 |
| 796 | 225/29 | 24 | 44 | 5,430 | 5,444 |
| 801 | 228/79 | 4,194 | 0 | 2,526 | 2,460 |
| 805 | 225/30 | 26 | 45 | 5,496 | 5,510 |
| 817 | 225/32 | 34 | 43 | 5,364 | 5,378 |
| 2905 | 226/74 | 1,526 | 23 | 4,044 | 4,018 |
| 2911 | 225/31 | 30 | 43 | 5,364 | 5,378 |
| 2917 | 229/79 | 5,518 | 0 | 2,526 | 2,460 |
| 3985 | 225/33 | 38 | 42 | 5,298 | 5,312 |
| 4012 | 225/35 | 46 | 42 | 5,298 | 5,312 |
| 4337 | 225/33 | 38 | 45 | 5,496 | 5,510 |
| 4355 | 227/66 | 2,818 | 2 | 2,658 | 2,592 |

## Reproduction and limits

Two muted Linux BizHawk 2.11 sessions on Xvfb used the BSNESv115+
recording and CX4. Normal and individually stepped playback agree on
4,363 consecutive 8 KiB samples, 31,377 callbacks, 196 image pairs and
the selected WRAM, VRAM, CGRAM, OAM and APURAM digests. All samples
agree with the independent scene capture. All seven common observations
agree with the earlier clock study. Both sessions reported one Waterbox
hash warning and two X11 BadMatch messages each. This comparison uses
measured acceptance times. Predicting the complete scene from controller
input and checking the Windows renderer remain separate tasks.

Run `python3 -B tools/parity/native_x3_frost_interrupts.py` to verify
the [public receipt](p02-frost-list-interrupts.json) and tables. For
private checks add `--private DIR --wram FILE` with `normal` and
`paused-a` runs under DIR and the independent `scene-memory.bin`.
For a fresh private DIR add `--capture --emulator EXE --movie BK2
--rom SFC --cx4 FIRMWARE`. Use `--write` with a verified pair to
regenerate the two public files.
