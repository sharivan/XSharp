# Stage 09 Zero on X1

The [earlier admission check](native-zero-admission/README.md) records
the missing factory before this work. Its `zero` column counts the named
NPC. The two type-three events at `$85:9CF8` and `$85:9CFF` now select
a separate actor through the numeric `$33/$00` registration. Their
player and portrait clocks differ from the Intro rescue. Other stage
numbers and nonzero arguments stay outside this factory.

## Actor and window

* `$88:A39C` consumes the stage progress bit on normal admission.
  A duplicate ordinary arrival retires. The victory path bypasses the
  ordinary test. Positioning X replaces his integer X and keeps his
  fraction. Zero tests the previous terrain result before landing.
* `$88:A40B` and `$88:A51C` select the portrait, hold the standing
  player and request message `$17` or `$18` after the delay. They sample
  the room mode again when the window closes. Normal release follows
  the run beyond the display margin. Victory asks X to depart while
  Zero starts the jump. A full bank cannot supply a missing portrait
  or window, and the window request does not repeat.
* The original message directory and transferred poses are local build
  inputs to `build/X1FortressZero.targets`. No dialogue payloads or
  rendered frames are stored in this study.

## Camera admission and READY

The ordinary checkpoint loader reserves the eligible marker before
the actor pass runs. In two CPU probes with the two checkpoint layouts,
the reservation on preload visit 1 still had phase zero when READY
retired on 174. The next player pass initialized the actor, then its
first arrival action changed X from 128 to 96 during descent. This
observation uses the ordinary loader with each map layout. The special
victory entry is a separate controller experiment.

The package test previously ran the first dialogue before X existed.
Holding Start through the text then stalled the player's arrival.
The controller keeps the marker invisible at its event coordinates
until the player's first live dispatch, independently of the length of
the banner. The idle hold still waits for standing.

## Controls and limits

`test_x1_zero_motion.py` and `X1FortressZeroTests` compare the same
28 words after each controller visit. They include both velocities,
X/Y with fractions, contact flags, animation pointer and timer,
cue and mouth samples, stage bits and the player handoff. The six
trials span 2,958 rows.

| Entry | Start | Advance | Page |
|---|---:|---:|---:|
| Ordinary | 334 | 416 | 728 |
| Victory | 338 | 418 | 724 |

The paired controller check supplies the two floor planes and the
window inputs. It does not advance a playable route between the two
markers, resolve every concurrent actor, or establish graphical,
audio or whole-movie parity. The cartridge controls use the X1 USA
1.0 routines. No new emulator or video measurements are involved.
