# X3 opening before the first demo

At frame 10812 the old word at `$D6` is `$0400`. The [selector](../native-code/x3/x3-shared-008913.md)
sets `$3A` to two and stores a single byte at `$00:8928`. The first worker wait
already sees `$04FF`. The word stays there through entry to `$00:89EC`,
including the intervening bank-seven scene. The old high byte explains the
one unmatched field in the [short test](movie.md). It is not a camera target
at this point. See the [continuous run](exit.md) for the later owner.

| Observed CPU site | Frames, inclusive | Calls | Evidence |
| --- | --- | ---: | --- |
| `$00:8913` | 10812, 10888, 11563 | 3 | Byte offsets 0, 2 and 4 |
| `$00:8935` | 10812–10822 | 11 | First slot reports 1 once and 2 ten times |
| `$00:893F` | 10823 | 1 | Slot clear before list `$06:F571` |
| `$00:897C` | 10825 | 1 | Main and sub masks `$13` and `$12` |
| `$00:89BE` | 10888–11037 | 150 | Two active animation records |
| `$07:80E4` | 11039–11174 | 48 | Return from command five before processing the line records |
| `$7E:24AE` | 11039–11177 | 277 | Interrupt index increments modulo 256 |
| `$07:80F5` | 11041–11178 | 57 | 48 releases and nine busy polls |
| `$07:8111` | 11178–11272 | 95 | Slot still busy on every yield |
| `$07:814F` | 11273–11435 | 163 | Wait for `$0D55` |
| `$07:8165` | 11436–11561 | 126 | Countdown from 126 to one |
| `$07:816E` | 11562 | 1 | Restore family zero, index four, substate four |
| `$00:89EC` | 11594 | 1 | Stage still 17. It is zero by frame end |

The nine extra polls follow calls 5, 20, 21, 22, 23, 27, 35, 36, 37 at
`$07:80E4`, starting with call one. The pending byte is set at 12 even
and 48 odd handler entries. At the last poll the vector is already back
at `$7E:23C0`. The [expiry path](../native-code/x3/x3-shared-0088a2.md)
also clears `$1FDD`. Do not infer 48 distinct hardware transfers by counting
successful polls.

## CPU control

Start with the observed word, clock `$C8`, RNG `$28EE` and playback byte `$50`.
Run the reset copy and enter the main scheduler at `$00:8864`. All eleven
fields agree at each of the four handoffs at frames 10887, 11038, 11562
and the loader call on frame 11594. The CPU test checks the 8-bit store
again with four distinct high bytes and delayed worker controls.

The isolated worker retires on its own stack at the first opportunity.
The probe supplies one sample per line and the two halves of the IRQ on
each main grant while the vector is active. It sees one wait instead of
eleven at `$8935`, 48 polls instead of 57 at `$80F5`, one yield instead of
95 at `$8111` and 96 handler calls instead of 277. The remaining counted
sites agree. The synthetic run does not measure rendering time, CX4
arithmetic, Start interruption or XSharp scene behavior.

## Repeat with the project X3 revision

Two private BizHawk 2.11 Linux processes started the cartridge on
BSNESv115+ with CX4, Lua 5.4, muted audio, a 100% throttled clock and
zero frame skip. Neither injected any controller input. Each used its
own Xvfb display with MIT-SHM disabled. A continuous run and a second
run paused before each sample agreed on all 783 images
(PNG and decoded RGBA), 1,037 bus callbacks and one hash
per frame for WRAM, VRAM, CGRAM, OAM and APURAM. The normal and paused
logs contain 2 and 2 X11 BadMatch warnings, respectively.
Waterbox hash warnings total 0. This checks repeatability on
one core. No full XSharp scene was compared.

Run from the repository root with Python and Pillow. Use a new private
directory outside Git. Replace `--capture` with `--write` on an existing
capture to regenerate the public report. For the optional regression,
set `XSHARP_TEST_X3_INTRO_PAIR` to this directory.

```sh
p=tools/parity/linux_x3_attract_intro.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Keep all ROMs, firmware, states, inputs, images and raw logs private.
