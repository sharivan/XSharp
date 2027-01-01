# X3 Earth Commander breakup and release

The [detached ice hit](p02-x3-ice-commander-hit.md) leaves two
occupied records. The next projectile pass sees its owner dying.
$04:EBA5 then skips the receiver and draw services. The rotor takes
634 clocks outside the tick and lifetime check. The body requests
four pieces and one blast in $07:9B5E. Both records remain until the
next dispatch. The rotor releases in 554 clocks. The body release
takes 784 clocks with an event link or 636 without one.

A defeated rotor instead requests two pieces and one blast in
$04:EBD2 during the owner's first falling step. The old rotor still
occupies its slot. $04:D6E0 queues the positional cue before testing
the explosion slot. The CPU controls vary signed distance and pool
capacity, including a full pool. The ordinary shield's second hit
returns at $01:A871 after 438 clocks, without another movement,
visibility check or fragment request.

The first projection mistook a newly allocated, uninitialized body at
2863 for a defeated one because its health was also zero. The clock now
requires an initialized body. That visit is a regression control.
At 4376 the result is 226,910 CPU clocks, 6,775 device clocks and
11 records. All 11 new visits previously had no estimate. The 3,703
earlier estimates and 21 holds are unchanged. Of 5,481 ordinary visits
3,714 match on these measures and 1,767 remain unpriced, including
the actual rotor hits at 2043 and 4375.
