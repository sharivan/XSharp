# B194–195 · From the stage entrance to Sigma's first turn

ENG-20261229-15, X3 USA, stage $0D. In a continuous ascent the
upward hatch admits the two actors **before** either takes a turn.
The first $5E dispatch occurs on the very update that releases the
door lock. The owner word at $1F1F can still be zero then.

This is a controlled start on the original core. At display 828,
on the first $00:9ABC callback, the observer selects the stage by
writing $0D, $01 and $00 to WRAM $1FAE, $1FAF and $1FB5.
Only controller input follows. All display numbers are local to the
[recorded input sequence](../../../tools/parity/linux_x3_doppler_ascent.py).
They are unsuitable as triggers in the engine.

## Where to compare the secondary layer

Compare the signed words at $1E5D, $1E60, $1E9D and $1EA0 to
the scroll mirrors $00B5, $00B7, $00B9 and $00BB. The 2,861 samples
cover 1,102 different camera pairs. The secondary origin always
equals (floor(X / 2) − 128, Y − 3072). The first change in Y on the
way up is 3584 to 3576 at display 2678. The origin becomes negative
at 3284. The pairs at the corners matter for reproducing the gap.

| Display | Requested X limits | Requested Y limits | Change |
| ---: | --- | --- | --- |
| 2600 | 256…1536 | 3584…3584 | Lower room after the scripted walk |
| 2676 | 1536…1536 | 3328…3584 | Ladder |
| 2893 | 1536…1792 | 3328…3328 | Corridor |
| 3053 | 1792…1792 | 2560…3328 | Shaft |
| 3608 | 1792…1792 | 2560…2560 | Hatch ride |

The camera reaches at most X 1536 at Y 3584. The
[33-row gap at (1792,3584)](b194-doppler-opacity.md) came from an
independent sweep of the two axes. This route never samples it.

For each observed pair, hold the same maps and loaded tiles and
substitute 512 + floor((Y − 3584) / 2) for the original vertical
origin. This is the [undriven control](b194-doppler-background.md).
The first loss of uncovered secondary pixels is 832 at 2678.
There are losses on 578 consecutive displays through 3255. The
largest loss is 16,386. Only the substituted rate leaves whole
rows clear on both planes. It does so on 54 displays, 2999–3052,
at Y 3328. The camera moves from X 1687 to 1689 at 3037–3038.
In both cases the affected rows are 63–126 inclusive. This brackets
the X 1688 example examined on the engine side at `bbbfb7002`.
That revision already has a checkpoint control for this case.
The calculation tests map occupancy only. It excludes palette
colors, the backdrop, OBJ and final compositor output.

### The matching strip on the original display

In the private BSNESv115+ output, the 256 × 64 band at rows 63–126
has 17–32 distinct RGB colors across these 54 displays. Every row
has at least three colors. No pixel in this band has RGB (0,0,0).
These are observations of the final composite. A dark pixel need
not be transparent. Do not infer a missing tile from its color.

To align the video with WRAM, compare each display n from 2999 through
3052 to n + 1. For shifts d from 0 to 4, count differing RGB values at
(x + d, y) on n and (x, y) on n + 1. Use x = 0…251 for every candidate.
The unique minimum follows the change of `$00B9` from n − 1 to n in
**54 of 54** pairs. The change from n to n + 1 agrees only 23 times.
At 3037→3038 the best shift is zero, with 12 differences in 16,128
positions, although the sampled mirror already goes from 715 to 716.
Compare the earlier mirror change when checking this band. Only one
pair is an exact translation. This alignment measures the dominant
motion in the corridor, without assigning every pixel to BG2 or
assuming a delay elsewhere in the engine.

## The event that releases each lock

At 1894 the player passes X 1600 while airborne, reaching (1602,3752).
$03:C11D posts the event, $0A88 receives the target 1664 and $0A7B
becomes $E6. The player settles at (1664,3759) on 1948. At 2529
the scene visit through $03:B4CA, $04:D180 and $03:B4D8 sees
$1F4F decrease from two to one to zero. The marker $1FE0 is one
at the end of that display.

In the [isolated hatch test](b194-doppler-hatch.md), the contact
seed used a different incoming action and vertical speed. This
ascent reaches the same item in a wall jump. Use the camera at the
instruction boundary when comparing a callback. It can still contain
the previous display's Y.

| Display | Bus address | Headerless offset | Observed transition |
| ---: | --- | --- | --- |
| 3440 | $00:DF75 | $005F75 | Y 2793 → 2791. Return X=$1518 for $06/82. |
| 3441 | $01:DCC7 | $00DCC7 | The hatch reaches $0201. Its 166 contact checks at $01:DD16 start on 3442. |
| 3607 | $01:DD66 | $00DD66 | D=$1518, P=$37. The lock is set at camera Y 2693. End Y is 2689, player (1919,2785), action word $0410, VY +915/256, request $98. |
| 3608 | $01:DDB7 | $00DDB7 | Player $0018, VY +192/256. The camera holds Y 2689 for one display. |
| 3625 | $00:DF75 | $005F75 | Y 2655. Enemy $02 in $0D18. |
| 3649 | $00:DF75 | $005F75 | Y 2607. Enemy $5E in $0D58. Both start words remain 1 through 3755. |
| 3673–74 | $01:DCC7 | $00DCC7 | Camera Y reaches 2560. The item switches from $06FF to $08FF on its next visit. |
| 3756 | $01:DE37 | $00DE37 | $1F25 is still 1 at entry. It clears before $00:DCC0. The hatch restores +915/256 and posts $9E. |
| 3756 | $05:93D1 | $0293D1 | First $5E turn, D=$0D58. $1F57 becomes 31 and $1F5D bit 3 is set. |
| 3758 | $01:DE76 | $00DE76 | The hatch retires after support returns. The request at the end of the turn is $E6. |
| 3802 | $05:9487 | $029487 | D=A=$0D58, P=$14. The owner changes from zero to $0D58 by the end of the display. |

At all three listed $00:DF75 admissions P=$24, so the accumulator
is eight bits and X/Y are sixteen bits. At the $01:DD66 and
$01:DDB7 callbacks both widths are eight. At $05:9487 A is sixteen
bits and X/Y are eight. At 3756 the three clocks for $01:DE37,
$00:DCC0 and $05:93D1 are 1,341,900,802, 1,341,927,710 and
1,341,934,160. These are execution observations. End-of-display
samples alone cannot establish that ordering.

## Reproduce privately

Use the pinned X3 USA image, CX4, BizHawk 2.11 for Linux and Pillow. From
`tools/parity` choose a fresh private destination outside Git.

```sh
python -B linux_x3_doppler_ascent.py --capture --base "$XSHARP_TEST_DOPPLER_ASCENT" \
  --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B -m unittest -v test_linux_x3_doppler_ascent
```

Both BSNESv115+ starts run muted under Xvfb at 100% speed, with
turbo and frame skipping disabled. The second pauses at every
display boundary. The [tests](../../../tools/parity/test_linux_x3_doppler_ascent.py)
compare all 4,089 decoded 256 × 224 images, including the initial
display. They compare WRAM, VRAM, CGRAM, OAM and APURAM digests on
every display. All images and all 20,445 domain comparisons agree.
The two captures also match byte for byte for 8 KiB of low WRAM at
each display from 1228 through 4088 and for 16,073 callbacks, including
the menu hook. Both streams agree with the earlier control without
video. The CLI requires a full capture even when given a previous
directory. Each run logged two X11 BadMatch messages and zero
Waterbox hash mismatches. The comparison ends during the opening
sequence. It does not measure XSharp output or the second form.
No movie or saved state is required.
