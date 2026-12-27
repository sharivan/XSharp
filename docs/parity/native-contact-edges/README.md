# Inclusive rectangle boundaries in three original readers

Compare 13,920 pairs of supplied single rectangles. The [X1 stores](../native-x1-contact-boxes/README.md), [X2 stores](../native-x23-contact-boxes/x2.md) and [X3 stores](../native-x23-contact-boxes/x3.md) establish the descriptor addresses. The sweeps then inject each address directly. This second experiment cannot add a range, prove a spawn or certify the collision route for a particular actor.

## Differences from carry at return

The three count columns give mismatches for each method. Calls with the same positions are kept separate. Do not add their counts together. Each box appears with four combinations of bits 6 and 7 and eight directions.

| Game | Boxes | Comparisons per method | XSharp query | One pixel inside | Exact edge or corner | One pixel outside |
| --- | ---: | ---: | --- | ---: | ---: | ---: |
| X1 | 48 | 4,608 | `Entity.CheckTouching (BOX)` | 0 | 1,536 | 0 |
| X1 | 48 | 4,608 | `Entity.IntersectsHitboxes` | 0 | 1,536 | 0 |
| X1 | 48 | 4,608 | `IntersectsHitboxes, reversed` | 0 | 1,536 | 0 |
| X2 | 56 | 5,376 | `Entity.CheckTouching (BOX)` | 0 | 1,792 | 0 |
| X2 | 56 | 5,376 | `Entity.IntersectsHitboxes` | 0 | 1,792 | 0 |
| X2 | 56 | 5,376 | `IntersectsHitboxes, reversed` | 0 | 1,792 | 0 |
| X2 | 56 | 5,376 | `BusterControl.Intersects` | 0 | 0 | 0 |
| X3 | 41 | 3,936 | `Entity.CheckTouching (BOX)` | 0 | 1,312 | 0 |
| X3 | 41 | 3,936 | `Entity.IntersectsHitboxes` | 0 | 1,312 | 0 |
| X3 | 41 | 3,936 | `IntersectsHitboxes, reversed` | 0 | 1,312 | 0 |
| X3 | 41 | 3,936 | `BusterControl.Intersects` | 0 | 0 | 0 |

## Reproduction and scope

The CPU fixture enters with M8/X16 and supplies the peer through X. The current slot has base (256.75,256.25), and the standing peer has center shift (0,−1), half extents (6,14) and fractional coordinates (0.125,0.875). The descriptor's signed X offset follows bit 6. Only X3 mirrors the vertical shift with bit 7. In both fixtures centers are supplied after the documented orientation transform. This isolates comparison from actor-specific box construction.

| Game | Reader | DBR | Current D | Peer X | Peer descriptor |
| --- | --- | --- | --- | --- | --- |
| X1 | `84:9C0E` | `86` | `1628` | `0BA8` | `A552` |
| X2 | `08:D865` | `06` | `0D18` | `09D8` | `A153` |
| X3 | `04:CC5C` | `06` | `0D18` | `09D8` | `B404` |

For example, set the X1 receiver pointer to $CB29. Its center has no shift and its half extents are (8,8). With peer integer Y=257 and X=269,270,271 the CPU returns carry 1,1,0. At X=270 the horizontal depth is +1. This is a useful boundary for a route that reaches the same pointer pair.

The C# fixture supplies world boxes to a minimal Entity with one part. It calls the actual CheckTouching and IntersectsHitboxes methods, including the reversed query. The common path floors box origins and uses the default sides of Box.IsOverlaping. The X2 and X3 buster helpers use explicit inclusive extrema. No equivalent X1 helper is substituted. No damage, graphics, motion, room admission or frame scheduling is exercised. Verify the effective route and the convention used to construct each box before changing an engine-wide overlap rule.

## Files

In [native.csv](native.csv), columns after the case are zero-based row, SNES address as a decimal integer, orientation byte, center X, center Y and the carry mask. [managed.csv](managed.csv) has the same first five numeric fields and then masks for CheckTouching, IntersectsHitboxes, reversed IntersectsHitboxes and the game's buster helper (−1 for X1).

Bits 0..7 are one pixel inside, 8..15 exactly at the combined half extents, and 16..23 one pixel outside. Within each octet the order is left, right, up, down, upper left, upper right, lower left and lower right. The diagonal directions move both coordinates. The index of the first difference and its direction are recorded in [comparison.json](comparison.json).

Regenerate with the three pinned USA cartridges, Python 3.14 and .NET 9.

```sh
python -B tools/parity/native_contact_edges.py --compare-managed --write
python -B tools/parity/native_contact_edges.py
```
