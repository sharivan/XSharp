# P04 · Mega Man X2 USA from power-on

**ENG-20261229-01.** The X2 recording *Chop Register Floor Travel With CSG*
starts from power-on without a saved core or save RAM. On Linux the first
state is available **before input 1**. Both private runs reach observation
7,600. The [receipt](p04-power-on.json) contains counts and digests for
comparison. It contains no movie or machine state.

An earlier normal-speed attempt stopped before recording the last state.
The emulator automatically paused when it reached the end of the movie.
The repeated run requires uninterrupted playback up to that point, a
pause at the last sample and read-only mode throughout. The stepped run
requires the pause after each advance. The incomplete attempt is excluded.

| Check | Result |
| --- | ---: |
| Inputs, followed individually and at normal speed | 7,600 in each run |
| Matching low-WRAM samples of 8,192 bytes, including zero | 7,601 |
| Lag flags after input, retained in the trace | 43 |
| CPU callbacks during the first 1,200 displays | 5,735 identical |
| Encoded PNG, decoded 256 × 224 RGBA and WRAM, VRAM, CGRAM, OAM hashes | 32 matching observations |

## How to compare the Windows reader

* For state zero preserve the core's initial WRAM. At this point fields
  normally used for gameplay have not been initialized. Do not infer a
  level, a valid player or a checkpoint from their first values.
* Hash the concatenation of low WRAM in display order, beginning with
  bytes $0000–1FFF of state zero. The SHA-256 is
  `7DF82696ECE73ACBBCCD2D1C84FFB1EA8140C3E80953A33FE907E4649117A9A2`. Compare the same order without suppressing lag.
  The separate trace digest in the receipt uses the Linux LF convention.
* The register callbacks use the number of the observation **after**
  the current input. At the first vector on display 3 the stacked PC
  is $00:8100. The later $00:8105 sees a pending byte of $FF and the
  old pass counter zero. The first pass enters $00:81D7.
* The [project reader](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp/Engine/Demos/MovieSceneTrace.cs#L47-L63)
  rejects this startup kind in `MovieSceneTrace.RequireStartup`.
  The legacy state-based path needs a separate power-on start before
  consuming input one. These observations test the original core only.

## Controller handoff

The rows sample registers and bytes **before** each instruction. Columns
$A8, $AA and $AC are 16-bit current, previous and rising controller bits.
The remaining columns are bytes in hex. The observed PCs run with
M8, X8, D=0 and DBR=$06 in slot zero. For these bank-zero ROM locations
subtract $8000 for the headerless file offset.

| Display | PC | $A8 | $AA | $AC | $38 / $39 | $3B | $3C |
| ---: | --- | --- | --- | --- | --- | --- | --- |
| 447 | $00:8363 | 1000 | 1000 | 0000 | 00 / 00 | 00 | 0 |
| 447 | $00:8372 | 1000 | 1000 | 0000 | 00 / 00 | 00 | 0 |
| 448 | $00:8815 | 0000 | 1000 | 0000 | 00 / 00 | 00 | 0 |
| 636 | $00:887D | 1000 | 0000 | 1000 | 00 / 02 | 00 | 0 |
| 636 | $00:8883 | 1000 | 0000 | 1000 | 00 / 02 | 00 | 0 |
| 637 | $00:904E | 1000 | 1000 | 0000 | 02 / 00 | 00 | 0 |
| 711 | $00:9154 | 0000 | 0000 | 0000 | 02 / 02 | FF | 0 |
| 748 | $00:9170 | 0400 | 0000 | 0400 | 02 / 02 | DA | 0 |
| 748 | $00:9185 | 0400 | 0000 | 0400 | 02 / 02 | F0 | 1 |
| 754 | $00:918B | 1000 | 0000 | 1000 | 02 / 02 | EA | 1 |
| 795 | $00:9201 | 0000 | 0000 | 0000 | 02 / 04 | 00 | 1 |
| 795 | $00:9216 | 0000 | 0000 | 0000 | 02 / 04 | 00 | 1 |

At 447 held Start is enough to reach the store at $00:8372. The low
accumulator byte is $10. At $00:812B that byte is in $1FAD, and it is
clear by $00:8815 on 448. Treating it as a stage number during the
opening loses its temporary role. The next opening test at $00:887D
reads the high edge byte $AD. Its successful path reaches $00:8883 on
636. Holding across 637 cannot create another edge.

The [title code](../native-code/x2/x2-shared-0084ef.md) reaches its
first poll at 711. Down on 748 writes the new row at $00:9170 and
resets the timer. Start on 754 reaches $00:918B. The subsequent indirect
jump at $00:9201 dispatches through the table at $00:9204 to $00:9216.
The [CPU controls](../../../tools/parity/test_x2_power_input.py) supply
neighboring inputs independently of these movie positions.

## Why a display need not advance a task

Across 1,160 observed vectors, 184 see $09CE already set, all in slot
zero. The interrupt counter $09CF still increments. $7E:2034 publishes
$FF before the controller reader at $7E:25DB. There are 976 calls to
$00:8105 and 976 clears at $00:812B. The end-of-scan clear at $00:8125
sees zero on all 17 visits. The other observed late path at $00:819D
sees $FF on 126 visits. The [scheduler](../native-code/x2/x2-boot-scheduler.md)
and [NMI](../native-code/x2/x2-interrupts.md) explain these distinct sites.

The [transfer wrapper](../native-code/x2/x2-service-008457.md) first
runs on display 234. The three visits to $00:837B return through
$00:8456 at 238, 257 and 321. The pass stays $C3 for all three calls.
The 87 vectors at 235–321 republish the pending byte without creating
87 additional passes. The clear on 321 precedes the next normal
admission on 322. The receipt lists every observed transfer pair and
all ten intervals of a previously set post.

## Reproduce

Run `python3 -B tools/parity/linux_x2_reset_movie.py` for the public
receipt checks. For private verification supply `--private DIR` with
`normal` and `paused-a` subdirectories. To gather both in a fresh private
location outside Git also use `--capture --emulator EXE --movie BK2
--rom SFC --cx4 FIRMWARE`. Only an inspected private pair can be used
with `--write`.

Each run uses a separate Xvfb display, muted BizHawk 2.11 with Lua,
BSNESv115+, the reviewed USA ROM, CX4 and the movie's sync settings.
The probe reads the original state without supplying controller inputs
or writing memory. The stored warning counts distinguish X11 BadMatch
and Waterbox hash messages. Paired reproducibility is native evidence.
It does not establish a managed replay or scene parity.
