# World sprite priority in X1, X2 and X3

The [map controls](../../level-editor.md#sprite-layers) address the two
world sprite planes already drawn by the engine. The low plane corresponds
to OBJ priority 2. It follows low foreground tiles. The high plane corresponds
to priority 3 and follows high foreground tiles. `Sprite.Priority` orders
siblings on one plane. The trace records -2 for OBJ0 and -1 for OBJ1.
Both priorities keep their own passes within the low queue. In mode 1
these precede both low maps, as for the [X2 factory cover](x2-factory.md).
For an interleaved mode 2 background such as [CF-0](x2-mechaniloid.md),
OBJ0 draws above low BG2 and below low BG1. OBJ1 then draws above low BG1
and below high BG2. This also applies during fixed-color composition.
HUDs, interface objects and explicit background
programs use separate passes.

## Evidence

`tools/parity/test_sprite_priority.py` runs the player instructions and
projectile initialization against the pinned images. The table below covers
41 player entries. Use X coordinates as unsigned integer pixels.

| Game | Source | Result |
| --- | --- | --- |
| X1 | $81:81D4 reads $86:BAC2 | Stage 01 is high, other 12 entries low. |
| X1 | [$87:C242, $87:C114, $87:C1D6](../native-code/x1/x1-shared-87c242.md) | The waiting boarding platform selects high for $1500 through $191F on both contact branches. The first folding update clears bit 4. The final opening command restores it. |
| X2 | $08:9577 reads $06:AF78 | Stage 05 is high, other 12 entries low. Placed lives take the stage table separately at $01:E369. |
| X2 | [$07:934F](../native-code/x2/x2-actor-0e.md), $01:CB76 | CF-0 setup sets bits $30 in the player's +$A2. Boarding the Ostrich rocket writes $30. The lift in priority applies to the encounter, not the entire Intro Stage. |
| X3 | $04:8168 reads $06:B3A2 | All 15 entries start low. |
| X3 | [$07:B10B and $07:B212](../native-code/x3/x3-actor-carry-arm.md) | Carry Arm saves the player flags and ride mask separately, raises both, releases movement and later restores the priorities on the return trip. |

The object load records in `native-object-programs` yield priority 2 for
467 X1, 467 X2 and 379 X3 records before actor code runs. These records
are resource defaults. They cannot determine a scene's order by themselves.
The player buster copies bits $70 at $81:A562, $01:88E1 and $01:8B7F
respectively. The X2 Item Tracer instead forces both priority bits with
`ORA #$36` at $01:897B. The launch attribute remains on the shot when
the player later crosses a layer boundary. Other actor-specific examples
include the Blecker floor, X2 lava children and the searchlight. Preserve
their own changes and relative ordering in Automatic mode.

## X1 live priority changes

The first [route comparison](x1-port-replay.md) identified 2,406 different
actor priorities. At $83:E45C Tombot selects high unless bit 1 of the
subtype is set. This is independent of immediate takeoff. Igloo's $12
child starts low. The parent switches high at $83:E5E6 before attempting
fragment allocation, even if both requests fail. At $81:EE8D small
explosions take X's current priority during initialization. An imported
explosion retains its own saved bits. Replaying the same inputs after
these changes produced 37,511 equal and zero different live priorities.
See the [movie trace](../movie-scene-trace.md#graphics-layers) for the
eligibility rules and the limits of low-memory evidence.

For order within a plane see [Object order](object-order.md). Both
list selection and the sequence of submissions matter.

## Checks and scope

The engine tests exercise render-list membership, the priority of neighbors,
stage tables, metadata, checkpoints, original placements, invalid values,
the airport routes, rocket boarding, Carry Arm with and without a ride and
cancellation. The editor tests exercise the preview, class defaults and
placement overrides, history, source save, package build and reimport.
The Windows smoke checks exercise the selectors on the property grid.
They compile on Linux and still need a Windows execution.

This audit covers the default and selected scene writes. The three resource
counts do not certify every animation, OAM entry or level. For example, the
X1 fortress sequences at $82:DFB9, $88:BBDA and $88:E12F also set bits $30
during their own defeat or release scripts. The title and weapon demos use
their own presentation logic. The low world plane cannot make a missing
background program or an absent scene controller visible.
