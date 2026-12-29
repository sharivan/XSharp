# Ostrich transfer and Crystal Hunter (B84–B86, B89)

## Last shaft visit and arena entry

`test_x2_bank01_rocket.py` runs the original boarding, shaft ascent and white-screen handoff. The background enable byte at $C1 changes from $13 to $11 during setup, returns to $13 at the end of the 33-update wait and reaches $17 on boarding. The vertical scroll at $BF remains unchanged during the countdown and falls by eight per ascent update, including the white interval. These writes alone cannot identify which tiles the original PPU actually presents. B84 remains open for the association between the background pages and the visible shaft through breakup.

The first arena visit is different from an ordinary palette trigger. At $01:CC88 the original invokes $01:8011 with Y=$6E. Its map list replaces 128 color words before selector two at $00:B1A8 replaces 32 words in rows one and six. Seeding both banks separately verifies the object colors remain untouched. A selector-only crossing leaves 70 wrong map colors after shaft set six and 80 after set seven, with the first set-six mismatch at entry 33.

The new transfer path reloads all eight map rows from the prepared destination snapshot, preserving the active tile selections and live object bank. It leaves ordinary sparse row changes alone. For both shaft palettes, `X2OstrichRocketTests` checks the last shaft visit, transfer, following fall and another ordinary crossing. An injected map animation survives the ordinary crossing and is cleared only on the room transfer. A live object color survives both operations. The 128 destination colors match the source and the fourth checkpoint for this stage. The original carries the player's horizontal screen offset into the arena. A 104-pixel offset becomes X=6088, Y=96 with left scroll 5984, vertical scroll zero and no retained vertical speed.

Keep B85 and B89 in testing. This comparison covers map colors and the X2 rocket handoff. The displayed BG2 tile pages, persistent overlays and complete first-visit and retry images still require measurement. It does not certify unrelated X1 or X3 room transitions.

The later [room admission checks](x2-ostrich-graphics-wait.md)
depend on both the decoder slot and pending transfer units. Five
previously early approaches now wait for release. The nine managed
controls complement 36 CPU combinations.

## Crystal Hunter

The isolated hit in `test_x2_bank08_ostrich_hop.py` takes the original recoil path. At turn 44 the source queues $20 and $21. At 45 the $24/04 follower takes the pre-move origin and the boss already moves. Previously the engine stayed still for one extra update. Landing at 62 starts the 65 grounded visits. Movement in the air does not consume them.

The hit timer and the frozen state have different lifetimes. The sampled body uses row four for the final hit-timer update at 103, returns to row six at 104, enters its flash on shatter at 127 and returns to the ordinary alternation. The follower outlives that shatter. Its own 96 visits end at 140. The original emits two $8E and three $8F fragments, drawing two random values only after each successful allocation. A full pool consumes none.

`X2OverdriveOstrichControlTests` checks both facings in the stage and rematch. `X2OverdriveIceTests` covers the separate follower, recycled fractions, frame selection and zero through six available small-object slots. Keep B86 in testing for the complete composited boss and rematch, including draw order and sound requests during an uninterrupted fight.
