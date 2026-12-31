# B405/B406 · From the last pad through the next playable stage

The completed X2 hub returns to the selector. The next Start decision
selects **stage 5, variant 4, checkpoint 0**. X can move to the right after
landing there. Leaving the selector alone for 240 visits keeps the cursor
active with stage 12 and checkpoint 1 still in memory.

This extends the [last-fight study](b405-b406-last-rematch.md), the
[status boundary and independent selector](b406-sigma-departure.md)
and the [older host reload](b406-rematch-reload.md). The new
[CPU regression](../../../tools/parity/test_x2_rematch_continuation.py)
carries a single WRAM state through the two map visits. It does not
load a replacement profile between the hub and the next stage.

## Reproduction

Set `XSHARP_TEST_ROM_X2` to the authorized X2 USA image and run
`python -B -m unittest -v tools/parity/test_x2_rematch_continuation.py`.
The initial profile has the eight weapons, the map gate open, variant 3,
cursor 18, no Zero parts and the camera study's incoming seed. The map
clock starts at 119 so the first loader receives the same phase as that
study. On both selector visits the harness advances the counters, supplies
a new Start edge at the active cursor, services the actual slot-three
requests, and dispatches the selected route. The second visit also has a
branch with no edge.

| Visit within each selector | First map | Return map |
|---|---:|---:|
| Cursor accepts Start | 87 | 88 |
| Short registration in slot three | 88–89 | 89–90 |
| Stage admission | 136 | 137 |
| Stage, variant, checkpoint | 12, 3, 0 | 5, 4, 0 |

The native admission sets `$1FD4=1`. The previous, abbreviated setup
entered the final part of the selector with that flag clear. The earlier
seven wins are represented by the same `$BF` prior mask as in the last-fight
study. The CPU takes the pad, fights Ostrich and returns via the normal
transfer. The last victory sets bit `$40`. The hub receives `$09CC=108`
and `$09D6=$FFA7`; neither value is supplied at the return.

## Hub visits

Hold Start for the separate text task. Release the stage buttons. The
existing message probe checks the exact sequence of 244 program reads.
At t24 the gate requests the message. The first small explosion is at
(486, 1021) on t25. There are 187 births, ending on t397. The five
camera requests are at t83, 147, 211, 275 and 339. Both the visit and
location of each birth enter the test digest. The bounded-pool digest
adds the actual address as a fourth field. Each record uses decimal
integers separated by commas and a single LF in ASCII.

The positive exit is at t333. The variant changes to four with checkpoint
one still selected. At t335 `08:B0C4` reads the preceding Y scroll (787)
and writes both vertical limits. The active limits approach by two pixels
on each update. The published scroll is 784, 789, 787 on t335–337.
The next active shake alternates 790 and 787. The previous control with
incoming clock 139 captures 784 instead. At t398 the player flag is
negative, the random seed is `$BE5D`, and the stage reaches `00:99FB`.

## Two distinct input gates

The NTSC status read selects `$D2=10`. The next 60 passes expose the
low byte of `$D6` from 60 down to one. Two calls tail-jump to the task
wait via `00:A1ED`. The harness checks the stacked return addresses
`00:9A5C` and `00:9A67` before resuming.

The transition calls `00:EF41`. At `00:EFE1`, raw input matching
`$A9 & $D0` or `$A8 & $C0` advances the intermission. Two initial
polls with zero or Right keep it open. The third poll with Start or
`$0080` advances it. The completed path clears `$D1` and `$D2` at
`00:9AB7/9AB9`. That decision is independent of the subsequent cursor
edge. The idle branch runs the additional message worker through its
last visit at 223 and retains cursor phase 10.

After the fresh map confirmation the CPU retains mask `$FF`, variant
four and all eight weapon entries. The stage override byte is zero. The
harness installs only the decoded foreground and pointer inputs for the
selected stage. The normal loader and READY actor produce X at (128, 272)
and the camera at (0, 272). The first two beam actions retain Y=272.
The next action moves to 280. At gameplay visit 69 X stands at (128, 415).
Right selects action 2 on visit 70. On 71 X reaches (129, 415) and the
camera reaches (1, 280).

## Scope

These are 65C816 control and simulation observations. Map and battle
preconditions, the foreground decoder, arithmetic helpers, presentation
queue drains, task boundaries and brightness acknowledgements are
explicit inputs. The two map counts refer to this harness. They do not
establish displayed frame durations. No controller movie, PPU output,
audio waveform, intermission artwork, alternate Zero route or managed
campaign is certified by this test.

## B406 · Intermission control after the eighth victory

The intermediate screen is the password display. The
[worker regression](../../../tools/parity/test_x2_return_password.py)
runs the separate display branch at `$00:EF41` with the map gate open.
Run `python -B tools/parity/test_x2_return_password.py` with the same
authorized image. The test follows the fade loops, observes every wait
count and resumes the tail jump at its actual stacked return. It does
not require a savestate.

* `$F013` consumes one random draw and sets sixteen zero-based labels
  at `$7E:FFCB`. The test reports one-based digits for six progress
  states, varying both tank masks, the special move, possession of Zero
  parts and hunter placement. For instance, seed `BE5D` becomes `3B98`
  with no upgrades, producing `7561 3854 3524 8281`. The six fields
  include an inverted weapon mask, zero on this route.
* The worker requests command `1E` and lists `7C`, `4A`, `56`.
  Three list waits and one phase-two wait precede 15 levels of
  brightness, each held for two waits. Phase four yields before
  the first button test.
* `$EFE1` reads the current word at `$A8`, masked with `D0C0`.
  All sixteen one-bit values were tested against opposite edge bits.
  Holding a face button or Start advances the worker. Directions,
  Select and shoulders do not. The subsequent map needs a fresh
  edge even if the confirmation button stayed down through the fade.
* Phase six yields, then the reverse ramp holds 14 down to zero for
  two waits each. Forced blank yields at `$863E`. The remaining
  waits come from `$F006` and `$EF6C` before returning to the caller.

A separate control varies the post-password confirmation visit. At 88
the cursor can confirm immediately. A press at 207 only stops map travel.
A second press at 209 hands off the stage at 258. At the boundary, a
single press at 217 still stops movement, while 218 selects stage 5
and completes the handoff at 267.

These are worker waits with presentation queues serviced by the harness.
The counts do not measure PPU frames, transfer stalls, or audible output.

## Live tank collection before the return

The CPU control in `test_x2_return_password.py` follows the grant handlers
into the same display worker. Each display starts with seed `BE5D`, all
eight weapons and three empty hunter rooms. The first reserve contains
`8A`. Its meter stays in slot zero after both subsequent grants.

| Event | $1FD0 | $1FD3 | Reserve slots written | Display at seed 3B98 |
| --- | --- | --- | --- | --- |
| Initial inventory | 42 | 80 | — | 2561 3853 3524 7281 |
| Reserve subtype 10 | 52 | 80 | 1 = 80 | 2511 3853 3524 7251 |
| Reserve subtype 80 | D2 | 80 | 2 = 80 | 2561 3853 1524 7251 |
| Heart subtype 08 | D2 | 88 | — | 7561 3853 6524 7251 |

`$01:DBF6` chooses the first free reserve meter and reaches the placement
write at `$01:DC0B`. A full set of four meters or HP of `00` or `80`
branches to `$01:DC15` without writing. The heart handler starting at
`$01:E463` updates its separate mask at `$01:E479`. Thus a return display
must use the current acquisition bits. Meter order alone cannot identify
the stages. This control isolates the grants and display, without running
player contact, persistence on the host, or the video pipeline.
