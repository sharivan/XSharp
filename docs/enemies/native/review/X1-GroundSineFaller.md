# X1 Ground Sine Faller

The supplied X1 object span at $81:D2CF matched the SHA-256 in
[the existing source receipt](../ground-sine-faller-source.json).

- At $81:D37A..D39F the descent animates and moves before comparing integer Y
  against camera top + 32. Pursuit requires a borrow and a 16-bit difference
  of at least $40. With camera top zero, post-move Y = -31 gives $003F and
  stays in descent. The former unsigned comparison entered pursuit early.
- At $81:D4F8..D52B both anchor distances use unsigned coordinate words.
  A player at -1 has coordinate $FFFF, so an anchor at 8 triggers escape.
  The former signed host calculation treated that distance as nine pixels.

X1GroundSineFallerReviewTests checks both cutoffs, ordinary entry, the 256
and 192 pixel anchor limits, and the following movement or setup update.
These are controller-level boundary cases. The host still supplies the
placement anchor. No paired runtime capture or emitter timing is verified.
