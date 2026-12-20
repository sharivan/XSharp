# Crush Crawfish body timing

X3 USA SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`, event `$54`.
These boundaries come from static inspection of the local ROM and the
[room layout](../../encounters/X3-CrushCrawfish.md). They count calls to
`CrushCrawfishControl.Advance` after admission. Door delays, pauses and the
external defeat effect run on the host.

## Entrance and animation

At `$03:D0D4`, the grounded player and transition gates precede positioning.
Facing uses the event coordinates. The stage 06 camera at (6144, 1536)
then places the boss at (6336, 1504). The placement update selects idle.
The first vertical move follows on the next update.

| Update relative to placement | Result |
| --- | --- |
| 61 | Y 1687, still above the terrain probe threshold |
| 62 | Y 1690, first call to `$04:C0F7` |
| 66 | Y 1702 before the probe, Y 1703 after correction over the floor at 1728 |
| 67 | Selector 4, first advance of the entrance script |
| 140 | Pose 7 and marker `$80` |
| 141 | Enter the fill step and set the timer to 2 |
| 143, 145, …, 205 | Add one HP and request cue `$15` on each pulse |
| 207 | Face the player, enter combat and optionally request music `$1A` |
| 208 | Select dash animation 1 |
| 217 | Pose 2 and marker `$80`, timer still 30 |
| 218 | First horizontal movement |

The script table starts at `$3F:B659`. `$04:B967` loads the first key.
`$04:B94A` clocks it on the same update, after the handler. The next handler
sees the resulting marker. `AnimationAge` counts advances since selection.
The terminal grab key branches back two keys, alternating poses 6 and 7.

## Combat ordering

1. `$02:DF64` decrements the reaction counter and restores row `$17` on expiry.
2. The action runs. `$03:D4FF` first checks the waiting timer, then the low
   byte of player Y. Only Y at least `$90` and HP below 16 consume a shared
   RNG draw. The low bit selects the reverse dash.
3. Both dashes add only horizontal speed. The stored vertical speed remains
   +3. `$03:D5C8` and `$03:D5CF` request effect `$10` when `$09CC & 3`
   is zero. `$02:DF8A` adds 24 to integer Y and a facing-dependent offset
   to X. Facing left uses +24 for a forward dash and −16 for a reverse dash.
   Facing right negates those offsets.
4. The dash tests overlap at the moved position. A forward grab against a
   living player or a reverse contact shot ends that move before terrain.
   Otherwise the terrain callback corrects the position and reports wall flags.
5. `$03:D1EF` polls weapons at the corrected position. A positive result
   reduces HP even while the recovery counter is active. Nonlethal damage
   requests `$20` at `$04:CF40`. With a zero counter the body additionally
   requests `$21` at `$03:D230`, sets the counter to 60 and selects row 1.
   The weakness recovery at `$03:D566` can set a new counter of 90 while
   row `$17` is already active.
6. Advance the selected animation, including any new hit reaction.

## Capture and exit

The grab starts with 191 ticks. `$03:D352` reads the previous marker for
the held position, decrements the timer and checks escape. `$03:D695`
counts at most one press per update. Eight presses in a 30-update window
release the player on the final update of that window. Damage pulses occur
on remaining times 160, 128, 96, 64 and 32. The release cue is at 16.
The host must process release even if the grab began on that update.
Releasing the host's capture on lethal damage is a lifecycle safeguard.

Lethal damage selects the stagger image after the current action. The next
update starts the 60-tick wait at `$02:E0BA`. After 60 decrements the next
update requests the external effect. Completion sets the final step and
the next update removes the body. Defeat holds the animation clock.

`X3CrushCrawfishControlTests` exercises the room, action boundaries,
callback order, capture snapshots, receiver changes and defeat handoff.
Its ordering test injects a wall after landing to distinguish probe positions.
The controller stores the animation and escape counters in snapshots. Terrain,
overlap, weapon and random callbacks belong to the current update only.
These checks do not establish live whole-scene timing or rematch integration.
