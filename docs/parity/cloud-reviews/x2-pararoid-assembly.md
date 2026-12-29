# X2 Pararoid S-38 arena and assembly

This follow-up covers B94–B98 in the [field queue](field-reports-2026-12-27.md). The observations below use the X2 USA CPU routines and isolated engine tests. A visit means one update of the actor in question. The setup ordinals describe the tests only.

## B94, central tube

At the end of the crack sequence, $01:C87A requests map edit 4 through $2A:A800. In the first deployment the edit writes eight cells through $2A:A8C4 before seven glass fragment attempts through $2A:D034. The terrain probe keeps both neighboring maps at 257. The new cells survive player release. Previously the first cell was still 243 where the original had 23.

The actor resolves the whole two-row rectangle relative to the opening, checks that all eight maps still describe the intact tube and applies the edit to the foreground layout. A replacement arena with different glass and a damaged or missing cell leave the entire rectangle alone. The second deployment bypasses this opening.

## B95 and B97, assembly and receivers

The missing upper guard and feet have independent animation and contact. The table gives offsets when facing left. Horizontal offsets change sign on a turn.

| Component | Position source | Shot response |
| --- | --- | --- |
| $15/00 upper guard | Previous integer sample | Reflect at (−5, −28), half size (16, 8) |
| $15/02 and $15/04 sides | Previous integer sample | Visual components |
| $15/06 and $15/08 arms | Two samples behind | Ignore the isolated weapon contacts tested |
| $15/0A feet | Current chassis integer position | Reflect at (5, 25), half size (9, 14) |
| $14/04 center | Current chassis | 30 HP, damage 3 and 10 in the two tested columns |

$06:C3FD and $06:C41B define the two deflectors. The CPU test isolates five receivers in both directions against columns 0 and 2 and checks the projectile state, $08:D79A, $08:DB7D and receiver health after each dispatch. The managed tests check the separate actors, contact boxes, reflection flags, history and delayed foot animation. Full weapon arbitration over overlapping contacts still needs an integrated run.

## B96, disassembly

A lethal hit latches a release request. The chassis accepts it after the current action reaches its gate at $04:85D6. In the table, turn zero is a lethal hit on the first update after action selection. G denotes acceptance. The former fixed countdown of 225 visits could not reproduce these three paths.

| Opener | G | Integer X, Y at acceptance | Free body |
| --- | ---: | ---: | ---: |
| Wait | 1 | 3024, 406 + 128/256 | 132 |
| Short jump | 122 | 3001, 406 + 160/256 | 253 |
| Long jump | 138 | 2914, 406 + 232/256 | 269 |

The historical comparison with the fixed countdown remains a record of the earlier engine. The new motion tests check all three acceptances on the original terrain. The live actor test follows the Wait case through body release.

* The arm pair falls at G + 1 unless a previous reaction already released it. The long-jump control releases the arms at G − 65. The sides fall at G + 60 and the upper guard at G + 90.
* Each falling part accelerates down by 64/256 pixels per visit. The wide retirement window at $08:D813 and the narrower submission window at $08:D859 differ. Even logic ticks submit the flashing parts while they remain within view.
* At G + 90 the feet enter state 12. They and the center keep following the descending chassis. Sampling their previous combat history instead left the feet twenty pixels behind at separation.
* From G + 91 through G + 258 the chassis moves down by 128/256 pixels per visit. $04:89BC signals at G + 130. The prior actor slot reads the signal at $01:C918 on G + 131. The live center and feet still accompany the chassis after the parasite separates. The CPU checks the retirement of the two headers through G + 259.

## B98, final defeat

The final body was hidden across the entire blast sequence. $01:C347 submits its pose on even logic ticks until the last visit. The 180th visit restores the camera bounds and handles the item draw. Controls cover both starting parities and available and full effect pools. The tests keep sound output disabled.

## Verification and limits

With the authorized X2 USA image selected locally, run the Python tests under `tools/parity` in `test_x2_bank01_handoffs.py` (opening), `test_x2_pararoid_breakup.py` (receivers and drops) and `test_x2_bank01_actors.py` (defeat). The managed cases are in `X2PararoidS38SmokeTests.cs`, `X2PararoidS38ReviewTests.cs`, `PararoidS38ComponentTests.cs` and `PararoidS38JunkMotionTests.cs`.

The local checks do not certify a movie. The Windows level smoke route, the auxiliary $14/06 and $15/0C effects, contested allocation, all attack combinations and the rendered order of every piece across both deployments still need full-scene checks.
