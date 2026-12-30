# X2 opening riders and equipment (B197)

## Priority at both crossings

[The report](field-reports-2026-12-29.md#r50-x2-intro-rider-order-and-armor-after-the-jump-b197)
shows the green pilot crossing in front of the player. The discrepancy
was reproducible with the unmodified stage package and both draw passes.
The small object selected its queue in the first dispatch, after insertion
into the renderer. Both bikes still occupied the initial queue.

I replayed stage 00 from [the first READY](b160-x2-intro-first.md) with
the local X2 USA program. I set only the equipment field to all four parts
after READY. The object submission pass through `$00:D88C` emitted this
order at every overlapping sample. The first opaque pixel wins.

| First to last | Owner | Group |
| --- | --- | --- |
| Body | `$0B08` | 94 |
| Boots | `$0B28` | 95 |
| Arms | `$0AE8` | 93 |
| Helmet and pilot | `$09D8` | 24 |
| Player's bike | `$1838` | 34 |
| Green pilot and bike | `$1858` | 39 |

The painter draws these in reverse order. After the first dispatch
`RefreshObjectOrder` reinserts the object with its live `+$12` value.
The two bikes select `$04` and `$08`. Their spawn and dispatch order
is unchanged. The packaged test verifies real opaque overlap, the order
of the calls and the resulting index plane at X = 2012, 2060, 2108, 2156,
2540, 2588, 2636, 2684, 2732 and 2780.

## After the jump

The original armor slots survive the handoff. The following are logical
visits starting at zero after READY. Transfer stalls are outside this count.

| Visit | X, Y | Image | Observation |
| --- | --- | --- | --- |
| 528 | 3748, 658 | 23 | Jump starts and the chassis moves ahead |
| 532 | 3772, 639 | 24 | All four layers remain aligned |
| 536 | 3796, 624 | 25 | Same slots during the descent |
| 570 | 4016, 655 | 25 | Last airborne image |
| 571 | 4016, 655 | 0 | First standing image |
| 691–692 | 4016, 655 | 0 | Last call to `$08:A89D`, then ordinary control |

The former scene only requested armor for 104, 106 and 105. Reusing
the standard jump sheet alone lost seven opaque body pixels on image 24
and shifted the body by one row. The optional local resource generator
now prepares four equipment slots for 23, 24, 25 and 0 from the same
source as the [mounted equipment](b79-x2-ride-chaser-gear.md). The
ordinary player sheet serves mixed families and older resource sets.
The scene clock is visible to the existing player slot readers until
control returns. No extracted asset is in the commit.

## Repeatable checks

- `python tools/parity/test_x2_intro_composition.py` with
  `XSHARP_TEST_ROM_X2` checks the two passes, pose boundaries and
  all seven image digests. Each digest covers 16 loadouts in managed
  order and 64 by 80 pixels per loadout, including transparent space.
- `X2IntroStageCompositionTests` loads stage 00 at checkpoint zero,
  checks the seven durations and composes the actual render calls with
  all 16 loadouts. It also checks that the scene relinquishes the
  pilot clock and that all four layers still draw after release.
- `IntroBikeKeepsEquippedPartsThroughTheJumpAndReady` checks individual
  equipment selections. The mounted bank and the previous unarmored
  images keep their identities.

The comparison covers the indexed rider layers and the two bike crossings.
It does not establish a global priority rule for beams or background
effects. Mixed-family equipment has no native X2 counterpart. The checks
do not compare a final device framebuffer or certify a complete movie.
