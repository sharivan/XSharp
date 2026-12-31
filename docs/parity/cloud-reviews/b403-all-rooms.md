# B403 · Start on all eight X2 rematch entrances

[Ostrich baseline](b403-rematch-pause.md) · [Observer](../../../tools/parity/linux_x2_pause_rooms.py) · [Checks](../../../tools/parity/test_linux_x2_pause_rooms.py)

## Path and limits

Two fresh BizHawk 2.11 processes on Linux ran X2 USA in BSNESv115+ at
100% with sound, skipping and turbo disabled. Both used the initial
selection and hub jump windows of the baseline, including the eight
weapon words. Save at hub visit 244 and follow the upper-right approach.
At `$00:9932` check that `$1FB4` is 8. Keep that value for Ostrich.
For each other destination change only this selector before transfer.
These seven controls check the receiving rooms. They do not prove the
paths to the other seven pads. No boss, meter, player, camera, input
history, random seed or graphics completion is set by the observer.

The first pass locates the four samples from live actor state. The
second repeats the neutral route and forks one Start pulse per sample.
Each restore checks the full WRAM hash and display counter. The room
with Wheel Gator uses the second body record at `$0D58` (ID `$3C`).
The first record (ID `$45`) controls the room. An earlier diagnostic
mistook that record for the body, so it had no first-gain fork. The
coverage check rejected it.

## Decision boundaries

Count gameplay visits at `$00:98F6`, starting at zero. The first Start
sample always targets visit 0. The lock column is the first visit with
`$0A46=$80` at `$00:9905`. Gain refers to the low seven bits of body
`+$27`. The decision delay counts emulator frames from the poll at
`$00:E52E` to the store at `$00:9F6C`. The active delay runs from that
store to `$00:C183`. The order within each cell is arrival, first lock,
first gain, release.

| Point | Body | Lock | Gain | Release | Decision delays | Active delays |
|---:|---|---:|---:|---:|---|---|
| 2 | Morph Moth | 0 | 100 | 164 | 28, 28, 0, 49 | 41, 41, 41, 41 |
| 3 | Wire Sponge | 0 | 198 | 262 | 28, 28, 0, 49 | 41, 41, 41, 41 |
| 4 | Bubble Crab | 0 | 248 | 312 | 28, 28, 0, 49 | 42, 42, 41, 41 |
| 5 | Flame Stag | 64 | 237 | 301 | 0, 29, 0, 49 | 41, 41, 41, 41 |
| 6 | Magna Centipede | 0 | 142 | 206 | 30, 30, 0, 49 | 41, 41, 41, 41 |
| 7 | Crystal Snail | 0 | 642 | 706 | 28, 28, 0, 49 | 66, 66, 41, 41 |
| 8 | Overdrive Ostrich | 32 | 418 | 482 | 0, 0, 0, 49 | 41, 41, 41, 41 |
| 9 | Wheel Gator | 0 | 115 | 179 | 28, 28, 0, 49 | 42, 42, 41, 42 |

The 32 forks reached the menu, including the six repeated arrival/lock
samples. After masking out the Start edge, the decision rows matched the
corresponding neutral visits, including position, RNG, cycles and meter.
All eight fills occupy 65 visits through release. No wall-clock delay
should be added to the actor timeline to account for the load or fade.

The 5,472 rows matched byte for byte. Each run logged two X11 BadMatch
warnings and no Waterbox mismatch. These controls compare execution,
without image or audio claims.

## Scheduler and projection checks

A second [observer](../../../tools/parity/linux_x2_rematch_work.py) reads
the player action and contact, slot one, decoder and two later enemy
records. Its two cold starts matched on all 1,809 records. All fields
shared with the neutral controls above matched on the same visits.

* Crab takes control on the first stationary visit. X changes from
  `$22/00` to `$1E/02` on the next visit.
* Stag locks on visit 64 when X requests idle. The ground bit stayed
  set on the preceding visit. In Ostrich's room, the ground bit is
  clear on visit 30. Visit 31 requests idle and keeps velocity
  `$F800`. The previous contact read at `$08:E722` and the action read
  at `$08:E731` first both succeed on visit 32.
* The first Snail visit has `$09CC=$C8`. Slot one is busy through
  visit 42. The decoder latch at `$F5` has already cleared on visit 17.
  The body leaves its wait at 43, starts dropping at 44, aligns at
  320 and starts bouncing at 385. The spin tests the game clock
  modulo eight, so an unrelated starting phase changes this duration.
* The [CPU route](../../../tools/parity/test_x2_ostrich_rematch.py)
  executes `$08:F160` on visit 33 in the same pass as the first
  allocation. Role 04 first becomes visible at 34. It reaches X=1722
  on visit 122 when the later record starts role 02 at `$08:F2C9`.
  Role 04 stays at 1722 through visit 124. Role 02 moves to 1714
  on 123 and first becomes visible on 125. Role 02 retires on 205.
  The primary actor consumes the result on 206 and is visible on 207.

## Reproduction

Use fresh folders outside either checkout and the isolated environment
specified for the existing Linux BizHawk tools. The observers start
private emulators via the shared capture launcher. They keep separate
configuration and firmware copies and never use a running GUI.

```sh
cd tools/parity
export XSHARP_TEST_X2_PAUSE_ROOMS="$private/body"
export XSHARP_TEST_X2_REMATCH_WORK="$private/timing"
python -B linux_x2_pause_rooms.py "$private/bodyA" "$private/bodyB" \
  --emulator "$emu" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
python -B linux_x2_rematch_work.py "$private/bodyA" "$private/timingA" "$private/timingB" \
  --emulator "$emu" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"
python -B -m unittest test_linux_x2_pause_rooms test_x2_intro_pause test_x2_ostrich_rematch
```

Omit the three options to verify an existing pair. The tests retain
the SHA-256 receipts. Keep the ROM, firmware, saves and captures private.
