# Reverse engineering coverage

## Reproducible evidence inventory, 2026-12-22

Run `python -B tools/parity/audit_research_symbols.py --studio ../HunterBaseStudio`
with the headerless USA images specified by `XSHARP_TEST_ROM_X1`,
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3`. The audit checks image
revisions and every selected byte range. It folds LoROM mirrors and counts
overlapping file offsets once per game. Results include code and data.

| Game | Studio symbol entries | With range digest | XSharp spans | Unique bytes in union | Image bytes | Image share |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 1,075 | 1,064 | 558 | 114,920 | 1,572,864 | 7.306% |
| X2 | 1,280 | 1,208 | 573 | 102,115 | 1,572,864 | 6.492% |
| X3 | 1,113 | 1,113 | 300 | 89,242 | 2,097,152 | 4.255% |
| Total | 3,468 | 3,385 | 1,431 | 306,277 | 5,242,880 | 5.842% |

The earlier 222,378-byte result used a smaller set of receipt formats.
Reading previously recorded data accounts for 63,338 additional unique bytes.
After overlap removal the Buffalo turbine catalog adds 655 unique bytes
and the Victoroid review adds 1,502 more across 24 new symbols, including
320 bytes for the contact damage and impact paths. The Tombort review
adds 1,492 unique bytes across 34 additional symbols and two XSharp spans.
The Notor Banger review adds 742 unique bytes across 15 new symbols.
Hotareeca adds 1,878 unique bytes across 24 symbols and two XSharp spans,
including the common room defeat and palette task timing.
Meta Capsule adds 18 symbols for the mount, weapon responses, debris
and spark behavior. Only 89 bytes fall outside previously recorded ranges.
Hangerter and the suspended Chimera add 617 unique bytes across 21 symbols,
including the linked spawn and the separate vehicle unlock routine.
The shared Ice and Iwan De Voux review adds 11 symbols and 346 unique bytes
for contacts, effects and drops. Following the effect dispatch and the
first landing through the shared terrain routines adds another 13 symbols
and 311 unique bytes. The Mine Tortoise review adds 27 Studio symbols
and two XSharp spans for a combined increase of 1,544 unique bytes,
including the mine damage row and the surface effect dispatch.
Reviewing the shared bubble motion, allocation, retirement, and splash
sound queue adds a further eight symbols and 180 unique bytes.
Mud Pourer adds 24 symbols and 755 unique bytes covering the body, contact,
floor probes, drops, puddle and animation scripts.
The Wild Tank shell review adds 19 symbols and 1,336 unique bytes for the
shared two-axis collision dispatch, material tables and slope handlers.
Drimole-W adds 10 symbols and 168 unique bytes covering patrol probes,
contact order, fragments, wall effects and drop selection.
Tracing the two drilling effects through their dispatch entries, motion,
frame clock and RNG adds 10 symbols and another 100 unique bytes.
The level binding, graphics descriptor, frame pointers and two effect
part lists add five symbols and 103 unique bytes.
Ganseki Mine adds 31 symbols and 1,263 unique bytes including the terrain
response, shake clocks, smoke dispatch, receiver and replacement paths.
The Ganseki Carrier cargo, exhaust, defeat and replacement review adds
28 symbols and another 981 unique bytes. Four stage resource records for
the carrier and mine atlas checks add four symbols and 24 unique bytes.
The Tunnel Rhino hanging rocks add 21 symbols and 1,666 unique bytes
for the receiver, projectile, animation, parts and foreground patches.
The independent rolling rocks add 25 symbols and 1,432 unique bytes
covering activation, motion, terrain patches, chips and shattering.
Hell Crusher adds 38 symbols and 3,377 unique bytes covering entry, movement,
attached parts, drill projectiles, animation scripts and weapon reactions.

The Studio input covers top-level `symbols` arrays in the three games'
Research JSON directories. Only entries with SHA-256 contribute bytes.
Tracked XSharp documentation contributes `spans`, `sourceSpans`, `source`,
`tables` and hashed `controlEntry` ranges at the root or inside individual
`games` and `entries` records. Each block identifies its ROM revision, with
explicit game overrides on comparison rows. The audit verifies encoded bytes,
lengths and hashes when present. SPC addresses must trace to an unambiguous
upload in the same receipt. Only the selected bytes count toward coverage.
Other revision rows, prose, inline tests, source packets in other formats,
and unstructured findings are outside this measurement. The ordinary
[actor index](enemies/native/review/index.md) separately lists 32 X1, 34 X2
and 34 X3 reviews. A review can be partial.

The percentages describe only these reproducible byte references. A range
may include unused data and unreviewed branches. Equally, code understood
through other evidence may be absent. The [whole-movie registry](parity/verified-movies.json)
is still empty. No percentage of all understood behavior is inferred.

## Historical assessment, 2026-12-12

There is no audited percentage of understood original-game logic for X1,
X2 or X3 in XSharp or in the union of the public projects surveyed here.
Records preserved from prior sessions are included through the current
checkout. Conversations not preserved here were not comprehensively searched.

The current checkout has 176 JSON paths matching docs/**/*source*.json.
This is a filename inventory, not a count of unique reviewed routines.
The regression inventory records 99 historical validation receipts:
42 mapped-partial, 54 pending, 3 review-stale. None of these proportions is
a percentage of the ROM or of game behavior. See
[the inventory](development/regression-inventory.json).
The native event inventory records 105 type2 roots and 1619 placements
across 41 maps. It explicitly leaves semantic review pending.

## Public structural metric

The pinned DiztinGUIsh import records classified ROM bytes as X1 95.14%,
X2 4.62%, X3 7.60%. It identifies 85569, 32462 and 70916 instructions,
respectively, with 9374, 1 and 1 nonempty labels. This describes the
pinned revision b60813ef4785a2f87b1f601e4f8a2be0ee38d9a4, not a live
measurement of the union of every project. Classification includes data.
X1 includes 744 code labels and 3984 RAM labels. Recorded CPU modes and
instruction boundaries do not establish semantic correctness.

Source checked on 2026-12-12:
https://github.com/mstan/MegaManXSNESRecomp/blob/main/symbols/README.md

The X2/X3 ports use the same upstream metadata; their counts cannot be
added as independent discoveries. Static recompilation can use interpreter
fallback, so a working executable does not imply complete understanding.
The X3 coverage survey explicitly limits stage-loader observations.
https://github.com/mstan/MegaManX2Recomp
https://github.com/mstan/MegamanX3SNESRecomp
https://github.com/mstan/MegamanX3SNESRecomp/blob/master/docs/COVERAGE_2026-10-18.md

Additional surveyed public work:
https://github.com/bogaa/dizProjects
https://github.com/MarkAlarm/MMX1-Disassembly
https://github.com/FredYeye/Mega-Man-X-Disassembly
https://github.com/justin3009/MMX3-ZeroProject

FredYeye describes the X1 project as incomplete and excludes sound code/data
and other data. Zero Project supplies substantial X3 modification sources,
but no percentage denominator comparable to the DIZ classification metric.
This survey does not claim exhaustive discovery of every public project.

A meaningful semantic percentage requires revision-specific unique code/data
ranges, deduplicated source provenance, a complete denominator, and distinct
statuses for identified, understood, implemented and behaviorally verified.
This assessment does not assign invented global percentages.
