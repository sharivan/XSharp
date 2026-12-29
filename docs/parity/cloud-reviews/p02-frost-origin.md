# P02 · X3 USA · From the saved opcode to the first six player updates

The first player call is on display **13**, at V225 + 93,440 master clocks.
The saved scene begins inside the scheduler's branch. Channel 7 is still
enabled for three displays and the third runs two sprite commands before
the scheduler clears the pending post. Preserve this phase when testing
the [later hold at 734](p02-frost-clock.md).

The [CPU probe](../../../tools/parity/native_x3_frost_origin.py) reads the
pinned recording and X3 USA image. It predicts all 18 displays before
opening later observations. It checks **220 callbacks**
per playback for PC, time, beam position, A, X, Y, P, D, DB and S. It
also checks the stacked PC and P at entry, all **155,648**
low-WRAM bytes across observations 0–18 and the following vector.
Normal and individually advanced playback agree on the 16 selected
native images and memory domain checks at 0–14 and 18. This checks
repeatability of the original. Desktop rendering, the full movie and
equivalent engine execution are separate tests.

## Establish the first vector

The saved CPU has A=$0100, X=$FF, Y=$06, P=$36, D=$0000, DB=$06 and
S=$02FF. It is native, with 8-bit operands and Z set. At V225 H0 the
address register still names $00:8106 while PC already reads $00:8107.
The two returns in the BSNESv115+ thread page identify the trailing
part of a slow opcode read. This interpretation depends on the pinned
Linux 2.11 Waterbox module. See [CPU::read](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/memory.cpp)
and [the substeps and DMA edges](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp).

| LoROM file | SNES bus | Operation and consequence |
|---|---|---|
| $000103 | $00:8103 | `LDA $09CE` reads the pending post in 32 clocks. |
| $000106 | $00:8106 | `BEQ $8103` takes 22 clocks with Z set. Two of the four trailing fetch clocks have elapsed. |
| $040000 | $08:8000 → $7E:2000 | The [relocated NMI](../native-code/x3/x3-interrupts.md) saves the interrupted context and tests the post. |
| $040326 | $08:8326 → $7E:2326 | `MVN $00,$00` copies 80 bytes for the active descriptor, at 52 clocks per byte. |
| $00012E | $00:812E | Clear the consumed request. $00:8131 is the observation after that store. |
| $001C54 | $00:9C54 | The first player call follows the pause, task and stage gates. |

The serialized CPU and secondary clock counters uniquely select two
unsettled clocks. The first half of the read already cost four. The
branch needs 22 − 4 − 2 = 16 more, followed by 94 for native entry.
The first vector therefore sees +110 and $00:8103 on the stack. Moving
the save to the first half of the same read would predict +114. This
distinction matters when reusing the [X2 method](p01-moth-boot.md).

## Account for transfers before the next wait

The task's four saved near returns are checked on the live stack at
$013B, $0136, $0134 and $012E. They unwind on display 3 through
$00:CCDF, $00:CB2B, $00:C5DB and $00:998C. The recording supplies
1,261 earlier bytes in five spans of bank $7F. They restore the list
controls, seven descriptors, companion buffer, palette and seven small
slots. The high word at $7F:D000 and both relocated code regions are
independently rebuilt from the image and compared with the initial state.

Each of the first three ordinary services costs 12,054 CPU clocks plus
4,376 for a 544-byte DMA. The output writes $80 to $420C with mode 1,
destination $26 and direct source $00:0902. Use the latched registers.
Re-reading the owner at $08D1 after the third task would drop that
display's transfers.

Setup occurs on line 0 at H12 plus the eight-clock divider residue.
The visible requests occur on lines 0–224 at H1104. Their non-repeat
lengths are 24, 64, 16, 88, 32 and 17. Only the first line of the last
run is visible. Charge 16 for setup and 16 per line, plus 16 on the
first line of each run. Allow one CPU cycle before the halt. Align
to the next eight-clock edge, then resume on the next boundary of the
interrupted six- or eight-clock cycle. Both alignments charge a full
period on equality. See [channel behavior](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/dma.cpp).

The 678 stalls cost 18,514 clocks. The first 6,102 equal 113 whole
idle loops, so omitting them leaves the second vector unchanged.
Omitting 6,216 on display 2 predicts $00:8106 at +134 on display 3,
where the actual vector stacks $00:8103 at +108. This adjacent check
distinguishes the models. Ordinary DMA costs 87,040 clocks
across 20 starts and 10,816 bytes. Both commands on display 3 take
3,180 device ticks. Apply line stalls during the polling instructions
as well. The page and command counts below include successful reads.

## Checkpoints for the engine

NMI, RTI, admission ($00:8108), player and cleared are elapsed master
clocks from the same display's V225 H0, including refresh. DMA and
HDMA are durations. A dash means the site was absent.

| Display | Stacked PC | NMI | DMA | HDMA | RTI | Admission | Player | Cleared | Page/command |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---|
| 1 | $008103 | 110 | 4,376 | 6,102 | 17,060 | 17,160 | — | 18,684 | — |
| 2 | $008103 | 108 | 4,376 | 6,216 | 17,058 | 17,158 | — | 18,682 | — |
| 3 | $008103 | 108 | 4,376 | 6,196 | 17,058 | 17,158 | — | 139,026 | 14/49, 11/49 |
| 4 | $008103 | 110 | 8,496 | 0 | 16,762 | 16,862 | — | 65,730 | 2/50 |
| 5 | $008103 | 106 | 4,376 | 0 | 12,234 | 12,334 | — | 14,754 | — |
| 6 | $008106 | 110 | 4,376 | 0 | 12,238 | 12,360 | — | 14,780 | — |
| 7 | $008106 | 132 | 4,376 | 0 | 12,260 | 12,382 | — | 14,802 | — |
| 8 | $008103 | 126 | 4,376 | 0 | 12,254 | 12,354 | — | 14,774 | — |
| 9 | $008106 | 126 | 4,376 | 0 | 12,254 | 12,376 | — | 14,796 | — |
| 10 | $008103 | 120 | 4,384 | 0 | 12,256 | 12,356 | — | 14,776 | — |
| 11 | $008106 | 128 | 4,384 | 0 | 12,264 | 12,386 | — | 14,816 | — |
| 12 | $008106 | 118 | 4,376 | 0 | 12,246 | 12,368 | — | 14,716 | — |
| 13 | $008106 | 122 | 4,376 | 0 | 12,250 | 12,372 | 93440 | 118,682 | 6/50 |
| 14 | $008106 | 126 | 4,376 | 0 | 12,254 | 12,376 | 94018 | 120,080 | 15/51 |
| 15 | $008106 | 130 | 4,376 | 0 | 12,258 | 12,380 | 95172 | 120,024 | 1/50 |
| 16 | $008106 | 132 | 8,512 | 0 | 16,800 | 16,962 | 97990 | 124,130 | 17/50 |
| 17 | $008106 | 118 | 4,376 | 0 | 12,246 | 12,368 | 93436 | 118,678 | 6/50 |
| 18 | $008106 | 122 | 4,376 | 0 | 12,250 | 12,372 | 94014 | 120,076 | 15/51 |

The next NMI enters with $00:8106 and +126. A blocked service or
a sprite-list interruption needs a separate return path. This prefix
alone cannot establish what interrupts the later task.

## Repeat the measurement

Use Python 3.14. Run `python -B tools/parity/native_x3_frost_origin.py`
to check the [public receipt](p02-frost-origin.json). For private
reproduction, set `XSHARP_TEST_ROM_X3` to the pinned X3 USA image.
Use `linux_x3_frost_capture.py` with `--pair PAIR --emulator EXE
--movie BK2 --image ROM --firmware CX4` and run once per `--mode`,
`normal` and `paused-a`. The [collector](../../../tools/parity/linux_x3_frost_capture.py)
uses muted Xvfb sessions and the recorded core. Keep the new pair
outside Git. Run the first command with `--pair PAIR --reference-dir
ROOT` where ROOT holds the private Frost Shield folder from
`linux_wram_reference.py`. Add `--write` to regenerate both files.
The [tests](../../../tools/parity/test_x3_frost_origin.py) use
`XSHARP_TEST_X3_FROST_PAIR` and `XSHARP_TEST_X3_CAPTURES` for these
folders. No frame, controller stream or save data enters this report.
