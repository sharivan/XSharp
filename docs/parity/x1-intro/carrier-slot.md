# X1 Intro carrier slot and timers

The Vile carrier occupies an enemy slot with ID `$1A`. Its hull is
drawn in BG2. The visible passenger, the vehicles it drops and the
earlier Bomb Been use separate controllers. The observations below use
X1 USA Rev 1 and the numbered low-WRAM captures. A sample number of zero
denotes the saved starting state.

## Slot and motion

* At 4/930, `$82:FB58` reserves enemy slot `$0E68` and releases the
  [waiting event](event-reservations.md). The slot's existing coordinates and
  timer words belong to the previous occupant. At 4/931, `$88:93BA`
  sets (7040, 256), selects the first hidden BG2 page and initializes
  the retired-vehicle count. The second page starts at 4/948. Each page
  takes 17 updates. The scroll at `$1E90` falls from 592 to the hull
  pivot 336 at `+$14` in 16-pixel increments. At 4/965, `$88:9415`
  returns the hull to view. The flight controller begins at 4/966.
* `$88:94A5` initializes horizontal speed. The signed word at `+$1A`
  stores eighth-pixel steps multiplied by 32. The word at `+$37` is
  the signed vertical adjustment for the next even stage tick.
  `$88:94B3` starts the drop countdown at 120 on reaching Y=320.
  `$88:94CC` then sets the turn countdown. In flight, `$88:94F8`
  decrements `+$33` before `+$35` and skips the latter on a turn.
* At 5/0, the two counters are 125 and 45. At 6/0, the vehicle count
  at `+$0E` is two, phase is `$0A`, step is 4 and the hold has 49
  updates left. `$88:95DC` consumes a byte during the hold, while
  `$88:963C` initializes both bytes again for the passenger descent.
  `$88:970E` selects outer state 4 at 6/2693. The ship keeps its slot
  through 6/2921, until the [scene clear](password-screen.md).

[The carrier audit](../../../tools/parity/x1_intro_carrier.py) compares
slot ownership, page progress, initialized motion state, direction,
retired vehicles, countdowns, bob and the final retained state. The
continuous trace matched 3,651 occupied records across clips 4, 5 and 6
(241, 489 and 2,921 respectively). Each shared clip boundary counts once.
The first four clips have no active ship. The separate position check
starts one update later than the slot check.

## Audio reference

The byte at `+$39` is a sound countdown, distinct from sound command
`$39` used for armor landing. The first page initializes it to 30.
`$88:9439` decrements it **before** flight motion, including the first
flight dispatch. At zero, it reloads 30 and requests command `$19` only
when the incoming integer Y is at least 256. During a music transfer
or after the ship stops updating, the countdown stays unchanged.
`$88:93C4` and `$88:969C` separately request `$18` on approach and
on starting the second descent.

| Clip | Flight updates | Reloads | Command `$19` | Command `$18` |
|---|---:|---:|---:|---:|
| 4 | 205 | 6 | 6 | 1 at sample 931 |
| 5 | 489 | 17 | 17 | 0 |
| 6 | 2,653 | 88 | 31 | 1 at sample 1744 |

[The reference tests](../../../tools/parity/test_x1_intro_carrier.py)
read the ROM via `XSHARP_TEST_ROM_X1_REV1` and the captures via
`XSHARP_TEST_X1_INTRO_CAPTURES`. They also read the original sound queue
independently of the countdown. `$80:88A2` appends command and pan bytes
at `$0B72`, advancing the offset at `$0BA3` by two modulo 32.
All 54 periodic requests and both approach requests appear on the
predicted updates. The timer starts at 5 and 26 in the two independent
movie starts for clips 5 and 6.

## What the playback trace verifies

[RoadCarrierMotion](../../../XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs)
checks the height before moving. In clip 6, 57 of the 88 reloads occur
with Y < 256 and produce no engine request. The first pulse occurs at
4/995, the thirtieth flight dispatch.
[Timer tests](../../../XSharp.Tests/X1CarrierEngineTimerTests.cs)
also cover imports at Y = 255.5 and Y = 256 and check that a finished
ship never repeats its last pulse.

[The replay host](../../../tools/XSharp.X1MovieParity/IntroSeries.cs)
records X1 Common requests from `RoadAttackerCarrier` in `carrierSounds`.
[The comparison](../../../tools/parity/compare_x1_intro.py) checks this
ordered list against newly queued command bytes on each of the 4,766
input samples in clips 4–6, including samples with no requests. All 54
engine pulses and both approach cues matched in `transfers0`. This checks
the calls to `PlayNativeSound` independently of the timer at `+$39`.

The two FLAC files matched the hashes in the local
`Assets/Sounds/Native/X1/Sfx/Common/manifest.json`. Commands `$18` and
`$19` have 45,922 and 47,367 audio frames respectively at 32,040 Hz.
The manifest identifies Snes9x and ROM SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`. The [movie reference](4.json)
uses BSNESv115+ and a different ROM hash. The asset check establishes
file integrity only. Automated playback runs muted and the comparison
skips the pan byte paired with each command. Stereo placement, overlap,
mixing and audible output remain unverified.
