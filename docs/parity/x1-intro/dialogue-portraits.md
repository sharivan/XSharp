# X1 Intro dialogue portraits

This covers enemy-bank actor `$3C` in [clip 6](6.json), X1 USA Rev 1 (SHA-1 `C65216760BA99178100A10D98457CF11496C2097`). All sample numbers are zero-based and include the starting state. Evidence comes from the CPU routines and the archived low 8 KiB of WRAM. A visible sample here means that the actor requested presentation. The capture does not establish which video sample first displayed each pixel.

## Allocation and initialization

* The warning sets up the text window at `$83:D4F5` and jumps to `$83:D846`. The latter calls `$82:8321` to find the first free 64-byte record in `[$0E68,$1228)`. On success it sets the occupied byte, ID `$3C` and variant 1.
* The farewell starts the window at `$88:9702` and jumps to `$88:979B`. It calls the same allocator twice, reading `$86:CB0E,Y` with Y descending from 1 to 0. The right speaker (variant 2) takes the former armor slot first. The left speaker (variant 0) takes the next free slot. A failed search exits the loop.
* `$87:ABA3` dispatches on +$01. Initialization at `$87:ABAE` sets phase 2, draw order +$12 to 6, +$18 to `$20`, +$31 to `$A8E8`, and assembly +$16 to `$7A`. It adds the unsigned X/Y pairs at `$86:D176 + 2*variant` to the current camera integers `$1E4D/$1E50`, writing only +$05 and +$08. Fractions +$04 and +$07 survive. After initialization the positions stay fixed. The linked carrier reads the replacement's integer X on its next update.
* +$10 comes from `$86:D194 + variant`. For +$11 the routine combines `$7F:8300[+$10]`, the mask at `$86:D18A + variant` and `$30`. The X portrait alone sets horizontal flip. Initialization falls through to the variant dispatch at `$87:ABF9`. All three records are already in phase 2 on their allocation sample. While +$02 is zero, the previous occupant's script bytes are still present. Only bit 7 of +$0E identifies a visible portrait. The hidden warning record retains `$01`.

| Speaker | Variant | Slot | Camera offset | Fixed X,Y in hex (8-bit fraction) | +$10 / +$11 | Occupied samples | Visible samples |
| --- | ---: | --- | --- | --- | --- | --- | --- |
| Vile | 1 | `$0EE8` | 192, 88 | `1CE3.40,0158.F0` | `70/38` | 988–1212 (225) | 1081–1212 (132) |
| X | 0 | `$0F28` | 64, 104 | `1C93.00,0168.00` | `6F/72` | 2200–2331 (132) | 2292–2331 (40) |
| Zero | 2 | `$0EA8` | 192, 104 | `1D13.BC,0168.44` | `71/3C` | 2200–2602 (403) | 2332–2602 (271) |

## Text and portrait order

The actor pass observes the text task before its next update. When using end-of-sample WRAM, drive the actor on sample *i* with the following bytes from sample *i − 1*.

* `$1F3C` counts explicit script cues. Text command `$8A` at `$80:E975` increments it and yields. The warning script at `$84:CB02` reaches cue 1 at 1080. The farewell at `$84:C8D6` reaches cues 1, 2, 3, 4 and 5 at 2291, 2292, 2299, 2331 and 2382. More than one cue can occur on a single page.
* `$1F3D` controls mouth resets. Both counters clear at `$80:E6D9`. Confirmation, scrolling and delay increment the hold byte at `$80:E7FE`, `$80:E89F` and `$80:E92C`. Their release paths clear it at `$80:E81D`, `$80:E91E` and `$80:E942`.
* `$0060` indicates that the text task is running. At `$80:E826` the ending command clears it and the cue counter, then sets the hold byte to 1. The warning ends at 1212 and the farewell ends at 2602. Both portraits remain allocated through that last text update.

## Speaker controllers

The script table for assembly `$7A` is `$AF:D808` via `$AF:A16E`. A selection (`$84:8F07`) loads the first image and full duration. Advancing (`$84:8EEA`) consumes an update and follows a signed relative loop on terminal flags. Selecting and advancing are mutually exclusive on these paths.

| Variant / handler | +$02 | Decision in dispatch order |
| --- | ---: | --- |
| Vile, `$87:AC5D` | 0 | Wait for a nonzero cue, then set step 1 and select script 3 (`$D84D`). |
| Vile | 1 | Release if the text task has ended. Otherwise submit the same image without advancing. Image 4 retains duration 8 and flags `$80` on all 132 visible samples. |
| X, `$87:AC14` | 0 | Wait for a nonzero cue, then set step 2 and select script 1 (`$D825`). |
| X | 2 | On cue 3, set step 4 and select script 0 (`$D81A`). Otherwise restart script 1 on every hold update, or advance when clear. |
| X | 4 | Release on cue 4. Otherwise advance script 0 even during a hold. |
| Zero, `$87:AC7F` | 0 | Wait for cue 4 exactly, then set step 1 and select script 5 (`$D857`). |
| Zero | 1 | Release if the text task has ended. Otherwise restart script 5 on every hold update, or advance when clear. Later cue 5 does not switch speakers. |

X shows image 0 at 2292, reloads it with a new script at 2300, switches to 2 at 2308 and to 3 at 2312. Script 0 loops only the last entry. Zero starts on image 5 at 2332, switches to 8 at 2338 and returns to 5 at 2342 because the previous sample has a hold. The first image retains a full six updates throughout the hold. Across the recorded dialogue Zero shows image 5 on 253 samples and image 8 on 18. With slower advancement, script 5 can also reach images 6 and 7. The release at `$82:8398` clears the words at +$00, +$02 and +$0E, preserving position. It runs at 1213 for Vile, 2332 for X and 2603 for Zero.

## Graphics requests and checks

`$87:ADD0` calls `$84:8FCA` before submitting via `$82:80B4`. The upload helper consumes bit 7 of +$17, then uses the image's relative descriptor at `$85:A8E8`. Images 1, 3, 6, 7 and 8 select an empty descriptor. For the other observed images, the two entries below target VRAM word addresses `$6600` and `$6700`. The table gives hexadecimal WRAM sources and hexadecimal byte lengths.

| Speaker / image | First transfer | Second transfer | Pairs |
| --- | --- | --- | ---: |
| Vile 4 | `$7F:02A0 + 0100` | `$7F:03A0 + 0100` | 1 |
| X 0 or 2 | `$7F:0000 + 01A0` | `$7F:01A0 + 0100` | 3 |
| Zero 5 | `$7F:04A0 + 01A0` | `$7F:0640 + 0100` | 214 |

To recheck, iterate the active eight-byte entries in `[$0500,$0500 + $A3)`. A script restart can enqueue another pair even with an unchanged image. Reading beyond the active portion would miscount previous transfers. A local replay of the three decision tables from the preceding text bytes reproduced phase, step, visibility, fixed position and all live script cursors, durations, flags and images across 760 occupied actor samples (443 visible), plus the request timing and three release boundaries. This verifies the interpretation against the original WRAM, independently of XSharp's HUD and translated text.
