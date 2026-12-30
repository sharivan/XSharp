# P04 · Sea Canthller launches its first bubble on display 703

Count the first command 4 on **509** as age zero. The
[isolated launcher](p04-sea-parts.md) predicted an allocation at age
112 and a reset at 161. The first **actual** allocation is 703, the
reset is 800 and a second cycle starts on 804. An intervening clear
of the parent command on 711 belongs to the searchlight.

## What a controller should see

All displays count inputs from one. The body is `$0D18`. Its command
is byte `+$3B`. Record the launcher at `$0D98` before its attack
(`$03:93FC`), before advancing its sequence (`$03:918C`) and at the
later turret visit (`$03:9394`, D=`$0E98`). In the table the three
fields are the launcher's latch, incoming or resulting flags and timer
at `+$03/+$0F/+$13`. Values are decimal unless prefixed by a dollar sign.

| Display | Age | Logic | Three fields after update | What changed |
| ---: | ---: | ---: | --- | --- |
| 660 | 85 | 51 | 2 / 0 / 26 | Last [earlier sample](p04-sea-clock.md). One turret shot is still live. |
| 701 | 111 | 77 | 2 / 1 / 1 | The attack still reads zero flags. The subsequent tick sets bit 0. |
| 702 | 111 | 77 | 2 / 1 / 1 | Only the outstanding work finishes. |
| 703 | 112 | 78 | 2 / 0 / 48 | The incoming 1 causes the single allocation. |
| 704 | 112 | 78 | 2 / 0 / 48 | The new projectile remains in primary state zero. |
| 705 | 113 | 79 | 2 / 0 / 47 | Projectile primary state becomes 2. |
| 711 | 116 | 82 | 2 / 0 / 44 | Searchlight releases after launcher and turret. Parent order falls to zero. |
| 713 | 117 | 83 | 2 / 0 / 43 | Order returns to 4. The launcher keeps counting down. |
| 798 | 160 | 126 | 2 / 128 / 32 | Sequence tick raises bit 7. |
| 799 | 160 | 126 | 2 / 128 / 32 | No actor turn. |
| 800 | 161 | 127 | 0 / 128 / 15 | Launcher clears order, selects sequence 14, clears latch and ticks. |
| 802 | — | 128 | 0 / 128 / 14 | Turret consumes command 2 and fills two slots. |
| 804 | 0 | 129 | 2 / 0 / 31 | Sequence 11 starts at 32 and immediately ticks. |
| 805 | 0 | 129 | 2 / 0 / 31 | The outstanding work finishes again. |

At 703 the [allocator call](../native-code/x2/x2-pool-fa37-12.md)
returns X=`$1318` and P=`$26` at `$03:943D`. The previous contents
were an inactive ID `$13`. The new ID `$12` links to the body via
`+$37`. Only integer positions follow the launcher. Compare the
fraction bytes separately in units of 1/256 pixel.

| Slot | Integer X / Y | Fraction X / Y |
| --- | --- | --- |
| Body `$0D18` | 445 / 1183 | 105 / 236 |
| Launcher `$0D98` | 445 / 1183 | 168 / 61 |
| Bubble `$1318` | 505 / 1183 | 223 / 179 retained from the free slot |

The projectile's velocity words on 705 are 123 and 31 (right and up,
in 1/256 pixel units). They match the parent after 703. By the end of
705 the body itself has moved on to 125 and 24. Preserve that ordering
when initializing velocity from the linked body.

In the observer, `$03:934B` at 711 still reads command 4. The child
at `$0ED8` enters phase 2 by display end with the order cleared.
The CPU continuation brackets the [searchlight's unconditional
store](../native-code/x2/x2-shared-039331.md) at `$03:936B/936E`.
This pair is internal to the predictor. At 800 both paths instead
reach `$03:9424` with D=`$0D98` and X=`$0D18`. Before `$03:942B` the
command is zero with latch 2. At `$03:942F` the timer is already 16
while the latch is still 2. At `$03:918C` it is clear.

The independent volley count `$1F59` stays at 1 through the reset.
On 802, the [turret](../native-code/x2/x2-pool-fa37-13.md) claims
`$1358` then `$13D8` with parameters 1 and 2. The earlier `$1398`
still has parameter 2. A duplicate parameter is possible because the
count supplies the next index. Occupancy chooses the destination slot.
The bubble remains active at `$1318` throughout this second order.

## Timing and split writes

The [read-only observer](../../../tools/parity/linux_x2_sea_bubble.py)
plays the unmodified archive through 805. It starts recording memory
at 660 and enables 24 execution hooks after that display. This single
Linux 2.11 run retains the known Waterbox warning and two X11 BadMatch
messages. It checks its first 8 KiB against the independently collected
[wait trace](p04-sea-wait.md). The [observation tests](../../../tools/parity/test_linux_x2_sea_bubble.py)
count 793 visits. All 78 player entries also reach the body, launcher
and turret. Displays 661–670, the odd displays 671–787 and the even
displays 788–804 each admit one turn. The 67 intervening displays
leave the body, three linked slots and eight projectile slots unchanged.

The [CPU model](../../../tools/parity/native_x2_sea_bubble.py) checks
145 complete low-WRAM blocks after prediction, all selected visits,
the beam position and register values. The earlier full movie receipt
independently constrains 145 gameplay rows and 96 calls without the
launcher's new hooks. Of the 67 interrupted turns, 60 still have the
sprite command ahead. The masked wrapper crosses into the next
display on 737, 743, 785, 788, 790, 798 and 800. These seven return to
`$00:D2AA`. The interrupted turns on 798 and 800 therefore finish
their actor work before their delayed vectors on 799 and 801.

Four samples need a write that has only partly completed. The time
columns below count usable master clocks relative to V225 H0. The
vector runs after the second write and the following instruction.
A write ending exactly at H0 is still pending in that sample.

| Display | Instruction | First byte committed | Second byte pending | Instruction accepting the interrupt |
| ---: | --- | --- | --- | --- |
| 679 | `$00:D487 STA $18` | `$0018` at −2 | `$0019` at +6 | `$00:D489` |
| 691, 794 | `$00:D45E PHX` | `$0134` at −4 | `$0133` at +4 | `$00:D45F` |
| 759 | `$00:DCDF STA $00` | `$0000` at −4 | `$0001` at +4 | `$00:DCE1` |

The [CPU tests](../../../tools/parity/test_x2_sea_bubble.py) shift
each instruction across seven H0 positions with different synthetic
register values. These controls test the first and last write
boundaries independently of the four measured samples.

## Reproduction

Use the private prefix folder described in [the timing
study](p04-sea-clock.md). Set `XSHARP_TEST_SEA_BUBBLE` to a fresh
private directory outside Git. The optional capture needs the pinned
emulator in its own muted desktop. No callback or WRAM files belong in
the repository.

```sh
python -B tools/parity/linux_x2_sea_bubble.py \
  --base "$XSHARP_TEST_SEA_BUBBLE" --prefix "$XSHARP_TEST_SEA_TIMING" \
  --capture --emulator "$EMULATOR"
python -B -m unittest discover -s tools/parity -p 'test*sea_bubble.py'
```

Omit `--capture --emulator "$EMULATOR"` to verify an existing run.
Set `XSHARP_TEST_ROM_X2` to the pinned USA image for CPU tests.
Set `XSHARP_TEST_SCENE_DIR` to the directory containing the full
`Sea Canthller` receipt to include its older tables.

The default continuation reads the authenticated 660 block, restores
the archive's high memory and carries forward the earlier prediction's
idle task and window settings. Its next interrupt stacks `$8103` and
reaches the vector at +124 clocks. It retains status `$34`, the
task-zero saved stack pointer `$013B`, `$7E:FFFE=104`, HDMA channels 2 and 3,
and resident device pages 3 and 0. No later memory sample or callback
is used for prediction. With `XSHARP_TEST_SEA_WHOLE=1` the test instead
executes the first 660 displays and checks the full prefix before
continuing that CPU. The evidence ends on 805. It covers actor state
and timing only, with no claim about rendered visibility.
