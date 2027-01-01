# P02. Ground dash with a carried shield

The first dash action reads two directions. $04:C9ED checks the
incoming facing for its terrain corners. Facing left there adds
24 master cycles. $04:AF79 uses the newly chosen direction. A left
dash adds 32 cycles there and the usual ten at each of $8A91 and
$B576. A reversal need only take one of these paths.

A carried shield takes $04:AB6A to $AB60 with +$7D set. The load,
branch and return cost 30, 22 and 42 cycles. This gives 2,498 for
ordinary preparation and 4,076 for a right-facing dash request
before any direction countdown. The arm timer branch at $04:A5DE
adds 60 in the action. This places the dispatch cost in preparation
on the jump and the sustained dash as well. Their totals are unchanged.

`test_x3_player_action_work` crosses the old facing with the dash
heading, both with the shield and without. Each of the eight
synthetic visits checks the branches and the measured work on
each side of $04:8241.

After [armor initialization](p02-x3-armor-reload.md), the eight
new anchors in `X3StageClockEvidenceTests` were short by 4,136
or 4,212. The unassisted Frost Shield pass now matches 365 of
398 CPU totals. Ten estimates change, including a leftward
request where command input requires a separate check. None
exceeds the measured budget. Device work, records and the 21
waits stay unchanged.
