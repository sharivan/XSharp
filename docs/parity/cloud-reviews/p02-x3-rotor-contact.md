# X3 ordinary ice contacts the rotor

Two [breakup sequences](p02-x3-commander-breakup.md) now have
their preceding hit. At $04:EB95 the rotor restores its facing,
ticks the animation and checks its lifetime. The owner is still
active when $EBB0 starts the receiver scan. A lethal hit repeats
the pair at $04:D784. $EBB6 skips the draw window and the rotor
stays in routine 4, phase zero for the later fragment pass.

Both Earth Commander receivers now share the feedback calculation.
The rotor uses the smaller horizontal radius at $06:B9EA and its own
negative vertical offset. The isolated requests start with opposite
saved and current facing bits. The checks vary both axes across their
radii and include the three horizontal speed branches.

At 2043 the rotor takes 4,506 clocks outside the tick, range check,
scan and repeated pair. The visit now agrees on 200,370 CPU clocks,
7,908 device clocks and 12 records. At 4375 those figures are 4,418
for the rotor and 200,636, 6,566 and 11 for the entire visit. Both
previously lacked estimates. All 3,714 earlier matches and 21 holds
are unchanged. Of 5,481 ordinary visits 3,716 match all three measures
and 1,765 remain unpriced.
