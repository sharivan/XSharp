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
  uses high BG2 tiles over the lower platforms. OBJ1 pieces go behind both
  maps, OBJ2 is above the shell and below high BG1 and OBJ3 clears the ladders.
  The moving links have independent priority, orientation and palette fields.
- The loaded object graphics use keys 5 and 6. The atlas for group $0A
  applies $05:A3B0 transfers against the resident neutral head. The iris
  and the damage receiver occupy separate slots.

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

The integration tests use the packaged terrain, camera scanner, an active
player, real atlases, a device-free sound channel, limited and open slot
modes, and an occupied pool. They check the high plane on entry, the handoff
to input, linked slots, head damage, flash boundaries and departure.
These are isolated CPU and engine checks. They do not certify a full BK2
run or per-pixel parity on a desktop display.
