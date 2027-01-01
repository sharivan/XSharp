# P04 X3 actor submissions to the CX4

The continuous camera test projects the integer position, event,
attributes, sheet and image byte of every other submitted actor.
Each input is compared before publication. Unknown actor types and
unreviewed shot variants fail the projection.

| Scene | Ordinary records | Set pending bits | All records |
| --- | ---: | ---: | ---: |
| Heart Tank | 855 | 839 | 2,298 |
| Neons | 1,819 | 1,728 | 3,922 |
| Climb | 5,034 | 4,846 | 9,099 |
| Total | 7,708 | 7,413 | 15,319 |

Clearing the ordinary inputs first failed at $0B4D on Heart Tank and
the climb, and $0D1D on Neons. The complete test now compares 122,552
bytes across fixed and ordinary submissions. Dust and explosion cells
share the same mapping as the Frost Shield check. The belt and history
readers use their own integer positions even without separate renderer
entries. The mount uses the unmirrored image at its default facing.
$07:C2C6 copies the body attributes and $02:F710 clears the priority
bits, giving $8D on all 61 submitted mounts including both releases.

## Broken shell and impact

In Neons the first remaining mismatch after projection was the shell
fragment at $1898 on input 194. In the preceding visit $07:B718 sets
$AD on the ceiling Crablaster. $02:D9FE writes that value to all four
small slots, preserving the vertical flip. The engine previously lost
the flip on a nonlethal break. The correction affects 115 submissions.
The 118 destroyed body submissions retain their randomized orientation
and the same RNG calls.

The charged impact at $10D8 enters $01:9085 on input 193. The initial
cell is transferred in the same visit. On 195 and 197 the animation
tail at $04:B9AF advances the script after the transfer gate. $04:BCB3
clears each new request on the next visit. The projector follows the
script transition to preserve the pending bit.

Run X3CameraSequenceTests, X3QueuedMountTests, X3FrostSubmissionOrderTests
and the Crablaster, Tornado Fang and arm orb tests with the existing
exports. This verifies the submitted inputs used by the clock on these
routes. The actor CPU interval and competing uploads still rely on
observations. The comparisons do not establish final screen pixels.
