# B320. Thunder Slimer's shell, body and debris after a lethal hit

**The three retire at different times.** On the powered t198 control
the held BG2 shell has no opaque samples from u36. The linked body
still submits on odd clocks through u275. The room opens on u276.
Moving fragments can still occupy their own slots after release.

This follows [the active shell](b318-slimer-shell.md) and the
[effect request study](../native-code/x1/x1-shared-84b791.md) into
the ordinary small sweep, OAM writer and HDMA publisher. The
[effect table](b320-slimer-effects.csv) records every successful
`$02` and `$2B` child through its own retirement across two runs.
The input is X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.

## Lethal visit and room release

Use the [controlled stage 06 approach](../native-slimer-anchor/README.md)
with group 2 and seed `$1234`. No outgoing slime is live at the lethal
visit. Hold Right through t197 or t198. From the next update supply
one HP, one ordinary pellet at X−4 from the body and no player pass.
Preserve the old player record. The weapon moves four pixels before
collision. u0 denotes this lethal update, at stage visit 198 or 199.

- On u0 the [controller](../native-code/x1/x1-actor-03.md) takes
  the negative weapon return, writes mode 4 and clears the phase.
  The ordinary anchor has already run. The body still submits.
- On u1 the controller sets HP `$FF`, requests `$21` once and starts
  distortion. [The linked body](../native-code/x1/x1-pool-f3cf-32.md)
  at `$1928` changes to held state but still submits on that visit,
  even if the clock is even. Starting on u2 it submits on **odd**
  `$0B9C` only. The controller remains at (3200,832).
- For t198 / t199 the first double decrement runs on u29 / u30.
  The last contraction update is u36 / u37. The long wait starts
  on u37 / u38 with 239 already remaining. The regular actor keeps
  scheduling effects throughout that wait.
- At u276 / u277 the room runs map program 3, requests the drop
  and three fixed bursts at X 3320 and Y 912, 928, 944. The same
  visit clears both HDMA controls and selects mode 2. The controller
  restores limits (2816,5376,768,768) and releases before the small sweep. The linked body then sees zero HP
  and frees itself. No last body submission occurs on that update.

## Distortion and body timing

The independent publisher writes channel 7 with DMAP `$42`, BBAD
`$10`, table `$00:0AD2` and indirect bank `$7F`. Two `$F0`
counts select 112 words each from `$D000` and `$D0E0`. The next
single-word request at `$D1C0` is outside the 224 tested rows.

For line i, use source row `(i + VOFS[i]) & 255` in the held pair.
Horizontal scroll remains −56. Count nonzero BG2 indices before OBJ,
foreground, blending and windows. The columns show the number of
distinct source rows, the number of output lines with ink and the
total opaque samples. The body column counts accepted OAM entries.
The first even update enables the channel before filling its words.
Previous RAM contents there remain unknown.

| Lethal t | u | +02 | +18 | Body | Source rows | Lines with ink | BG2 samples |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 198 | 0 | 0 | 0 | 47 | 224 | 74 | 4680 |
| 198 | 1 | 4 | 2 | 47 | 113 | 143 | 9262 |
| 198 | 2 | 4 | 2 | 0 | 113 | 143 | 9262 |
| 198 | 7 | 4 | 5 | 47 | 45 | 224 | 16238 |
| 198 | 8 | 4 | 5 | 0 | 45 | 224 | 16238 |
| 198 | 27 | 4 | 15 | 47 | 16 | 224 | 17454 |
| 198 | 28 | 4 | 15 | 0 | 16 | 224 | 17454 |
| 198 | 29 | 6 | 14 | 47 | 17 | 196 | 15274 |
| 198 | 30 | 6 | 12 | 0 | 17 | 168 | 13092 |
| 198 | 33 | 6 | 6 | 47 | 17 | 84 | 6546 |
| 198 | 35 | 6 | 2 | 47 | 17 | 28 | 2182 |
| 198 | 36 | 6 | 0 | 0 | 1 | 0 | 0 |
| 198 | 37 | 8 | 239 | 47 | 1 | 0 | 0 |
| 198 | 38 | 8 | 238 | 0 | 1 | 0 | 0 |
| 198 | 275 | 8 | 1 | 47 | 1 | 0 | 0 |
| 199 | 0 | 0 | 0 | 47 | 224 | 74 | 4680 |
| 199 | 1 | 4 | 1 | 47 | — | — | — |
| 199 | 2 | 4 | 2 | 47 | 113 | 143 | 9262 |
| 199 | 7 | 4 | 4 | 0 | 57 | 221 | 14886 |
| 199 | 8 | 4 | 5 | 47 | 45 | 224 | 16238 |
| 199 | 27 | 4 | 14 | 0 | 17 | 224 | 17434 |
| 199 | 28 | 4 | 15 | 47 | 16 | 224 | 17454 |
| 199 | 29 | 4 | 15 | 0 | 16 | 224 | 17454 |
| 199 | 30 | 6 | 14 | 47 | 17 | 196 | 15274 |
| 199 | 33 | 6 | 8 | 0 | 17 | 112 | 8728 |
| 199 | 35 | 6 | 4 | 0 | 17 | 56 | 4364 |
| 199 | 36 | 6 | 2 | 47 | 17 | 28 | 2182 |
| 199 | 37 | 6 | 0 | 0 | 1 | 0 | 0 |
| 199 | 38 | 8 | 239 | 47 | 1 | 0 | 0 |
| 199 | 275 | 8 | 2 | 0 | 1 | 0 | 0 |

The early loop samples fewer source rows across an increasing number
of output lines. During contraction, each call replaces 28 words spaced
eight lines apart. Their offsets become `−i`, selecting transparent
row zero. After eight visits this holds for the entire output, even
though the channel stays active. A blank shell is therefore compatible
with an allocated body and continuing effects.

## Effect lifetimes and requests

| Lethal t | ID | Births | Allocated visits | Visits with OAM | Bounces | Last OAM u | Last release u |
| ---: | --- | ---: | --- | --- | ---: | ---: | ---: |
| 198 | `$02` | 38 | 22–22 | 22–22 | 0 | 297 | 298 |
| 198 | `$2B` | 69 | 59–101 | 19–46 | 69 | 360 | 371 |
| 199 | `$02` | 38 | 22–22 | 22–22 | 0 | 298 | 299 |
| 199 | `$2B` | 69 | 59–101 | 19–46 | 69 | 359 | 370 |

Each run has 35 scattered `$02` effects and three at the exit.
The scatter path posts `$93`, `$94`, `$95`, `$96` respectively
7, 8, 9 and 11 times, before trying for a slot. The secondary path
admits 69 `$2B` fragments. Each crosses Y 952 once, clamps its
integer position and bounces. Peak occupancy at the small sweep is
29 of 31 slots. No artificial vacancy or saturation is required.

The CSV uses absolute t for the lethal marker and relative u for all
other visit columns, except the eight-bit clock in hex. X and Y are
integer world coordinates at the start of the small sweep. Fractions
are retained low bytes. Blank cells denote absent operations. A slot
can be reused. Identify an effect by lethal marker, birth and slot.
The first and last OAM visits count accepted pieces before line limits.
`free` is exclusive for lifetime calculations. For instance, t198
admits both kinds on u2. The `$02` at `$1968` submits u2–23 and
frees on u24. The `$2B` at `$1988` first submits on u4, bounces on
u50, last submits on u56 and frees on u87.

## Host checks at 79557df3a

The [countdowns](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs#L235-L248)
and [fixed exit requests](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs#L88-L105) agree at the
level of the controller steps and integer coordinates. Compare the
following separately.

- [Dying visibility](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs#L131-L146) uses even clocks,
  opposite to the held-body test after u1 when clocks are aligned.
- [Exploding](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs#L30-L38)
  excludes the long wait. The actor tests the low two clock bits and
  requests one [generic explosion](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Effects/ExplosionEffect.cs#L37-L51)
  with two random offsets and sound NONE. The native burst and fragment
  paths use different periods, draws, lifetimes and submission gates.
- [Anchor publication](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs#L160-L163) stops during
  defeat. Test the held BG2 displacement independently of that anchor.
  Check a mid-wait frame as well as the final map change.

## Reproduction and limits

Run `python -B tools/parity/native_x1_slimer_collapse.py --write --check-host`
to regenerate both files. Omit `--write` to compare or `--check-host`
on a branch without the pinned Git object. The [tool](../../../tools/parity/native_x1_slimer_collapse.py)
and [tests](../../../tools/parity/test_x1_slimer_collapse.py) require
the approved private X1 image.

Each successful `$02` request stops before `$84:A46D`. The separate
[activation suffix](../../../tools/parity/test_x1_cave_path.py) starts at
`$84:A484` and forbids reads of the omitted counter. After room release
the independent small sweep keeps the last camera and advances the
clock until the last tracked slot frees. A separate ordinary continuation moves
camera X from 3072 to 3070 on its first update while the tracked slot
bytes still agree. By the twentieth update an occupied slot in the
fixed-camera continuation is free with ordinary camera motion. The CSV
therefore bounds lifetimes only for the stationary camera.
Command calls are observations at the CPU interface. No device reply,
audio playback, complete picture, movie parity, live host run or
behavior in the other games is inferred.

| Bus | File | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- | --- |
| 84:AF30 | 022F30 | 8/8 | STA $01 | Negative result arms mode 4 and the next instruction clears the phase. |
| 84:B31E | 02331E | 8/8 | JSL $8088A2 | Submit $21 once before growing the shell. |
| 84:B341 | 023341 | 16/16 | MVN $86,$00 | Move ten bytes of the indirect list into staging. |
| 84:B350 | 023350 | 8/8 | BCC $84:B35D | Carry clear skips the growth increment on even clocks. |
| 84:B845 | 023845 | 16/16 | STA $7FD000,X | Write one vertical scroll word above the center. |
| 84:B866 | 023866 | 16/16 | STA $7FD000,X | Write the complementary span below the center. |
| 84:B889 | 023889 | 16/16 | STA $7FD000,X | Set VOFS to minus the line number for one residue modulo eight. |
| 82:F99B | 01799B | 8/16 | STA $01 | Change the linked body to held state before this visit's submission. |
| 82:F9D3 | 0179D3 | 8/16 | BCC $82:F9D9 | Skip the held submission when the clock low bit was clear. |
| 84:A4DA | 0224DA | 8/8 | JSL $8088A2 | Post the random command before drawing the two offsets. |
| 84:B7D9 | 0237D9 | 16/16 | STA $000C,X | Give the fragment one bounce at integer Y 952. |
| 83:F9BF | 01F9BF | 16/8 | STA $08 | Clamp integer Y before clearing the threshold. |
| 84:B39D | 02339D | 8/8 | JSL $848000 | Apply exit map program 3 before the three fixed requests. |
| 84:B3EF | 0233EF | 16/8 | JML $828398 | Release the controller before the same update's small sweep. |
