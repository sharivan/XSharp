# X3 pause loading and return at stage 05

Frame zero is the private USA movie's initial state in BizHawk 2.11,
Lua 5.4 and BSNESv115+ with CX4. Playback stops immediately after that
sample. The following 306 steps use a controlled first pad. These are
equipment timing probes, separate from whole-scene movie parity.

Only Start is asserted, on steps 8–9, 80–82, one step listed below and
160–162. The first pair never opens the menu. Step 80 begins the fade
from brightness 15. Checkpoint 0, object tile 2, background tile 0 and
HP 22 stay constant. The stage-2 saved brightness rule is outside this
case. `$1F5B` reads zero throughout the stage-5 frame samples.

| Trial | One-step Start | Fourth ID / bytes | Stage job | First `$C6D9` | Close | Return `$CB2B` | Unique RGBA |
|---|---:|---:|---:|---:|---:|---:|---:|
| pulse | 126 | 8E / 1152 | 113–145 | 127 | 160 | 219 | 107 |
| blocked | 126 | 8B / 640 | 112–144 | 126 | 126 | 185 | 109 |
| single | 127 | 8E / 1152 | 113–145 | 127 | 127 | 186 | 109 |

The two ordinary trials keep the recorded availability. In **blocked**
the Lua callback sets bit 7 of WRAM `$1F5D` at `$00:CBB2` on step 110 and
restores the original zero at `$00:CC03` on 112. This is the unavailable
Zero policy used by the existing stage-2 brightness probe. Only this
trial writes to WRAM. The ROM, recording and firmware remain unchanged.

## Input boundary

On page 0 the fourth expansion begins at 110 and returns through
`$00:B816` at 111. On page 4 the smaller request also ends at 110.
Both transfers go to VRAM word `$6800`. `$00:CC27` posts ID `$0E` at
113 or 112. `$F5` changes from zero to one by `$CC2A` and remains one at
`$CC4F` on the next step. The menu enters substep 2 at 117 or 116 and
starts to brighten at 118 or 117. Phase 2 starts eight steps later.
The dispatcher reaches `$C6D9` one step after that phase change.

On **pulse**, raw `$A8` sees Start at 126. Mapped `$0A0E/10/12` remain
zero. On 127 the raw button has already been released. The next edge
at 160 closes the menu. Moving the same pulse to 127 closes it there.
With **blocked**, 126 is already an eligible visit. The first changes
against **pulse** are at 110 for memory and 118 for RGBA in **blocked**,
and 126 for memory and 129 for RGBA in **single**.

## Transfer before the fade

The first 11,776 bytes at `$7F:0000` match the initial VRAM bytes
`$2200..4FFF` by step 125 on page 0, 124 on page 4. The whole expansion
is 19,456 bytes. The worker finishes at 145 or 144. The first match
thus precedes completion of the worker. The window in VRAM changes
at step 104 and returns to its initial contents at close + 20.

Relative to the mapped closing edge, `$A6` is 320 on +11 through +18.
At `$00:CCA4` on +18 the worker is still busy for **single** and
**blocked**, idle for **pulse**. It has cleared in every trial by
`$CCA7` on +19, before `$CCAD`. The mode `$80` queue entry transfers
11,776 bytes from `$7F:0000` to VRAM word `$1100` on +20. Before
`$7E:226D` at V233 H17 and at `$7E:2270` the video window still differs.
At `$7E:2271`, 97,114 reported cycles after the first callback, V42
H85 or H86, both digests match the original. `$00:CCB3` sees that
match again. The worker can reuse its buffer before the end of this
same step. A frame-end check alone misses the overlap.

`$40` reads 2 on +20 through +33. `$50` is zero at all sample boundaries.
`$CB2B` returns at +59, the fade starts at +60, brightness reaches 15
at +67 and the RNG changes again at +69. The RNG is one independent
activity marker. It cannot certify the whole gameplay update.

The [CPU study](../native-code/x3/x3-shared-00cc03.md) checks the stage
selector and resource mapping. Its synchronous worker grants do not
measure video time. The [clock comparison](../native-x3-pause-clock/README.md)
uses these live input and brightness samples separately.

## Reproduction

Run `tools/parity/linux_x3_pause_staging.py` with `--pulse DIR1`, `--blocked DIR2`
and `--single DIR3`, three distinct private folders. For new captures use
`--capture --emulator PATH --movie PATH --rom PATH --cx4 PATH` with the
input identified by [paired.json](paired.json), Mono, Xvfb and Pillow.
Supply `--baseline DIR` to check step zero against the original
[climb prefix](../native-x3-contact-mirror/movie.md). Use `--write` to
regenerate these two text files after verification. Keep every capture
folder outside Git.

Each branch compares normal speed and individually paused stepping at
100% with sound muted. The checks cover 921 paired samples,
five memory domains, player and camera fields, dimensions, RGBA, PNG
and all three observer logs. Both modes use the same observer. Across
six runs the process logs include 6 Waterbox mismatch warnings
and 12 X11 BadMatch reports. These remain visible in the receipt.
No compared sample differed within a pair.

The receipt stores changes only for the named columns from step 80
through close + 69. Each row applies until the next change. Brightness
includes the forced blank bit. Expansion rows give ID, start, end and
byte length. DMA entries give step, bus source, length and VRAM word.
Raster rows give PC, V, H and elapsed callback cycles since `$7E:226D`.
The aggregate hashes cover private files and ordered image digests.
