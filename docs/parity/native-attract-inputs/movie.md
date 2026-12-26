# X3 · From the title loader to the first automatic input

On the project X3 revision, selector zero reaches the input reader at **frame 11930**.
This is **visit 176** of $00:8BE1. Frame zero is power-on.
Visit zero is the first dispatch of the loaded scene. A single visit can span
more than one video frame while the scheduler runs other work.

[Annotated setup](../native-code/x3/x3-shared-008c65.md) · [Input counts](x3.md) · [Measurements](movie.json) · [Verifier](../../../tools/parity/linux_x3_attract.py)

## Stage 00, checkpoint 1

The two isolated processes started cold on BSNESv115+ without a movie, input
injection or a loaded state. The first $00:89EC call was observed before the
header copy. An execution callback belongs to the frame it is about to finish.
The table uses completed video frame numbers. All ranges are inclusive.

| Frames | Dispatch visits | Evidence |
| ---: | ---: | --- |
| 11594–11639 | Before 0 | The loader replaces stage $11 with stage 00. The prior value at $7F:8400 is $50. |
| 11640–11642 | 0 | The first call clears that byte. The prior logic clock at $09CC is $C8. |
| 11643–11755 | 1 | The scene reads seed $F822, installs camera (2560,1024) and backs up by 256. At the end its previous top is 736. |
| 11756–11763 | 2–9 | Camera top moves from 800 through 1024 by 32. The first actor and two small records appear at 11759. Equality still runs the scan. |
| 11764 | 10 | The player coordinates become (2688,1024). The previous camera top catches up to 1024. |
| 11765 | 11 | The slot at $1CF8 becomes active with ID $0A. |
| 11766–11929 | 12–175 | All 164 executions of $00:8D1E precede the first reader call. The final pass clears the slot and sets $1F39. |
| 11930–11936 | 176–182 | The 7 calls at $05:88B2 keep the input word at $4000 after each update. Y holds twice at 1024 then reaches 1064. |

The full camera setup takes 113 video frames on this path.
During it, slot $40 has value 2 at frame ends 11743–11751. Slot $70 has
value 2 at 11765–11794, while $B4 reaches 15 at 11793. These are snapshots
at frame ends. They cannot exclude a shorter job completing within one frame.

## CPU comparison

The [probe](../../../tools/parity/test_x3_attract_entry.py) starts with the
title's clock $C8, old seed $28EE and scratch byte $50 from $7F:8400.
It follows the header copy and every main dispatch through visit 182. It
grants jobs immediately and runs auxiliary tasks serially. These assumptions
allow comparison by visit, without using the probe as a video clock.

At the last frame of each visit compare the phase and substate, four camera
words, player X and Y, four READY and handoff bytes, input state, logic clock,
button word, seed, player action and HP. All 3,293 applicable values
agree. The one excluded field is $D6 at visit zero. It still holds $04FF
on the console and zero in the CPU fixture. Both contain 1024 after the
first camera store at $00:8C78. A separate assertion preserves this difference.
The [opening trace](intro.md) identifies the earlier byte write. Starting
there brings the [continuous CPU comparison](exit.md) to 3,294 matched fields.

The two captures contain 343 matching consecutive images from frame
11594 through 11936. Compare the PNG files, decoded RGBA, WRAM, VRAM, CGRAM,
OAM and APURAM at every frame, and all 355 execution callbacks.
The startup log before 11594 is a partial state trace without images.
No XSharp scene or equivalence after visit 182 is established here.

## Reproduction

Use two private Xvfb processes with BizHawk 2.11 for Linux, Lua 5.4, the project
USA X3 image and CX4. Both use 100% speed, clock throttle, sound off and zero
frame skip. The Lua loop yields until the next emulator count and rejects
a skipped count, turbo or seek. The paused run stops before reading every
completed frame. The continuous control samples those frames without pausing.
The logs contain two X11 BadMatch warnings each and no Waterbox hash warning.

Run from the repository root. Choose a new directory outside Git for capture.

```sh
p=tools/parity/linux_x3_attract.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Add `--write` to regenerate the public aggregate and this guide.
Set `XSHARP_TEST_X3_TITLE_PAIR` to the private directory for the optional regression.
The input files, captures and logs remain private.
