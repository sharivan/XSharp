# B94 · From Slope Jumps to the first Morph Moth room

**The first marker is claimed on +17. It takes one more player
update to request the lock.** After the camera arrives, the
central tube changes on +284. The eight foreground words stay
changed through release on +403 and the next jump.

## Recorded boundary

The [Slope Jumps recording](p01-moth-slope.md) ends on input 568.
Its last sample puts X at (2828, 431) and the camera at (2700, 256).
[Replay](../../../tools/parity/native_x2_moth_approach.py) starts
at the archived CPU state, checks all 569 low-WRAM samples and
reuses only the calculated state to continue. The actor marker
is still unclaimed. The earlier Neons and Burner recordings cover
different parts of this stage.

## Synthetic continuation

All plus signs count new controller samples **after** the movie.
The first predicted V225 starts at master clock 3,705,120,224,
with vector entry at H118. No later recording or
independent timing observations are available for this sequence.
The CPU and resident command model continue across the boundary,
including the existing task stacks and controller history.

* Hold Right on +1 through +18. Also hold both shoulder buttons
  on +1 to return to the Buster. The weapon byte starts at 12
  and stays at zero after this update.
* Press Jump on +81 during the lock. Press again on +404 through
  +408. Leave the other inputs clear until +425. No camera,
  actor, HP, timer or map changes are supplied to the CPU.

The table gives the end of each selected update. The action word
is `$09DA..DB`, the lock byte is `$0A08` and submissions count
all entries at `$00:D42A` in this pass. Camera Y remains 256.

| Step | Player X | Y | Camera X | Action | Lock | Submissions |
|---:|---:|---:|---:|---:|---:|---:|
| +16 | 2847 + 62/256 | 431 | 2719 | `$0204` | 0 | 4 |
| +17 | 2848 + 182/256 | 431 | 2720 | `$0204` | 0 | 4 |
| +18 | 2850 + 46/256 | 431 | 2722 | `$0204` | 1 | 4 |
| +19 | 2850 + 46/256 | 431 | 2724 | `$041E` | 1 | 4 |
| +65 | 2850 + 46/256 | 431 | 2816 | `$041E` | 1 | 13 |
| +66 | 2850 + 46/256 | 431 | 2816 | `$041E` | 1 | 14 |
| +81 | 2850 + 46/256 | 431 | 2816 | `$041E` | 1 | 14 |
| +284 | 2850 + 46/256 | 431 | 2816 | `$041E` | 1 | 14 |
| +285 | 2850 + 46/256 | 431 | 2816 | `$041E` | 1 | 17 |
| +403 | 2850 + 46/256 | 431 | 2816 | `$041E` | 0 | 14 |
| +404 | 2850 + 46/256 | 431 | 2816 | `$0006` | 0 | 14 |
| +405 | 2850 + 46/256 | 426 | 2816 | `$0206` | 0 | 15 |
| +425 | 2850 + 46/256 | 431 | 2816 | `$0000` | 0 | 24 |

## Crossing and lock

1. At camera X=2720 the [column scan](../native-code/x2/x2-event-12.md)
   at `$00:DC77` sees a new aligned 32-pixel column.
   Adding 256 selects column 93. `$7E:F8BA` and `$7E:F8BC`
   delimit one five-byte entry at `$7E:FB38`. It points to
   [stage 01 record 62](../native-placements/x2.md), `$29:D7FB`.
   Marker Y=352 is in the half-open interval [224, 512).
2. `$DD34` sees the flag clear. `$DD51` dispatches type three
   with 16-bit X=6 and DBR=`$29`. `$DD60` uses byte A to
   claim the flag in bank `$7E`. `$DD92` writes the word
   `$FB38` into the new slot at `$0D24`. It has ID `$12`
   and position (2976, 352). The actor pass has already ended.
3. The next pass runs `$01:C36E` at +18. The body, chassis
   and nine linked slots are now allocated. With 16-bit A,
   `$01:C39D` compares 2976−128 against integer X=2850.
   `$01:C3A0 BPL` falls through. The new camera limits are
   (2816, 256) and `$01:C3D9` increments the input lock.
   The player's action first shows the lock one update later.
4. There are 48 visits to `$01:C3E7` from +19 to +66. It
   compares only the camera. On +65 it still sees 2814. The
   scroll to 2816 completes later in that pass. On +66 the
   comparison passes, the body starts with 36 HP and the
   center has 30. The player keeps 28 HP throughout.

[Independent controls](../../../tools/parity/test_x2_moth_column.py)
exercise both directions, the two Y endpoints, a busy flag and
15 busy slot words. Even a nonzero high byte blocks allocation.
After exhaustion, a free slot in the same column remains unused
until another scan. A separate control starts the lock at three
and varies only HP and bit four of `$0A7D`. With nonzero low
seven HP bits and the guard clear, `$08:DCDD` requests `$9E`
and clears the lock before the actor increments it to one.
With the guard set, the service sets bit five instead. With zero
HP it returns immediately. In both cases the actor still increments
three to four. This explains why the lock byte alone does not
identify the player's action. Two forks change only the pad
through +20.

| Last Right | Result |
|---:|---|
| +16 | Camera X stays at 2719. The marker stays free. |
| +17 | X stays at 2848 + 182/256. The actor is allocated. All three visits take the equality branch and keep the lock clear. |
| +18 | X reaches 2850 + 46/256. The lock starts on +18. |

## Foreground and control return

* The [first opening](../native-code/x2/x2-shared-01c87a.md)
  begins on +66. Flag bit six set at the end of +137 and +210
  causes the two subsequent pulses on +138 and +211. Bit seven
  at the end of +283 reaches `$01:C87A` with selector four
  on +284. These events match the isolated room visits 2198,
  2270, 2343 and 2416 after subtracting 2132.
* On +284 the call starts at usable clock 47,708 after V225.
  Eight 16-bit stores at `$2A:A8C4` run from 51,116 through
  82,846. They cover four columns at X=2912, 2928, 2944 and
  2960 on Y=336 and 352. The new index words are in WRAM at
  `$7E:32AC..32B3` and `$7E:32CC..32D3` before flight.
  The request list at `$A6` reaches 80 bytes. Four 16-byte
  tile transfers start in the **next** service, +285. The
  80 bytes include four headers.
* On +343 the [landing](../native-pararoid-surfaces/README.md)
  sets a 60-update wait. On +403 `$01:C914` clears the lock
  after the player has run. A fresh Jump then reaches
  `$08:B9DD` on +404. Pressing on +403 alone or holding that
  press into +404 leaves the action at `$0200` on +404. A
  fresh +404 press gives `$0006`. The foreground stays changed
  in all three input controls.

## Engine comparison and limits

The [predicate comparison](../../../tools/parity/test_x2_moth_approach_managed.py)
checks 20 subpixel pairs against `PararoidS38Opening` at
XSharp `999a448e`. Both `CrossedEntrance` and `Aligned`
agree with the CPU here. The first missing foreground operation
in that source is at the transition from `Assembling` to
`Rising`. The phase and sequence change in
`PararoidS38Opening.Advance`. Its caller in `PararoidS38.cs`
updates the actor and issues a cue. Neither step requests
the corresponding eight foreground changes. The compiled
check covers the two predicates only. In the later
[b278f85d map and palette comparison](b94-moth-glass.md)
the host already edits all eight maps. Compare the retirement
of palette program 1E on the same visit.

The [receipt](b94-moth-approach.json) counts 425
synthetic ordinary polls and one admitted player call per poll,
5,992 submissions, 29,977
component visits and 737 DMA starts.
Clock offsets omit refresh. Changes to logic state, command
submission and DMA timing are checked separately. The subsequent
[BizHawk display control](b164-pararoid-display.md) checks clipping,
colors and layering on this first room and a second input path.

Run `python3 -B tools/parity/native_x2_moth_approach.py`
to check the public report. With Python 3.14, the private X2 USA
image selected via `XSHARP_TEST_ROM_X2` and the reference
directory, add `--private ROOT` to repeat the playback and
the synthetic controls. Add `--write` to regenerate the report.
Keep all recordings, snapshots and transfer contents private.
