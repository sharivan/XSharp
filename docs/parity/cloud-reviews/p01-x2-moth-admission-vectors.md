# P01 · X2 scheduler admission across an interrupted pass

The first post after READY now shares the ordinary $8105..CE75
dispatch cost and the $CE75..CEA4 scan of an empty vehicle slot.
All six control masks must be enabled for that entrance. The ordinary
mapper still saves 34 clocks per disabled mask. Seven synthetic
controls confirm that the $8105 arrival precedes that variable work.

The runtime records the vector that actually serviced each display.
It can come from the wait loop, a retained decoder post or a blocked
sprite pass. Both $8105 and $CE75 are absent on a held display.
The test assigns each later site to the issue or continuation display
by comparing the measured arrival with the interrupt on that same
pass. The former assignment used two recording-specific display
indices. The two explicit regression checks on the interrupted
instructions remain.

The comparison starts on the first player dispatch and checks the
ordered display, address and master clock against the CPU callbacks.
It covers $7E:2000 once per display and ten sites per admitted visit.
Those sites are $8105, $CE75, $CF49, $CF4E, $DC50, $D25A, $D36D,
$7E:2680, $D2AA and $812B.

| Entry | Displays | Visits | Exact callbacks | Differences |
| --- | ---: | ---: | ---: | ---: |
| Neons | 729 | 727 | 7,999 | 0 |
| Burner | 609 | 609 | 6,699 | 0 |

In Neons the [camera scan](p01-x2-moth-life.md) reaches $DC50 before
the vector on display 484. The HUD, lists, command, return and slot
acknowledgement follow the vector. On display 491 the [second
interruption](p01-x2-moth-decoder.md) leaves only $812B after the
vector. Neither continuation reaches $8105 or samples another pad
for the player. These checks cover the selected CPU sites only.
