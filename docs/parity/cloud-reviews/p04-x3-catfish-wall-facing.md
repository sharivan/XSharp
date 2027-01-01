# X3 wall direction at the transition to fall

The [Heart Tank pass](p04-x3-catfish-heart-pass.md) left six
charge-effect directions and two armor attributes different.
The movement controller was already holding the correct wall.

$04:89BA writes the current facing after applying the active
cell's flip to the saved wall side at +4E. The first image
retains the wall side. At the next image, the particle copy
at $01:856E and both armor copies at $01:838C face away from
the wall. They still see that outgoing image when $04:B900
requests fall. The first falling visit publishes a new facing.

In isolated CPU tests, reversing +4E reverses all three copies.
Increasing the old image's duration delays the flip. Clearing
the flip on the last slide visit keeps the outgoing image but
changes its direction. The managed attachments now sample the
current or outgoing wall pose without changing movement input.

## Observations

The unassisted recording has 964 matching armor attributes and
383 matching charge directions. Across 5,120 uniquely linked
records the field comparison reports 26,802 equal, zero different
and 1,846 unavailable. Those include 1,710 consumed camera
markers, 135 priorities without a submitted object and one
uninitialized side. All 1,174 active pairs still agree.

| Adjacent playback after load | Armor attributes | Charge directions |
| --- | ---: | ---: |
| Catfish opening | 2,230 | 22 |
| Climb to body armor | 2,726 | 282 |
| Neons to Heart Tank | 1,402 | 244 |
| Frost Shield | 11,030 | 1,627 |
| Tornado Fang | 4,070 | 249 |

These counts exclude the loaded observation. Before dispatch in
the opening, the player record is vacant through display 37.
Its retained position is unavailable. The same boundary occurs
in both earlier opening traces. These checks cover attachments
and do not establish full playback or pixel parity.

The 83 focused C# controls and ten Python cases in
`test_x3_catfish_heart_actors` and `test_x3_heart_actor` passed.
