# HG51B programs in X2 and X3

[Commented assembly](program.md) · [X2 spans](x2.json) · [X3 spans](x3.json) · [X2 polar commands](../native-cx4-polar/README.md) · [X3 preview](../native-cx4-preview/README.md) · [Window boundaries](../native-cx4-windows/README.md) · [X2 movie checks](../native-cx4-windows/movie.md) · [Command 08 execution](segments.md) · [Input directories](../native-cx4-inputs/README.md)

The two cartridges contain 3,051 decoded words each (6,102 bytes). Exactly 2 words differ in the surveyed window. Both differences select the bank for point reads. The CPU supplies the list address separately. X1 has no corresponding CX4 in the project revision.

| CX4 PC | SNES bus | Headerless file | X2 | X3 |
| --- | --- | --- | --- | --- |
| `08:3B` | `02:9076` | `011076` | `BC28  OR A, #$28` | `BC08  OR A, #$08` |
| `0A:C4` | `02:9588` | `011588` | `6428  LD A, #$28` | `6408  LD A, #$08` |

## Address and width conventions

Host setup starts at `$00:80D5` in X2 and `$00:80D8` in X3. With DBR 06 and 8-bit A and indices, the setup writes 44 and 01 hex to `$7F50–51`, the little-endian base `$028000` to `$7F49–4B`, then zero to `$7F4C`. The command service selects a page at `$7F4D–4E` and writes `$7F4F` to start at the selected word. A page contains 256 little-endian words, so host address = `$028000 + 512 × page + 2 × PC`. The CX4 PC counts words. Look up the low byte and the high byte separately with `native_lookup.py`.

A and the 16 general registers are 24-bit. MDR holds external bus data, MAR the bus address, DPR the internal RAM base and P the 15-bit page for far transfers. MULH and MULL split the signed 48-bit product. RAM.0, RAM.1 and RAM.2 select one byte of the internal RAM latch. K indicates a fixed register value. NZ are sign and zero, C is carry or no borrow and V is the model's overflow flag. No V-dependent branch occurs in the command 08 tests. The probe has no cycle or cache contention model.

Each SHA-256 span ends at the first `FFFF` of its page. The rest of the page must consist only of `FFFF`. This is a boundary observed in these images. A prefix that decodes and has valid local branch destinations can still contain unreachable words. Far transfers and dynamic dispatch require separate evidence. These words do not increment the 65C816 instruction totals.

| Page | SNES bus | File | Decoded words | Excluded suffix words |
| --- | --- | --- | ---: | ---: |
| [00](program.md#page-00) | `02:8000` | `010000` | 237 | 19 |
| [01](program.md#page-01) | `02:8200` | `010200` | 183 | 73 |
| [02](program.md#page-02) | `02:8400` | `010400` | 234 | 22 |
| [03](program.md#page-03) | `02:8600` | `010600` | 246 | 10 |
| [04](program.md#page-04) | `02:8800` | `010800` | 155 | 101 |
| [05](program.md#page-05) | `02:8A00` | `010A00` | 251 | 5 |
| [06](program.md#page-06) | `02:8C00` | `010C00` | 230 | 26 |
| [07](program.md#page-07) | `02:8E00` | `010E00` | 191 | 65 |
| [08](program.md#page-08) | `02:9000` | `011000` | 251 | 5 |
| [09](program.md#page-09) | `02:9200` | `011200` | 155 | 101 |
| [0A](program.md#page-0a) | `02:9400` | `011400` | 254 | 2 |
| [0B](program.md#page-0b) | `02:9600` | `011600` | 141 | 115 |
| [0C](program.md#page-0c) | `02:9800` | `011800` | 152 | 104 |
| [0D](program.md#page-0d) | `02:9A00` | `011A00` | 207 | 49 |
| [0E](program.md#page-0e) | `02:9C00` | `011C00` | 164 | 92 |
| 0F | `02:9E00` | `011E00` | 0 | 256 |

## Verification

Run `python -B tools/parity/native_cx4_programs.py` for both USA images. Use `--write` to regenerate the listings and the two directories. The [execution report](segments.md) has a separate check with a private CX4 data ROM. No ROM extraction step is required.

The instruction field definitions and arithmetic follow the [ares HG51B implementation](https://github.com/ares-emulator/ares/tree/620acad1fa87ad7e04abc1994621e21932693064/ares/component/processor/hg51b). Cross-check the data word order against [BizHawk 2.11's bsnes loader](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cartridge/load.cpp#L447) and the [bsnes processor](https://github.com/TASEmulators/BizHawk/tree/2.11/waterbox/bsnescore/bsnes/processor/hg51b). This is a software interpretation with cartridge measurements. Hardware timing is unverified.
