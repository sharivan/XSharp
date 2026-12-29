# CF-0 and the X2 opening stage

## Starting the encounter

X2 stage 00 places event 72 at (7296, 864), type 3 ID $0E subtype zero.
With the left edge at 7168 the initial checkpoint-2 view does not contain
the marker. A downward scan at top 592 excludes it, the next pixel includes it.
The horizontal hatch is a separate object (`secondDoor=false`, `FinalSound=true`).
It cannot start the battle by itself. The opening drops X through the hatch
before the arena owner takes input. A player in a transition cannot be admitted.

- [$07:934F](../native-code/x2/x2-actor-0e.md) sets the player OBJ bits
  to $30. The encounter owns the temporary high-plane request. Map and
  checkpoint overrides retain precedence. Removal restores the previous request.
- $07:935D selects stage palette 5. Its only transfer at $06:9E9A is row 5
  from $05:D3C0. The preceding map trigger selects 4. Entering this room
  changes neither the other rows nor the checkpoint used by a retry.
- BG2 follows the body using source coordinates ($0670, $0758). The shell
  uses high BG2 tiles over the lower platforms. OBJ1 clears low BG1 behind
  the shell. OBJ2 clears the shell below high BG1 and OBJ3 clears the ladders.
  The moving links have independent priority, orientation and palette fields.
- The loaded object graphics use keys 5 and 6. The atlas for group $0A
  applies $05:A3B0 transfers against the resident neutral head. The iris
  and the damage receiver occupy separate slots.

## Controller run on BizHawk 2.11

The [input runs](cf-0/controller.txt) start at power-on. They drive the X2
USA image across the opening stage, through the hatch, a lost life, a second
entrance, all 32 HP of the actual fight and departure. Neither pass loads a
state or writes to game memory. Both use the BSNESv115+ core, the CX4 firmware,
muted output, a 100% throttled clock, zero skipped frames and 256 by 224 pixels
(8:7). One pass pauses after each frame advance. The other reads while running.
The [receipt](cf-0/paired.json) covers 10,350 consecutive inputs in each pass.
The controller, all RGBA pixels and the five complete domains (WRAM, VRAM,
CGRAM, OAM and APURAM) agree at every step. The sampled files retain only the
first 8 KiB of WRAM. The full WRAM digest is independent of that extract.

These numbers count displayed fields from power-on, including transfer waits.
The contact byte at $0A06 changes to $3B on landing. On the first visit,
integer Y is already 1183 one field earlier. A position-only test gives the
wrong answer.

| Event | From stage start | After losing a life |
| --- | ---: | ---: |
| First $1E/02 | 5419 | 6865 |
| $0040 clears | 5464 | 6911 |
| $07:937B admits the owner | 5465 | 6912 |
| Floor contact | 5496 | 6941 |
| First $1E/04 | 5497 | 6942 |
| Parts assembled | 5500 | 6947 |
| Head changes queue | 5741 | 7188 |
| Gauge reaches 32 | 5806 | 7253 |
| Walk chosen | 5851 | 7298 |
| Input and new arm order | 5852 | 7299 |

Both landings precede assembly. The engine's 46-visit loading interval agrees
with the first pass and the isolated Mercury measurement below. The continuous
retry takes 47 visits. Reconstructing the last transfer phase on retry remains
open. Do not apply a checkpoint-specific extra tick.

### Screen-left arm

The first foot pixels are already visible at 5529, at the top edge from
wrapped OAM Y. The previous image has none. The arm enters OBJ1 on the first
walk step. The image at 5852 still shows the previous submission. At 5853
there are 3,672 visible OBJ1 pixels. The PPU check resolves the earliest
opaque OBJ after the per-line object and tile limits, then interleaves it
with mode 2 maps. It uses the scroll from the preceding distinct $09CC
visit. For instance, 5860 uses 5858.

At 5889, the hand, pin and links overlap on the **same** plane. Only pixels
where the two groups have different nontransparent colors count. A third
object or a higher background can still hide the overlap.

| Earlier group and OAM slots | Later group and slots | Different colors | Earlier group visible |
| --- | --- | ---: | ---: |
| Hand 96–99 | Wrist 102–110 | 731 | 703 |
| Pin 101 | Shoulder 119–127 | 138 | 60 |
| Wrist 102–110 | First link 111–114 | 295 | 36 |

The head target switches from queue 6 to 4 at $02:E37B when the eye stops
submitting. In battle the far hand moves from queue 0 to 4. The linked
actor scan precedes the small slots. Each entry in `submission` records the
slot address, queue (+$12) and OBJ attributes (+$11). In the open pool,
the engine preserves dispatch order without assigning fictitious addresses.
The hand and wrist can no longer be sorted simply by construction time.

### Destruction and departure

The last hit occurs on 9331. The owner enters mode $0C on 9332. At 9697
the window spans the screen and $07:99F5 clears BG2 in $00C1. The old
map remains in VRAM. The inverted head retains OBJ2. Hands and feet switch
to OBJ3. The sixteen small fragments use their own selectors and orientation
draws. The initial stage draw moves the seed from $6882 to $39BB. The linked
draws end at $2881. The [feet and hands](../native-code/x2/x2-actor-0f.md)
subtract 128 and 80 subpixels per visit respectively. The
[small links](../native-code/x2/x2-pool-f653-01.md) subtract 64. The bounce
preserves the fraction. The two visibility windows are $00:D834 and $00:D859.

The clear signal is a timer boundary, independent of the last fragment.
Four links remain on 10102. One remains at 10112 and none at 10127.
A visible fragment still contributes 111 and 80 OBJ2 pixels at 10104 and
10108. The VRAM sample from 10105 matches each of those two full hashes.
The preparation at 10138 and rise at 10146 agree with the +36 and +44
boundaries below. The departure skips the pose. The sound command guard
is checked independently in the original routine.

### Repeat the check

Run from the XSharp checkout with the private inputs and the Linux BizHawk
2.11 runtime configured. `BIZHAWK` names the directory holding `EmuHawk.exe`.
Choose a new private output directory outside Git.

```bash
set -eu
export XSHARP_TEST_X2_CF0="$(mktemp -d)"
for mode in normal paused; do
    python -B tools/parity/linux_x2_mechaniloid.py capture "$mode" "$XSHARP_TEST_X2_CF0/$mode" \
        --emulator "$BIZHAWK/EmuHawk.exe" --rom "$XSHARP_TEST_ROM_X2" --firmware "$XSHARP_TEST_CX4"
done
python -B tools/parity/linux_x2_mechaniloid.py compare \
    "$XSHARP_TEST_X2_CF0/normal" "$XSHARP_TEST_X2_CF0/paused" --verify
```

The reconstruction checks every RGB555 sample on 24 selected fields. It
does not certify a whole XSharp movie, the flash itself or the Windows
renderer. The earlier runs below use different entry conditions.

## Hatch and draw order measurement

The supplied USA image (SHA-1 `637079014421563283cded6aeaa0604597b2e33c`)
was run with BSNES Mercury Accuracy 094 (20220807, Cx4 HLE), muted, with
a 60.099 Hz frame limit and no skipped updates. The reference is an
isolated checkpoint probe, separate from the BizHawk movie suite.
At the first entry to stage initialization ($D1 = 4, $D2 = 0), select
checkpoint 2 at $1FB4 and allow the fall with no other input. Keep the
returned video, WRAM, VRAM, OAM, CGRAM and PPU writes for each update.
Use the first $1E/02 player visit at (7304, 811.75) as the origin.

| Relative visit | Observation |
| ---: | --- |
| -191 | Camera top 595. The type 3 slot is allocated and remains in state zero. |
| -27 | Setup writes 2 to $CF and requests object load 10 with palette 5. |
| 0 | $2105 is 2. The second transfer is still busy. |
| 45 | The transfer ends. X has reached Y 1007.25. |
| 46 | $07:937B puts the owner at (7424, 688) and sets the delay to 33. |
| 76 | X lands at Y 1183.5. The owner's delay is now 3. |
| 79, 80, 81 | The owner enters modes 6, 8, then $0A. The limbs are assembled. |
| 110 | The first pixels of the descending foot appear in the upper-right region. |
| 432 | The meter has finished and the walk is selected. |
| 433 | The arm at screen left changes to OBJ1 while the other remains OBJ2. |

The C# room models the remaining busy period after the hatch releases X.
It samples the current player position only once that period has elapsed.
The standalone owner tests start at the already-ready $07:937B entry.
The isolated CPU test independently verifies that every nonzero $0040
blocks that entry. The measured interval is specific to this load and
is not a general decompressor simulation.

At visit 470 the owner is at (7335, 1200). The far hand includes OAM
entries at (60, 117) and (44, 117) with attribute $1B. The arm's $19
and $1B entries sit behind the shell while the $29 and $2B entries are
in front. The low foreground is opaque even in the empty-looking area.
In mode 2, the order from back to front is low BG2, OBJ0, low BG1,
OBJ1, high BG2, OBJ2, high BG1 and OBJ3. Drawing OBJ1 before low BG1
therefore loses the entire arm. The ordinary and fixed-color passes now
use the same ordering. A high player layer continues to clear the ladders.

## Checks

`tools/parity/test_x2_mechaniloid.py` runs the actor and small-effect passes
on the supplied X2 image. `X2MechaniloidControlTests` hashes the same ordered
integer records. X stays at (7220,1200) with no incoming shots in both runs.

| Seed | Compared visits | Fields per state | Coverage |
| --- | ---: | ---: | --- |
| 0 | 796 | 134 | Fall, landing, eye opening, gauge, two steps, turn, watch and punch |
| 1 | 1,056 | 134 | Same entrance, jump, landing, short jumps |

Each record includes the owner position in 1/256 pixels, signed stored
velocities, action, phase within it, gauge, completion and following masks,
the head position, head and eye frames, and six readings per moving link.
The link readings are X, Y, pose, OBJ attribute, priority byte and command tag.
The two traces share an opening. Their lengths count visits, not unique poses.

The damage row belongs to the head, centered ten pixels below its origin.
Hands and feet have separate contact and deflection. The owner's zero-HP
sequence is independent of the ordinary Maverick explosion. The original
tests in `test_x2_boss_exceptions.py` cover the two timers, a falling kill,
the palette pulses, detached parts, and the final stage-clear signal.
The expanding flash uses the inclusive second window ($2128/$2129) before
the next radius increment. $00CA includes the backdrop. Low object palettes
bypass addition. No common explosion sprite is requested.

## Leaving the arena

CF-0 raises $1F36 and $1FD2 after scattering its parts. The 480-visit
room timeout and the player's departure sequence use different counters.
[Stage setup](../native-code/x2/x2-stage-route.md) at $00:9700 sets $1FD4
to one for stage zero before checking any weapon. The guard at $08:B177
therefore uses the short wait. The guards at $08:B1B4 and $08:B1E3 suppress
both command $24 and the pose. With a supported player, the preparation
for teleport begins on visit 36 and the rise on 44. Imported saves retain
their actual flags. A zero bypass byte in an artificial stage-zero test
exercises the long path but does not represent a normal stage start.

`test_x2_victory_departure.py` runs stage selection before dispatching
the player. `X2VictoryTimingTests` checks the same boundaries with and
without campaign state. The room fixture checks the latch after debris.
Ordinary first-clear victories still select the active game's bank.

In a second muted BSNES Mercury accuracy run from the same CP2 route,
I set the head's remaining HP to one before a jump shot to isolate the
last hit. In this recording the hit was on update 112, the clear signal
on 886, the preparation on 922 and the rise on 930. X was off screen by
946. The pose substate was absent. The CPU test checks the music command
separately. Counts here include display updates during transfer delays.

The integration tests use the packaged terrain, camera scanner, an active
player, real atlases, a device-free sound channel, limited and open slot
modes, and an occupied pool. They check the high plane on entry, the handoff
to input, linked slots, head damage, flash boundaries and departure.
These are isolated CPU and engine checks. They do not certify a full BK2
run or per-pixel parity on a desktop display.
