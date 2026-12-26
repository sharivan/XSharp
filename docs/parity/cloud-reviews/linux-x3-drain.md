# X3 stage 04 water release on the fast PPU

Image SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. BizHawk 2.11 Linux, BSNESv115+, Lua 5.4, NTSC non-interlace, fast PPU, muted Xvfb, clock throttle at 100%, frame skip off. The [machine-readable observations](linux-x3-drain.json) cover four consecutive advances per trial around the last visible column. See the [initial water check](linux-x3-water.md).

The last column at X=0 survives for 43 rows on the original walk and 46 with Y held. The boundary in these trials depends on **when the TM store finishes**. At raw horizontal clock 512 the current line has no water. At 514 it retains water. The reported H dot is 128 in both cases. A constant row, H alone or the remaining number of instructions in the drain handler cannot capture all three effects.

## Input-only variations from the prepared route

Start with the same CP1 power-on recipe and branch from the state at 4380. Let d be the advance number minus 4380 minus the delay. Press Right while d is positive and player X is below 4690. The delays in table order are 0, 7, 16, 0, 4, 27. The third case pulses Y on multiples of eight including the wait. The historical key `duck` has no Down input. Dash adds A at d=2..32. Jump adds B at d=2..16 and Y when d modulo 8 is one and d is below 60. The last case holds Y throughout. No actor, status or transfer edits occur on these six branches.

The entry sample is taken before the advance at X=4581. Action and counter at entry are bytes `$09DA` and `$09CC`. The next pair reports `$09DA/$0A7D` at `$04:D1EF`. Elapsed master clocks start at `$7E:2000`, 32 after `$00:1FF3` in each NMI. The final columns give the completed store and the image difference against BG3 hidden.

| Input | Entry | Action / counter | Exit | Helper | Slots | Elapsed | V / H | Raw H clocks | Rows |
| --- | ---: | --- | ---: | --- | ---: | ---: | --- | ---: | ---: |
| Walk | 4439 | `04/E7` | 4996 | `1E/00` | 16 | 109668 | 43 / 170 | 680 | 43 |
| Delay 7 | 4447 | `04/EF` | 5004 | `1E/00` | 16 | 109662 | 43 / 163 | 654 | 43 |
| Delay 16 and Y pulses | 4458 | `04/FA` | 5015 | `1E/00` | 16 | 109668 | 43 / 171 | 684 | 43 |
| Dash | 4406 | `14/C6` | 4963 | `1E/00` | 16 | 109660 | 43 / 165 | 662 | 43 |
| Jump and shoot | 4444 | `04/EC` | 5001 | `1E/00` | 16 | 109668 | 43 / 166 | 664 | 43 |
| Hold Y | 4469 | `04/05` | 5026 | `1E/01` | 17 | 114002 | 46 / 226 | 906 | 46 |

## Execution order

Each cell gives elapsed clocks, V and H at the callback. `$39:B829` is the next fetch after `STA $212C`. Its timestamp also identifies completion of this six-clock bus access. The write hook sees PC already advanced. On the walk its absolute clock is 1785102498. The bus completes at 1785102504. In the walk HDMA control a 40-clock delay intervenes before the hook, leaving the final six clocks intact.

| Callback | Walk | Delay 7 | Delay 16 and Y pulses | Dash | Jump and shoot | Hold Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| `$7E:2000` | 0 / 225 / 33 | 0 / 225 / 28 | 0 / 225 / 33 | 0 / 225 / 29 | 0 / 225 / 28 | 0 / 225 / 29 |
| `$39:B861` | 108698 / 42 / 268 | 108692 / 42 / 262 | 108698 / 42 / 269 | 108690 / 42 / 264 | 108698 / 42 / 264 | 113032 / 45 / 324 |
| `$39:B876` | 108926 / 42 / 325 | 108920 / 42 / 319 | 108926 / 42 / 326 | 108918 / 42 / 321 | 108926 / 42 / 321 | 113260 / 46 / 41 |
| `$04:D1EF` | 108988 / 43 / 0 | 108982 / 42 / 333 | 108988 / 43 / 1 | 108980 / 42 / 335 | 108988 / 42 / 336 | 113322 / 46 / 56 |
| `$39:B87A` | 109370 / 43 / 95 | 109364 / 43 / 89 | 109370 / 43 / 96 | 109362 / 43 / 91 | 109370 / 43 / 91 | 113744 / 46 / 162 |
| `$39:B81C` | 109488 / 43 / 125 | 109482 / 43 / 118 | 109488 / 43 / 126 | 109480 / 43 / 120 | 109488 / 43 / 121 | 113862 / 46 / 191 |
| `$39:B826` | 109638 / 43 / 162 | 109632 / 43 / 156 | 109638 / 43 / 163 | 109630 / 43 / 158 | 109638 / 43 / 158 | 113972 / 46 / 219 |
| Write hook $06:212C | 109662 / 43 / 168 | 109656 / 43 / 162 | 109662 / 43 / 169 | 109654 / 43 / 164 | 109662 / 43 / 164 | 113996 / 46 / 225 |
| `$39:B829` | 109668 / 43 / 170 | 109662 / 43 / 163 | 109668 / 43 / 171 | 109660 / 43 / 165 | 109668 / 43 / 166 | 114002 / 46 / 226 |

The live controller has D=`$1D78`, M=1, X=1 at `$39:B861`. Its height at +4 reaches 1533 and 1534 on the preceding updates. The release increments 1534 to 1535, enters `$39:B876`, calls `$04:D1EF` and returns at `$39:B87A`. Each input-only case then reaches the TM write in 970 clocks from `$39:B861`, despite reaching that routine at different times. The NMI published TM/TS `$17/$13`. The event writes `$13` to TM and zero to TS, W34SEL, CGWSEL, CGADSUB and TMW in that order. At `$39:B860` the wet bit and `$08D1` are zero. Slot status is still `$41` and `$C4` still reads `$80`. The post-advance image has zero slot status. The next NMI has `$420C` writes 0, 0 and leaves `$C4` clear.

## Isolating work before the store

The seven scanned pools include short effects starting at `$0B48`. The six large ranges alone yield 16 active records on each input route. The extra charged effect is `FF.01.01.00` at `$0B48`, using status, type, phase and substep at +0, +10, +1 and +2. The path from `$00:DC2D` up to `$00:DC3E` takes 115 instructions and 3258 clocks on charge, versus one and 22 on walk. It visits `$01:84C1`, [`$04:B94A`](../native-code/x3/x3-pool-f8a4-01.md) and `$02:D636`. The pending `$A2` request adds a 96-byte CGRAM transfer. The interval from `$7E:209C` up to `$7E:20BB` takes 12 instructions and 1090 clocks versus one and 22.

The following interventions are counterfactual controls on the release advance. They retain the same preceding player position, animation and image index as their own baseline. The first two omit one or all eight active type `$33` records before the NMI. The next two set bit 4 of `$0A7D` or set `$09DA` to `$1C` from `$39:B861` until `$39:B87A`. The last two mask only the short effect from `$00:DC2B` until `$00:DC3E`. The latter also clears `$A2` at the NMI jump.

| Case | Elapsed | V / H | Helper instructions | From `$39:B861` | `$0A7B/$0A84` | Rows |
| --- | ---: | --- | ---: | ---: | --- | ---: |
| `walk-one` | 108632 | 42 / 252 | 14 | 970 | `80/00` | 42 |
| `walk-eight` | 100730 | 36 / 322 | 14 | 970 | `80/00` | 36 |
| `walk-bit` | 109492 | 43 / 126 | 9 | 794 | `00/40` | 42 |
| `walk-other` | 109354 | 43 / 91 | 4 | 656 | `00/00` | 42 |
| `charge-small` | 110766 | 44 / 99 | 14 | 930 | `80/00` | 43 |
| `charge-small-low` | 109704 | 43 / 175 | 14 | 970 | `80/00` | 43 |

The ordinary helper visits 14 instructions and publishes `$80/$00` at `$0A7B/$0A84`. Clearing only bit 0 of `$0A7D` on the charged route at `$39:B861` preserves the full path and time. Clearing `$A2` alone earlier reduces elapsed time to 112894 clocks. Skipping the request also removes setup code.

### DMA and HDMA

Each suppression clears low A for one store and restores it at the next fetch. The verifier checks P, the original A and the entire sequence of instruction PCs through `$39:B829`. `md` suppresses all observed MDMA starts in this NMI. `hd` suppresses only the `$80` re-enable at `$7E:2316`. The two single-transfer controls suppress either the 544-byte OAM start at `$7E:2073` or the palette start at `$7E:20B6`. These runs measure timing. No paired pixel claim is made for a disabled channel.

| Case | Bus elapsed | Earlier by | V / H | +40 intervals | −40 intervals |
| --- | ---: | ---: | --- | ---: | ---: |
| `walk-md` | 105132 | 4536 | 40 / 59 | 76 | 76 |
| `walk-hd` | 109580 | 88 | 43 / 148 | 45 | 44 |
| `sprint-md` | 105124 | 4536 | 40 / 54 | 76 | 76 |
| `sprint-hd` | 109532 | 128 | 43 / 133 | 45 | 43 |
| `jump-md` | 105124 | 4544 | 40 / 53 | 76 | 76 |
| `jump-hd` | 109532 | 136 | 43 / 132 | 45 | 43 |
| `charge-md` | 108682 | 5320 | 42 / 260 | 80 | 79 |
| `charge-hd` | 113914 | 88 | 46 / 204 | 48 | 47 |
| `charge-pal` | 113170 | 832 | 46 / 18 | 80 | 79 |
| `charge-oam` | 109474 | 4528 | 43 / 117 | 80 | 80 |

The longer interval is visible **after** the instruction starting the transfer. The interval beginning at `$7E:2076` on walk spans 4574 clocks with OAM and 30 without it. On charge it spans 4566 and 30. At `$7E:20B9` on charge the pair is 816 and 24. Each comparison retains intervals with other timing changes separately. A 40-clock change is consistent with moving a DRAM refresh across an instruction boundary. There is no direct per-refresh callback here. The total includes changes in alignment and HDMA. Avoid adding the isolated reductions as fixed costs.

### Distinguishing two writes in dot 128

For these five pairs change only the byte count presented by Y at `$7E:2059 STY $4305` and restore Y=544 at `$7E:205C`. The CPU follows the same PC sequence as on the corresponding input route. The OAM contents can change. Compare each case only with its own BG3-hidden twin.

| Input and length | Elapsed | V | H | Raw clocks | Rows in the four images |
| --- | ---: | ---: | ---: | ---: | --- |
| `wait-len531` | 109516 | 43 | 127 | 508 | 224, 224, 42, 0 |
| `walk-len527` | 109492 | 43 | 126 | 504 | 224, 224, 42, 0 |
| `walk-len528` | 109500 | 43 | 128 | 512 | 224, 224, 42, 0 |
| `charge-len500` | 113610 | 46 | 128 | 514 | 224, 224, 46, 0 |
| `walk-len529` | 109514 | 43 | 131 | 526 | 224, 224, 43, 0 |

Solve for the two-clock phase of `$00:1FF3` at V=225 and the possible 1360-clock line 240 using every recorded V/H in that NMI. Other lines use 1364 clocks. Include both long dots when predicting H. The elapsed time at the bus includes the 32-clock jump when measured from `$00:1FF3`. Subtract the completed lines since V=225 and add back four clocks if line 240 was short. This gives the raw clock within V.

For these non-interlaced, 224-row samples and the default fast PPU setting, `rows = V − (raw <= 512)`. The first visible line is V=1. In each of the 17 paired controls every changed pixel lies in the contiguous prefix at X=0. Both previous images change on all 224 rows and the following image has no change. The six additional runs with the observer removed reproduce the original memory hashes and images. This is a core-specific measurement at one window edge. Hardware, other PPU modes and XSharp whole-scene replay remain open.

## Core sources and reproduction

- [Fast PPU defaults](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/interface/configuration.hpp#L43) and [line preparation](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/ppu-fast/ppu.cpp#L69-L101).
- [CPU write ordering](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/memory.cpp#L51-L88), [stepping](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp#L10-L16), [refresh](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp#L54-L61) and [DMA scheduling](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp#L170-L210).
- [Short line](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/ppu/counter/counter-inline.hpp#L34-L41) and [dot conversion](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/ppu/counter/counter-inline.hpp#L66-L75).

Keep private recipes, inputs, states, observations and emulator files outside Git. Use `python -B tools/parity/linux_x3_drain.py FIRST --capture --private-recipes RECIPES --emulator PATH/EmuHawk.exe --rom X3 --cx4 CX4 --timeout 5600` with an unused directory. Repeat into another fresh directory. Verify with `FIRST --repeat SECOND`. Add `--markdown` to regenerate this guide. The two recorded runs agreed on 105 CSV files, 208 PNGs, 464 memory blocks and 52 event receipts. The public tests use the checked summary and synthetic controls without shipping these files.
