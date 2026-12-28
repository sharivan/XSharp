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
