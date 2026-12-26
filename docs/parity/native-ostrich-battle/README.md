# X2 Overdrive Ostrich battle entry

[Runner handoff](../native-ostrich-runner/README.md) ·
[Landing](../native-code/x2/x2-shared-08e887.md) ·
[Fill and release](../native-code/x2/x2-shared-08e8fe.md) ·
[Comparison](comparison.json) · [Probe](../../../tools/parity/native_ostrich_battle.py)

The stage-seven actor hands off one visit later in host order. That delay
survives the landing, two animation changes, a 60-visit hold and all 32 HP
increments. Processing the two later slots in their allocation visits and
deferring the body read one scan aligns every paired controller field
except the gauge test.

| Order | Fall | Land | Turn | Call | Hold | Fill | HP 1 | HP 32 | Run requested | Gauge |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| cpu | 173 | 197 | 258 | 276 | 318 | 378 | 380 | 442 | 444 | 173 |
| host | 174 | 198 | 259 | 277 | 319 | 379 | 381 | 443 | 445 | 379 |
| slot-order | 173 | 197 | 258 | 276 | 318 | 378 | 380 | 442 | 444 | 378 |

## Two different gauge conditions

The ROM stores D at `$1F1F` on the first Fall visit. The same pass enters
`$00:D708`, writes the empty gauge and reserves 24 slots in the CPU-side
list, up from 16. With the same slot order, the managed visibility rule
waits until Fill. That leaves 205
visits when the CPU submits the empty gauge and the managed property is
false. On the first HP gain at t380 the low byte of `+$27` becomes
`$81` and the HUD pass clears it to 1. On t442 it changes from `$A0`
to 32. Two visits later the equality test orders Run.

The gauge column compares a CPU submission with a visibility assignment.
The probe has no video output. Inspect both scenes before drawing
conclusions about pixels, palette or presentation latency.

## Reproduction

Stage 7 event 99 starts at (6184,908). Hold the grounded player at that
position and the camera at (6048,792). Use the prior player lock, no
pending graphics work and the first free later slots. Take visit zero as
the first room-ready body update. The [CPU test](../../../tools/parity/test_x2_bank08_ostrich_opening.py)
runs the real type-three scan at `$00:CEE4` and the HUD at `$00:D25A`.
The CPU clock starts at zero and the random word at `$0D37`. The control
counts calls using a callback that returns zero. Both draw once at visits
200, 208, 216, 224 and 232. Particle positions are outside the comparison.

The .NET 9 assembly uses the real body and runner controllers and the
stage material lookup of the [motion test](../native-ostrich-motion/README.md).
It compiles the runner update and gauge branch from
[OverdriveOstrich.OnThink](../../../XSharp.Bosses.X2/OverdriveOstrich.cs).
A boolean replaces the gauge object. Cue playback and the host HP copy
are inert. Room requests are observed at the controller, without running
the player, contact pass or scene manager. The slot-order case changes
only runner scheduling. The separate [pad-eight route](../../../tools/parity/test_x2_ostrich_rematch.py)
continues through the first Run and native camera clamp in stage twelve.

The [native table](native.csv) names the columns of the [managed
table](managed.csv), which starts each row with the case key. Y and
upward velocity use 1/256 pixels. X is in pixels. Step is the even
dispatch offset, zero on release. Command is the primary body's queue
ID after handoff, zero for no request. The battle column records the
release call. Counts compare visits present on both sides and list each
release independently.

Run `python -B tools/parity/native_ostrich_battle.py` with
`XSHARP_TEST_ROM_X2` set. Add `--compare-managed` for a fresh .NET
run and `--write` with that option to replace the recording.
