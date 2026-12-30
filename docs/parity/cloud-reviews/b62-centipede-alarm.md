# B62 and B63 · The red alarm at Magna Centipede

**The first red difference is recovery visit 19.** X2 writes red 14
after 17. The desktop actor in `ec8ed7b1` continues to 18. The native
value never exceeds 17. Keep the timing of the actor, the shared alarm
and the player contact tests independent of the display correction.

## One source, from detection to completion

The [test](../../../tools/parity/test_x2_centipede_alarm.py) enters
the successful detection branch of type 3 ID $55 at $29:99FF with
automatic selector $80, D=$0D18, DB=$06, 8-bit A and indices, decimal
mode clear and X's position below $1BC0. It runs the service at
$00:851E on all four requests without a hook. No player input,
contact geometry or audio playback is needed for this arithmetic.
The [actor listing](../native-code/x2/x2-actor-blecker-spotlight.md)
also covers sweep and contact.

| X2 USA bus | Headerless file | Effect |
| --- | --- | --- |
| $29:99FF | $1499FF | Increment $1F57, select phase 4, write $13 to $CA, zero $CB..$CD and set +$3A to $0F. |
| $29:9A6C | $149A6C | Compare X's 16-bit position to $1BC0 before advancing the local timer. Return to 8-bit A for the byte operations. |
| $29:9A80 | $149A80 | AND #$1F reduces A. CMP #$01 sets Z without changing A. |
| $29:9A84 | $149A84 | BNE jumps over the request **and** the full timer reload. |
| $29:9A8C | $149A8C | Load +$3A only after the request on visits 18, 50, 82 and 114. |
| $29:9A8E | $149A8E | SEC, SBC #$10. When N is set, EOR #$FF followed by INC A takes the magnitude. |
| $29:9A96 | $149A96 | Store the result in $CB. The last write in slot order wins. |
| $29:9A9B | $149A9B | On visit 129 timer $90 clears $1F57 and $CB and selects phase 2. |

For a nonterminal recovery let `t` be the incremented timer ($10 through
$8F). Set `u = t & 31`. The byte written to $CB is
`abs((u == 1 ? t : u) - 16)`. Red uses its low five bits.
The service reload matters even though the request itself is unrelated
to the color calculation.

| Visit | Timer | Operand of subtraction | $CB decimal | Red | Desktop red |
| ---: | --- | --- | ---: | ---: | ---: |
| 1 | $10 | $10 | 0 | 0 | 0 |
| 16 | $1F | $1F | 15 | 15 | 15 |
| 17 | $20 | $00 | 16 | 16 | 16 |
| 18 | $21 | $21 | 17 | 17 | 17 |
| 19 | $22 | $02 | 14 | 14 | 18 |
| 32 | $2F | $0F | 1 | 1 | 31 |
| 33 | $30 | $10 | 0 | 0 | 0 |
| 50 | $41 | $41 | 49 | 17 | 17 |
| 82 | $61 | $61 | 81 | 17 | 17 |
| 114 | $81 | $81 | 113 | 17 | 17 |
| 128 | $8F | $0F | 1 | 1 | 31 |

Each 32-visit period rises from 0 through 17 and then falls from 14
to 1. There are 14 mismatches per period, **56 of 128** across the
full recovery. Treating every operand as masked would also miss the
four peaks, which would fall to 15.

## Register writes and render gate

The [WRAM service](../native-code/x2/x2-service-7e2043.md) at
$7E:2104..212C comes from $08:8104..812C, offsets $040104..04012C.
The test executes that source with D=0, DB=0, 8-bit A and 16-bit
indices after each actor visit. $2131 gets $13. $2132 receives
`$CB OR $20`, $40, $80. Resolve the channel selects in order.
For example, at 82 the first byte $71 sets both red and green to 17.
The next byte clears green. The last clears blue. Each of the 128 final
colors has zero green and blue.

The affected sources are BG1, BG2 and OBJ palettes 4 through 7.
Preserve the other object palettes, including X, and the backdrop.
In the absence of a higher-priority effect, the desktop color pass is
active on exactly the same **124** visits under both curves. Visits
1, 33, 65 and 97 produce zero. The color mismatch alone therefore
cannot explain an increase in the number of passes.

The [level note in the reference revision](https://github.com/sharivan/XSharp/blob/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7/docs/levels/x2-centipede-alarm.md)
and `X2AlarmRoomPublishesFourRedRampsToTheMapPlanesAndUpperObjectBanks`
both assume an ascending ramp to 31. Revise those expectations together
with `BleckerSpotlight.OnThink`. The generic fixed-color operation can
continue taking the five-bit red value. Keep the distinction between
an absent writer, a zero write, and an active nonzero write.

## Repeat and limitations

From `tools/parity` run `python -m unittest test_x2_centipede_alarm`.
Set `XSHARP_TEST_ROM_X2` for the CPU and device writes. Select the
private .NET 9 assembly directories with `XSHARP_TEST_ACTOR_BUILD`
for `999a448e` and `XSHARP_TEST_DEC29_BUILD` for `ec8ed7b1`. Each
compiled check verifies its assembly symbols and X2/05 package and
advances the automatic source through detection and 129 recovery
visits. It compares each value and whether the world color pass is
selected. The contrary result at visit 19 is an expected discrepancy
in these pinned builds.

The reversed writer tests use three controlled slots. The checks do
not measure a live overlap of spotlights, rendered pixels, total frame
time, or the original Windows session that reported 56.11 ms. The X1
and X3 color controllers have different entry points. No rule for their
timers follows from this X2 actor.
