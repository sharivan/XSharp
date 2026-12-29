# R26 / B174 · Where the Buffalo pilot enters

X3 USA · ENG-20261229-11

**The camera can admit a pilot directly.** Both camera paths copy
the row's own form before the first enemy pass. Neither needs a
previous vehicle. A separate path reuses an already occupied
vehicle slot after a break. Retiring the vehicle does not launch
a pilot.

## First field to compare

Run $00:DD75 for stage 02. Cross each row independently from the
left and right, then from above and below in separate trials.
At $00:DE87 the horizontal scan calls $00:DED3 once. At $00:DEC0
the vertical scan calls it ten times. In the [common reader](../native-code/x3/x3-proximity.md),
$00:DF5F and $00:DF65 copy source +3 and +4 into slot +$0A and
+$0B with an 8-bit accumulator and 16-bit indices. The low byte
is $23 in every case. The high byte is already determined before
$00:DCC0. Repeating the same edge leaves one live holder of the
marker in each of the 28 trials.

| Row | Bus | ROM offset | X,Y | Word at +$0A | Marker in $7E |
|---:|---|---|---|---|---|
| 81 | $3C:D76E | $1E576E | 4184,878 | $0223 | $FB97 |
| 82 | $3C:D776 | $1E5776 | 4232,798 | $0223 | $FB9C |
| 83 | $3C:D77E | $1E577E | 4456,910 | $0223 | $FBA1 |
| 84 | $3C:D786 | $1E5786 | 4736,686 | $0023 | $FBA6 |
| 85 | $3C:D78E | $1E578E | 4784,798 | $0223 | $FBAB |
| 88 | $3C:D7A5 | $1E57A5 | 4992,862 | $0223 | $FBBA |
| 91 | $3C:D7BC | $1E57BC | 5168,910 | $0023 | $FBC9 |

The rightward crossings also run the first enemy pass with X to
the left of the actor. Both forms start with 9 HP. At
[$07:DEAF](../native-code/x3/x3-actor-snow-rider.md) the direct
pilot selects $07:DEF9, secondary state $0A and descriptor $C1AA.
Horizontal speed is zero. Upward speed $0560 is stored, but +$2F
and +$3A are zero. Do not infer a jump from this stored word.
The mounted pair selects $07:DEC9, state 0, descriptor $C1A0
and signed velocity (−640,0) in 1/256 pixels per update.

## Same marker, different cause

After each rightward initialization, supply only the pending exit
state and reason. On break (4,0), $07:DFCA writes $80 at +$0B
for rows 84 and 91. The marker remains 1, coordinates and link
stay in the same slot and the next pass needs no allocation.
$07:DEB5 saves $80 in +$3A, then $07:DEB9 sets +$0B to two.
This pilot has state 6, +$2F=1 and velocity $0560, then $0520
on the next pass. Breaking a direct pilot or requesting retirement
(4,2) for any row reaches $02:D917 and clears occupancy and marker.

The four directions are supplied camera edges, not a claim that
all of them are reachable in a single bridge traversal. These
checks distinguish native admission and inheritance. They do not
identify which stage row the reported host reached or simulate
the hit preceding a break.

Run `python tools/parity/test_x3_snow_rider_admission.py` with
`XSHARP_TEST_ROM_X3` pointing to the pinned private image.
