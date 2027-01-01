# X2 purple shot at the Moth holds

The native player weapon dispatcher submitted the expected core, satellites
and trails. The first incorrect pixels were in the core. On the shared
`Weapons.png` sheet its first two pictures use asymmetric pivots. A repeated
copy of the first picture precedes the distinct third one. The former
selection clipped four pixels, displaced the first two pivots and reused
the duplicate for the third picture.

The three corrected crops match all 502, 572 and 434 opaque pixels of
the native `$54` images `$02`, `$03` and `$04` at their component origins.
Only the shared X2 arm weapon art changes. Movement, collisions, draw
queues, task admission and the presentation clock keep their previous
rules.

In each player-bank configuration, the same-display RGB24 test was red
at Neons 485–491. The presented logical stage now matches at **all nine
displays 483–491** including the holds at 484 and 491. The test still
checks the hold decisions. At 485 the 325 different pixels are gone and
at 491 all 386 have cleared. At 492 two pixels still differ, at (255, 0)
and (255, 1), outside the shot.

| X2 route | Displays | With player banks before → after | Without player banks before → after |
| --- | ---: | ---: | ---: |
| Neons | 917 | 646 → 653 | 624 → 631 |
| Burner | 797 | 610 → 610 | 509 → 509 |
| Slope | 568 | 58 → 58 | 58 → 58 |

The two independent passes changed the same 31 image hashes at Neons
485–515. No previously exact display was lost. Burner, Slope and the
512-display Gator control retained every hash. Gator has no reference
video in this run. The sampled playback and camera states stayed equal
to their pre-change values. These are diagnostic comparisons of the
logical stage and do not certify a whole movie or a desktop backend.
