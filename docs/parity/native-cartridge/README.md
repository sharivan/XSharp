# Cartridge metadata and the first scheduler boundary

Use the project’s headerless USA images. Each [receipt](cartridge.json) binds the internal header, vectors, register program and task stack table to a SHA-1 revision and SHA-256 spans. Offsets are hexadecimal from byte zero, with no external copier header. Run `python -B tools/parity/native_cartridge.py --write`, stage the generated files and refresh the [coverage audit](../../reverse-engineering-coverage.md) with `python -B tools/parity/native_review_queue.py --write`.

## Image identity

The 21-byte title starts at `00:FFC0` (file `007FC0`). Fields at `FFD5..FFDB` are mapping, cartridge type, ROM and SRAM size codes, destination, maker and revision. The three headers use size code `0B` (2 MiB logical), zero SRAM code, destination `01` and revision `00`. X1 has FastROM LoROM mode `30`. X2 and X3 use `20` and cartridge type `F3` (Cx4). Maker `33` selects the extended header at `00:FFB0`. The ASCII maker occupies two bytes, the game code four, and the remaining fields are recorded in JSON. No extension is inferred for the legacy X1 header.

The little-endian words at `FFDC` and `FFDE` must be complements. Summing the bytes of the logical image, including both words, must also reproduce the second word modulo 65536. In the two shorter images the final 512 KiB is read twice for this sum. Coverage credits each physical file byte once. A successful sum alone cannot identify a revision.

| Game | Title | Mode/type | Maker/code | Physical bytes | Mirrored bytes | Complement | Sum |
| --- | --- | --- | --- | ---: | ---: | --- | --- |
| X1 | `MEGAMAN X` | `30/00` | `08` | 1,572,864 | 524,288 | `AA04` | `55FB` |
| X2 | `MEGAMAN X2` | `20/F3` | `08 ARXE` | 1,572,864 | 524,288 | `F648` | `09B7` |
| X3 | `MEGAMAN X3` | `20/F3` | `08 AR3E` | 2,097,152 | 0 | `BFAA` | `4055` |

## Reset and dispatch

The hardware fetches a word at `00:FFFC`. `SEI` masks IRQ, `CLC` clears carry and `XCE` exchanges the old E=1 with C=0. The native probe starts at `00:8003` with C=I=1, M8/X8, D=DB=0, S=`01FF` and a nonzero fill in low RAM. It stops before the first scheduler instruction, with no simulated interrupts or substituted calls. The instruction listings linked below explain individual opcodes. The test compares every installed ROM copy and the ordered register writes to independently parsed records.

All three parsers consume nine records and a terminator at bank `86` or `06`, offset `8000..8066`. Each control byte encodes the port count above bit 0 and one or two writes per address in bit 0. A little-endian port address precedes the payload. This yields 75 writes to 61 ports. Seven little-endian words at `8067..8074` supply initial stacks `013F..02BF` by `40`, stored at `0036 + 10h × slot`. The running S is `02FF`. Slot zero has both state and delay equal to one. The other six slots start inactive.

| Listing | Scheduler | First task | P | DB | $4200 | IRQ masked by I |
| --- | --- | --- | --- | --- | --- | --- |
| [X1](../native-code/x1/x1-boot-scheduler.md) | `80:8099` | `80:852C` | `B1` | `86` | `B1` | no |
| [X2](../native-code/x2/x2-boot-scheduler.md) | `00:80F8` | `00:81D7` | `B5` | `06` | `B1` | yes |
| [X3](../native-code/x3/x3-boot-scheduler.md) | `00:80FB` | `00:81DA` | `B5` | `06` | `B1` | yes |

X1 executes `CLI` at `80:8093` after storing `B1`. The other two still have I set. NMI is independent of I. X1 enables FastROM at `00:420D` and clears low WRAM in odd word pairs from `1F9F` through `0001`. The register parser has already exhausted `0000`. The corresponding even word loops clear `0000..1FDD` in X2 and `0000..1FE1` in X3. X3 then clears the word at `1FFE`, rewriting the zero bank of the last jump.

## Vector resolution

Each active 16-bit vector selects a bank-zero address. For an interrupt the following four bytes form a JML instruction. X1 fetches it directly in ROM. X2 and X3 install three templates from `06:8075..8080` in low RAM. The handler may itself reside in a second copy. The two source columns refer to the physical image. The hardware reset entry has no installed interrupt stub. Reserved words are retained only as metadata.

| Game | Mode | Vector | Word at | Entry | Source file | JML destination | Handler file |
| --- | --- | --- | --- | --- | --- | --- | --- |
| X1 | native | COP | `00:FFE4` | `00:FFAC` | `007FAC` | 80:8097 | 000097 |
| X1 | native | BRK | `00:FFE6` | `00:FFAC` | `007FAC` | 80:8097 | 000097 |
| X1 | native | ABORT | `00:FFE8` | `00:FFAC` | `007FAC` | 80:8097 | 000097 |
| X1 | native | NMI | `00:FFEA` | `00:FFA4` | `007FA4` | 80:8168 | 000168 |
| X1 | native | IRQ | `00:FFEE` | `00:FFA8` | `007FA8` | 80:84A1 | 0004A1 |
| X1 | emulation | COP | `00:FFF4` | `00:FFAC` | `007FAC` | 80:8097 | 000097 |
| X1 | emulation | ABORT | `00:FFF8` | `00:FFAC` | `007FAC` | 80:8097 | 000097 |
| X1 | emulation | NMI | `00:FFFA` | `00:FFAC` | `007FAC` | 80:8097 | 000097 |
| X1 | emulation | RESET | `00:FFFC` | `00:8000` | `000000` | — | — |
| X1 | emulation | IRQ/BRK | `00:FFFE` | `00:FFAC` | `007FAC` | 80:8097 | 000097 |
| X2 | native | COP | `00:FFE4` | `00:1FF7` | `03007D` | 00:80F2 | 0000F2 |
| X2 | native | BRK | `00:FFE6` | `00:1FF7` | `03007D` | 00:80F2 | 0000F2 |
| X2 | native | ABORT | `00:FFE8` | `00:1FF7` | `03007D` | 00:80F2 | 0000F2 |
| X2 | native | NMI | `00:FFEA` | `00:1FEF` | `030075` | 7E:2000 | 040000 |
| X2 | native | IRQ | `00:FFEE` | `00:1FF3` | `030079` | 7E:23C0 | 0403C0 |
| X2 | emulation | COP | `00:FFF4` | `00:1FF7` | `03007D` | 00:80F2 | 0000F2 |
| X2 | emulation | ABORT | `00:FFF8` | `00:1FF7` | `03007D` | 00:80F2 | 0000F2 |
| X2 | emulation | NMI | `00:FFFA` | `00:1FF7` | `03007D` | 00:80F2 | 0000F2 |
| X2 | emulation | RESET | `00:FFFC` | `00:8000` | `000000` | — | — |
| X2 | emulation | IRQ/BRK | `00:FFFE` | `00:1FF7` | `03007D` | 00:80F2 | 0000F2 |
| X3 | native | COP | `00:FFE4` | `00:1FFB` | `03007D` | 00:80F5 | 0000F5 |
| X3 | native | BRK | `00:FFE6` | `00:1FFB` | `03007D` | 00:80F5 | 0000F5 |
| X3 | native | ABORT | `00:FFE8` | `00:1FFB` | `03007D` | 00:80F5 | 0000F5 |
| X3 | native | NMI | `00:FFEA` | `00:1FF3` | `030075` | 7E:2000 | 040000 |
| X3 | native | IRQ | `00:FFEE` | `00:1FF7` | `030079` | 7E:23C0 | 0403C0 |
| X3 | emulation | COP | `00:FFF4` | `00:1FFB` | `03007D` | 00:80F5 | 0000F5 |
| X3 | emulation | ABORT | `00:FFF8` | `00:1FFB` | `03007D` | 00:80F5 | 0000F5 |
| X3 | emulation | NMI | `00:FFFA` | `00:1FFB` | `03007D` | 00:80F5 | 0000F5 |
| X3 | emulation | RESET | `00:FFFC` | `00:8000` | `000000` | — | — |
| X3 | emulation | IRQ/BRK | `00:FFFE` | `00:1FFB` | `03007D` | 00:80F5 | 0000F5 |

The table covers the installed state before later task writes. [X2 can redirect the IRQ](../native-code/x2/x2-service-7e23c0.md). A live WRAM fetch only counts in the [probe register](../cloud-reviews/follow-ups.md) when it still matches the source instruction. The fallback path is a loop, so a valid pointer does not imply that an exception recovers.

## XSharp boundary and open evidence

`MegaEDXCore/MegaEDX/SNESCore.cs` in `Init` tests the complement pair when choosing a header position. `MMXCore.cs` in `CheckROM` uses the title to select the game and also recognizes expanded layouts. Those gates alone do not distinguish an altered payload with an intact title and header. Research tools additionally require the exact SHA-1 revision. Keep these checks separate from runtime parity.

The tests establish CPU-visible stores on this bounded path. They leave actual port side effects, the instant of the first interrupt, scheduler wake-up and whole-scene equivalence open. No console time or device responses are inferred.
