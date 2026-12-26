# X2 stage 01 · The first window pass waits one update

On frame 493 the hologram raises the transfer counter $1F38 twice. The small window
reads 16 and leaves its setup offset at zero. It requests font descriptor $0E on
frame 494, when both the count and the cursor are clear.

[CPU and managed controls](README.md) · [Public measurements](movie.json) · [Verifier](../../../tools/parity/linux_x2_hologram.py)

## Execution order

These are pre-instruction samples. An event between completed frames 492 and
493 belongs to frame 493. The clock at $09CC wraps independently of the movie
counter. The observer uses a nine-frame window, from 490 through 498, with ten
instruction sites and 50 hits. The window and the portrait have separate direct pages.

| Frame | Local visit | Observation |
| ---: | ---: | --- |
| 493 | 38 | $29:B485 runs at D=$0D58 with $1838 still free. The two $08:CA01 stores at the same D take $1F38 from 0 to 8 to 16. The reads at $08:CA04 confirm each store. |
| 493 | 38 | At D=$1838, $02:E521 sees $1F38=16 and $A4=16. At $02:E524 the low accumulator byte is 16. Execution reaches $02:E530 without the call at $02:E52C. |
| 494 | 39 | $02:E521 now sees 0 and 0. $02:E52C executes with Y=$0E and offset +2 already equal to 2. At $02:E530 the cursor is 8. |
| 495 | 40 | $02:E531 admits the next step. The block move at $02:E54B executes 32 times, from X=$0300 and Y=$BC00 through X=$031F and Y=$BC1F. |
| 496 | 41 | D=$0D18 makes a separate pair of uploads. The counter reaches 32. The window takes $02:E552 with +2=4 and finishes with +1=1, +2=0. |

### From opening through removal

Visit 1 is the first admitted update of the world actor at frame 456.
For this interval the movie frame equals visit + 455. End-of-frame WRAM shows
the following inclusive lifetimes within frames 455–847.

| Direct page | ID | First | Last |
| --- | --- | ---: | ---: |
| $0D58 | $5C | 456 | 846 |
| $1838 | $2A | 493 | 808 |
| $0D98 | $5C | 587 | 759 |

The worker byte $60 becomes 2 at frame 585. The text flag $1F50
rises at 586. Both are clear at 758.
The $1F51 changes occur at 680, 709, 710, 711, 717, 746, 747, 748, 757.
Within frames 493–846, the input word $0A0E rises to $1000 at 676
and returns to zero at 788. The controlled Start case
holds the button from visit 221 through text completion. Its managed
comparison checks the effect of the busy input. The full managed scheduler,
controller states outside this interval and whole-scene parity remain open.

## Reproduction

The two isolated Linux processes used BizHawk 2.11, Lua 5.4, BSNESv115+ and
the pinned CX4. The movie begins at a private saved state. Audio was disabled,
clock throttle was enabled at 100%, and turbo, seek and frame skipping were off.
One process paused at each sample. The other paused only at the two endpoints,
including the movie's automatic stop. All 968 consecutive images matched as
both PNG and decoded RGBA. All five memory hashes matched on each frame.
The concatenated low 8 KiB of WRAM matched the separate [prior receipt](../x23-movies/movies.json).
Both logs contain one Waterbox memory-block hash warning on load and two X11
BadMatch warnings. These warnings remain in the record. Two matching replays
establish repeatability on this setup only.

Run the [verifier](../../../tools/parity/linux_x2_hologram.py) from the repository
root with the private inputs outside Git. Use the Moth Stage recording identified
by the hash in the measurement. The output directory must be new for capture.

```sh
p=tools/parity/linux_x2_hologram.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --movie "$MOVIE" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Add `--write` to regenerate the public text and JSON from the private pair.
Set `XSHARP_TEST_X2_WINDOW_PAIR` to the same directory for the optional regression.
Only hashes, reviewed values and aggregate timing leave the private workspace.
