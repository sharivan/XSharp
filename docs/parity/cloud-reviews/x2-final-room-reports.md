# X2 final rooms and the stage 05 variant

The sandbox uses Central Computer terrain with the final route selected.
These checks cover the two outcomes of the recovery quest. They exercise
room visits and the sound mixer with a silent output. They do not certify
a full movie or an audio device.

## Opening and recovery

The boss assembly needs the fortress dialogue and the final-room bank
even when the optional object package is absent. In that configuration
the previous build skipped the speech and left the projection in combat.
In the unlimited pool an absent scene slot sorted ahead of every occupied
record. The HUD now keeps its later position in that mode.

In the standalone opening in `X2FinalRouteTests`, message $31 is present
at 384. At 480 the panel has 175 ink pixels. Busy clears at 695, withdrawal
starts at 696 and the projection is gone by 735, before the duel music at
797 and the active battle at 921. In the recovered route the withdrawal
starts at 1321 and finishes by 1360.

The calls at $29:BC9E, $29:C10D and $2A:E06E select effect overlay $63.
$00:849D is a bank request. Only effect commands in its range use that
bank. $2A:E744, $2A:E7C3 and $2A:E819 add four to the object attributes
for the shots, selecting palette seven in place of five. The ordinary
pellet uses command $04. The two other shot commands are $75 and $76.

The room requests $5B after the duel at $29:C537. Its sustained playback
owns the music channel until the next request, including while the recovery
message is open. In the tested defeat route the hit is at 922 and message
$34 is open at 1152. The request at $29:C31C precedes the first floor
change by twelve visits on both routes. The recorded commands are $2B
at stage entry, $21 for the upper encounter, $19 before the opening,
$2D for Neo Sigma and $2E for the virus. The handoff stops the loop even
if the next track is missing. Cleanup checks the current source first.

## Virus

$2A:D5B6 runs two independent clocks while sweeping. The column command
$77 repeats every nine visits. The floor operation at $08:E0F0 sends
$23 and attempts a small explosion every eight visits, starting on the
first move. Its center is 16 pixels ahead of the beam, at the arena
floor. The 105-visit sweep produces twelve laser requests and fourteen
floor attempts. Missing columns skip the floor effect. A full effect
pool still receives the sound request.

At $2A:D65F, $0A12 is the entire word of newly pressed buttons. A held
button counts once, simultaneous edges also count once. The release
requires thirty nonzero visits. During the hold the head follows X
and repeats contact damage after each immunity interval. The managed
test checks 197 visits, one sustained press and 29 pairs of simultaneous
edges. The teleport cues $73 and $74 come from overlay $63, as do the
defeat cues, including four $7B calls and the final $7C.

The CPU checks in `tools/parity/test_x2_bank29_reunion.py` and
`tools/parity/test_x2_bank2a_virus_combat.py` cover the original
controller branches. The packaged tests check the logical channel,
actor order, floor and encounter state. Cue routing does not establish
the perceived timbre or loudness of a local installation.
