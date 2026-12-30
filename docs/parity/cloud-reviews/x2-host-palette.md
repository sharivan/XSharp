# P04 · The first stage palette and slot one

`X2ObjectGraphicsTask` now listens to stage palette requests for the
lifetime of the assigned task. A streamed selector at $01:FDEC and a
direct boss call into $00:B1A8 both reach $00:B236. The selector can
be zero. The handler posts the palette flag even for an empty list.

The X2 USA NMI tests whether $A1 is nonzero. Several posts before that
test need one full palette transfer. The flag can be set with slot one
idle and $1F38 zero. It does not start a decoder, claim an upload unit
or stall a boss waiting on those resources. Charge-only requests retain
their separate $A2 path. The existing profile, early motion and original
slot settings gate the host callback. Replacing the task detaches both
callbacks. A task which implements only slot-one activity can ignore the
new callback.

## Admission controls

Each row starts at the initial state of the corresponding private BSNES
WRAM capture, checked against the [receipts](../movie-wram-receipts.json).
These are changes of selector and observations of slot status. An unchanged
selector does not rule out a write of the same value. A pending $A1 can
also come from palette animation or another producer.

| Recording | Samples | First $1F1A change | First $1F18 change | First nonzero $0040 and first release |
|---|---:|---|---|---|
| Sea Canthller | 6087 | 8 → 9 at 153 | 7 → 2 at 185 | 2 at 185, zero at 217 |
| Basic Movements | 6843 | Unchanged | Unchanged | Idle throughout |
| Gap Jumps | 4187 | 4 → 5 at 497 | 6 → 5 at 1761 | 2 at 1761, zero at 1790 |
| Gator Capsule | 7396 | Unchanged | 0 → 2 at 460 | 2 at 460, zero at 502 |
| Stag Final Climb | 3488 | Unchanged | 3 → 4 at 3211 | 2 at 3211, zero at 3251 |
| Moth Stage (begin with neons) | 918 | Unchanged | 0 → 12 at 490 | 1 at 490, zero at 584 |

The [Sea Canthller entry](x2-sea-initialization.md) needs the palette
before the object request. Basic Movements has $A1 set at sample 4 with
both selectors still zero. Gap Jumps changes object set again at 2184
while slot one is busy. The [Moth boundary](../x2-moth-interrupt-boundary.md)
includes request replacements at 506 and 548 before the first release.
Neither a change of object set alone nor one upload per display can
describe these cases.

## Verification and limits

`X2HostPaletteTests` checks the shared queue at the command, at the next
NMI and after a subsequent idle NMI. A full trigger visit with and without
the event listener must give the same clock. The tests cover both snapshot
formats, slot-only implementations, attachment and removal, the other
games and an active task from a different stage.

The timing host still has to supply its own loader and advance the live
scheduler. Ordinary play without a timing host keeps its existing path.
The host should use one authoritative source for each object crossing.
An observer of a stage palette only posts the flag. The trigger planner
still accounts for the CPU work. Animations, camera tiles, small-slot
commands, dispensed graphics and charge transfers need their own producers
in dispatch order. A movie import also needs the ongoing decoder, live
sprite work, controller state, interrupt phase and pending queues. This
control does not establish rendered colours, all actor states or complete
movie parity.
