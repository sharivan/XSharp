# Wheel Gator combat after the first wave

This review extends the [room and wave tests](x2-gator-room.md). The
[body disassembly](native-code/x2/x2-actor-3c.md) identifies both weapon
passes. The [shared receiver](native-code/x2/x2-boss-damage.md) supplies
the slot order and weapon response. The tests below count visits to the
combat action and its receivers.

## Choice after an ambush

At $03:B88E, a nonzero outgoing shot count and zero player +$2F propose
guard. The previous choice can still reject that proposal at $03:B8C8.
The slide entry at $08:BA57 clears +$2F. The first unsupported walking
step also retains zero. XSharp already exposes this state through
`Player.AirborneForEnemyReaction`.

With seed 4, the previous ground check picked a volley and consumed a
random draw in both of these cases. The actor now guards with no draw.
Falling with a shot and sliding without one both keep the draw and volley.
The tests use an ordinary outgoing shot. The engine still derives its
count from active or spawning weapons that block switching. Exact $0A0D
ownership for every special weapon and mixed loadout remains open.

## Mouth and body

$03:BEB1 checks the mouth at its new facing. The order is $10D8 through
$12D8, stride 64. A shot with a nonzero suppression byte cannot be
selected again. The shared X2 scan keeps unnumbered weapons in entity
order after the numbered records. Room enemies keep their original X2
family filter. Wheel Gator also accepts the host's other weapons.

$03:BED8 invokes row 5, stores the selected column in $1F56 and starts
the swallow. The body still calls $08:D79A at $03:B806. Each scan ends
on its first overlap, including a reflection. A numeric zero still writes
impact routine 8. The X2 pellet must remain in its slot through that
visit. The later weapon dispatcher owns its retirement. Column $0F skips
the inhibit increment and can be the first contact in both scans.

The first call discards its hit status. Only the second call can start
the ordinary flash, recoil and hit cue. Starting at 32 HP with no prior
flash, the bounded CPU and managed tests give the following results.
The optional second slot contains Strike Chain column $0C.

| First column | HP after mouth | HP with second slot | Final flash with second slot |
| --- | ---: | ---: | ---: |
| $00 | 32 | 27 | 59 |
| $04 | 24 | 19 | 59 |
| $07 | 32 | 27 | 59 |
| $1D | 31 | 26 | 59 |

The CPU test uses the ordinary pellet dispatcher, then changes the
placement and weapon column for a controlled collision. It reaches two
calls to $08:D79A in the same body visit. This tests the receiver and
does not establish that every combination can be fired together.

**Forced zero HP is an explicit difference.** With HP 8 and column $04,
or HP 1 and column $1D, the injected first call consumes the last HP.
The second CPU call exits early at zero and the body remains in swallow
on this visit. A playable route to that state has not been demonstrated.
XSharp keeps its ordinary defeat path for a terminal hit to avoid leaving
the room active with no HP. This safeguard needs a separate reachability
check.

## Drill and terrain

$03:BDC8 probes 37 pixels ahead of the moved body. Sixty grinding visits
later $03:C0E1 writes 40 pixels ahead at the same integer Y. The terrain
lookup in XSharp accounts for a layout origin one pixel above the world
origin. The write previously used raw Y. At local Y 143 the drill left
the struck row solid and changed the cell below. The write now uses the
same conversion as the probe.

`X2WheelGatorDrillTests` drives the jump, alignment, charge and grind
against the installed foreground in stages 08 and 12. At local Y 143,
the two sides install $33 and $30 in stage 08, $106 and $104 in stage 12.
The checks also cover Y 139 and 148, both adjacent cells, the last
unmodified tick and the material seen by the next wall probe.

## Verification scope

- `X2WheelGatorDefenseTests` covers the host decision, slot order, impeding
  reflections, turn before interception, pellet lifetime, HP and recoil.
- `tools/parity/test_x2_gator_defense.py` checks the original decision
  and two receiver calls with the reviewed USA build input. Sound output
  is disabled. The tests generate the starting state in memory.
- Existing controller, projectile, atlas, room terrain and Sand Machine
  checks cover neighboring paths.

These fixtures do not compare a complete movie, every actor slot or
Windows draw output. The full player route, exact special-weapon counter,
forced zero-HP case and replay through room exit still need independent
verification.
