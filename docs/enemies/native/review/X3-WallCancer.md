# X3 Wall Cancer

The existing x3/0e-wall-cancer packet identifies the US ROM revision B226F7EC59283B05C1E276E2F433893F45027CAC. Static review used the supplied local ROM and existing assembly sheet.

- $07:ACC1..ADCC initializes downward travel and gates decisions on the last tick of a crawl. $07:AEAE..AF1D and $07:AFF6..B02F step by 2, 2 and 4 pixels, probe 24 pixels ahead, check support 10 pixels toward the wall and reverse after six supported steps. Nonzero placements mirror the wall.
- $07:ADCD..AEAD alternates paired attacks after four ordinary steps. Only the wall-following pair and the charged pair request command 47. $07:AF1E..AFB9 and $06:BD65 supply the two emission positions. The held-charge path replaces a normal step decision with a 48-tick delay and can abort before the 90-tick charge stage.
- $13:D2AC..D589 ties waiting projectile 06 to the owner's attack stage. A detached projectile can survive its owner. Wall followers fade over 48 ticks. The first horizontal ricochet uses $06:D1C7 and $06:E18E, with the larger component on charged impacts. The pose loops follow selectors 0 through 8 at $3F:921D.
- The engine exposes held shot input but keeps the actual $0A2F charge counter internal. The adapter can diverge when charging is suppressed or retained. Horizontal terrain resolution, weapon reactions, drops and the standard explosion remain engine behavior. The native delayed death and debris helpers are outside this review.

With original slots enabled, $07:AF78 requests the downward follower first. The command at the end of the vertical attack runs even when both requests fail. $13:D33E tests the draw window before motion outside the fade phase. $13:D381 frees a retiring record on its next dispatch. X3EnemyVolleySlotTests checks zero, one and two free records, the cue, initial pose and owner loss.

The WallCancer cases in X3WallCancerReviewTests cover movement and animation boundaries, mirrored placement and the support limit, the two ordinary volleys, release, cancellation on owner loss, wall loss and fading, and early versus sustained charge. The shared sound test covers allocation failure. Ricochets and visual synchronization still need runtime comparison. No live parity claim.
