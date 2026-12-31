# P04 · Crablaster in Tornado Fang

The [original partial control](../native-x3-catfish-crablaster/README.md)
begins at 1341. The [longer control](../native-x3-catfish-drill-full/README.md)
advances from state zero through 2035. Both tests retained the historical
difference in action at 1538 and overwrote that field in their expected
actor. With `ef76ed71b` already in the integration, both failed because
the managed action was zero too.

The recorded US X3 body at `$0E18` and the Release host now compare
directly on every initialized body and child in both controls.

| Sample | Health | Action | Pending death |
| --- | ---: | ---: | --- |
| 1537 | 2 | 6 | No |
| 1538 | 0 | 0 | Yes |
| 1539 | Slot free | | |

On the lethal update, WRAM holds `$80` at +27 and routine 4 at +01.
The next update frees the slot. The controls check the entire sequence,
including the phase before the hit. The longer run covers 526 initialized
bodies and 543 children, with the original external reservations and
vacant-slot fractions.

All four `test_x3_catfish_managed_crablaster` tests and the two receiver
tests in `test_x3_catfish_managed_fang_full` pass. The separate player
and weapon check remains open. Its historical firing timer difference
starts at 784 (15 in XSharp, 16 in WRAM). The current build also diverges
at 869 with drill image 14 versus 15 and contact count 3 versus 4.
The original control first recorded these two fields diverging at 1046.
No new exception has been added to its expected values.
