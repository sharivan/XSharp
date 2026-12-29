# P04 • X2 Moth, full capsule recording

**An interrupted player update and an interrupted stage
update need different completion times.** On sample 824 the
CPU finishes a stage timer after Giga Crush has already
advanced. On 826 it finishes both the player and stage work
that remained at the previous interrupt. This explains the
[paired clock's first rejection](p04-moth-giga.md).

The [CPU replay](../../../tools/parity/native_x2_moth_capsule.py)
starts from the independent *Moth Stage (capsule)* save.
The only subsequent inputs are its 1,468 recorded P1 samples.
All **12,034,048 low-WRAM bytes** agree, including the
initial sample. The [receipt](p04-moth-capsule.json) separates
1,383 interrupts in the wait loop from 68 with unfinished
tasks but a clear post and 17 with a pending post. Every one
of the 1,451 player entries at $00:CEA4 agrees with an
increment of $09CB. Each of the 17 repeated counters
corresponds here to an interrupt with no transfers.

## Restore the waiting CPU and the stage

The archive begins on the even field at V225 H0 and absolute
clock 2,892,112,572. PC $00:8103 and MAR $06:09CE
place the CPU on the final read of the wait loop's load.
The Linux 2.11 Waterbox returns at +$ED8 and +$F28 select
its first half. The receiver and CX4 divider checks agree.
Four clocks remain in that read. Its interrupt sample has
already passed. A zero post takes the 22-clock branch
and native entry adds 94, placing the first vector at +120
with $00:8100 stacked. Subsequent timings here are offsets
from V225 H0 with the line refresh clocks removed.

The restored object set is $0D. Ten foreground cells have
changed since the original stage load. They occupy two
adjacent columns in five rows at $7E:5D2C and $7E:5D2E,
with 32 bytes between rows. At 1126 a probe through
$08:CBB5 reaches $7E:5DAE. In a separate one-input control,
revert just that cell to its original low byte while keeping
the same CPU and input. Thirty low-WRAM bytes then differ.

| 1126 | Player X, Y | Camera X, Y | End offset |
|---|---|---|---:|
| Archived passage | 1401, 1008 | 1280, 912 | 151,072 |
| One restored obstruction | 1401, 1010 | 1280, 914 | 127,270 |

## Scripted input and release

The [capsule acquisition](p04-moth-exit.md) switches $1F63
to $14 during 81. The interrupt at 81 has already read
the physical pad. On the 767 interrupts from 82 through 848
the handler preserves $A8, $AA and $AC for the script.
The compiled paired clock counts both transitions into
and out of ownership. Through 823 its 743 scripted inputs
therefore include the switch at 81, while 742 NMIs have
skipped the physical pad.

The exit pose clears the action at 603. The first idle
visit at 604 selects 80 ticks and consumes one. A scripted
shot at 702 reaches the player on 703. Action $58 begins
on 704 and the restricted scan starts on 735.

The next two holds have different causes.

* At 736, $00:D44D crosses the boundary. The handler at 737
  resumes at $00:D44F. Three prior submissions and two
  remaining submissions feed the command at 10,896. Its
  status reads start before the first HDMA request.
* At 738, nine submissions produce 118 component visits and
  13,877 CX4 ticks. The command at 343,922 sees 15,522 retry
  clocks. The wrapper masks NMI until the return at $7E:26D4.
  The RTL completes at +13,412. The vector at 739 arrives at
  +13,506 and leaves $00:D2AA on the stack.

## Resolve the five partial updates

The table gives predicted instruction starts. The radius
stores are $08:A097 and $08:A0A4. The stage timer is
$08:C933 with D=$1818. The dash means the instruction
is absent on that display.

| Sample | $CEA4 | $08:9E21 | Outer store | Inner store | $CEA8 | Stage timer |
|---|---:|---:|---:|---:|---:|---:|
| 823 | 30182 | 38286 | 328640 | 328768 | 333638 | — |
| 824 | — | — | — | — | — | 19126 |
| 825 | 20696 | 28800 | — | — | — | — |
| 826 | — | — | 25614 | 25742 | 31054 | 63108 |
| 827 | 25092 | 33196 | — | — | — | — |
| 828 | — | — | 77300 | 77428 | 87578 | 126088 |
| 829 | 30194 | 38298 | — | — | — | — |
| 830 | — | — | 132036 | 132228 | 143076 | 185498 |
| 831 | 30170 | 38274 | — | — | — | — |
| 832 | — | — | 181900 | 182038 | 188580 | 235772 |

On 823, both stores and the return to $00:CEA8 occur before
the next boundary. The small-object scan still has work.
$00:D12E starts 12 clocks into the next field, samples at
+28 and completes at +34. The handler enters at +128 with
$00:D13F stacked. It resumes that scan on 824, then reaches
the type 1 timer at 19,126. Only $182B changes within
$09D0–1E61.

On 825, the word increment at $08:A599 starts two clocks
before V225. With D=$09D8 and 16-bit registers its final
write samples at +50 and completes at +58. The vector at
826 resumes at $08:A59B. The outer and inner radii then
reach 76 and 64. $08:C942 advances the stage cursor at
63,384. Similar interruptions at $08:A4AA, $08:A58A and
$08:A3F6 leave the next radius changes for 828, 830 and
832. These offsets follow from the CPU run without supplying
the observed completion boundaries used by the earlier
managed control.

In the receipt, each `table` row starts with the sample,
stacked PC and vector offset. The six columns above follow,
then $08:C942, command entry and end offset. The last six
values are bytes $09CB, $09DB, $0A26, $0A71, $09EB and
$182B. The `indirect` rows give the CPU site, number of
indirect indexed instructions reaching an HDMA request,
number that paid a halt and total clocks lost to those
halts.

## Sample the HDMA length at initialization

The player prepares window descriptors and the NMI copies
them into the active area. One indirect channel serves
736–814, two serve 815–833 and one direct channel serves
834–848. There are 113 fields with 226 halts each. The
25,538 halts cost 1,109,596 clocks including 575,468 before
the idle loop.

Each channel uses mode 1. The first request occurs near
H12 of line zero. Active requests occur near H1104 on
lines 0–224. The indirect channels transfer on every active
line. They fetch a new pointer after 112 lines and again
after 224. At termination the last enabled channel
omits its second pointer read. The direct channel transfers
only on the first line of each run.

On 848 the NMI copies a first length of 112 to $0902.
The [byte increment at $08:A5D1](../native-code/x2/x2-shared-08a59f.md)
with X=$31 finishes with 113 at 29,708, **before the setup
request at 48,996**. This moves the second direct transfer
from line 112 to 113. The third would now begin beyond line
224. In absolute clocks the instruction starts at
3,194,832,112. The 52 CPU clocks cross a 40-clock refresh.
The last write begins eight clocks before the instruction
ends. Its callback therefore arrives at 3,194,832,196,
84 clocks after the opcode fetch.

The alternate schedule fixes the length at the
earlier NMI copy. Both controls reach the same command,
pre-idle timing and low-WRAM sample at 848.

| Length source | HDMA clocks | End offset | Next PC | Next vector |
|---|---:|---:|---|---:|
| At initialization | 6,154 | 208,424 | $00:8103 | +122 |
| At copy | 6,172 | 208,442 | $00:8100 | +108 |

Only the first schedule agrees with the stacked low byte at
$02FD on 849. This is a timing check on the CPU's window
control. No pixel comparison follows from it.

## Continue past the demonstration

The action ends on 940. Later object-set transitions lead
to ten more repeated logic counts between 1269 and 1318.
All ten retain $09D0–1E61. Four interrupted submission
lists resume, five commands defer NMI through the masked
return and one interruption leaves $01:805D stacked after
the word store at $01:805A. All 1,451 commands across the
recording use 11,662 submissions, 70,550 components and
10,060,005 CX4 ticks. The 2,978 transfer strobes account
for 1,241,344 bytes.

## Compare both Linux replays

After prediction, the [private callback check](../../../tools/parity/native_x2_moth_reaching_sites.py)
compares the CPU against two independent BSNESv115+ runs.
Each contains **113,269 callbacks at 60 distinct sites**.
The 40,642 common callbacks and 72,627 controller and
interrupt callbacks agree in order, absolute clock, beam
position and A, X, Y, P, D, DB and S. The vector checks also
cover the stacked PC, status and pending post. At RTI the
three input words agree. All 2,978 transfer strobes agree
in type, size and clock. The 849 vector arrives at absolute
clock 3,195,159,062 with $00:8103 stacked.

Run `python -m unittest test_x2_moth_capsule` in
`tools/parity`. Set `XSHARP_TEST_ROM_X2` and
`XSHARP_TEST_SCENE_DIR` for the private CPU replay. Add
`XSHARP_TEST_X2_CAPSULE_PAIR` pointing to the folder with
`normal` and `paused-a` for both callback comparisons.
The receipt keeps counts, addresses, clocks and
comparisons. The complete managed world replay and
desktop presentation remain separate checks.
