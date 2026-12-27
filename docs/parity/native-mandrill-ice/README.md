# X1 Spark Mandrill leap and Shotgun Ice

On visit 550 the boss selects another leap. An ordinary or charged Shotgun Ice request in the same visit replaces that choice with freeze. A second ordinary shot can deal damage while the boss is still frozen. The first chance to freeze him again in this sequence is visit 654.

## Independent contacts

Each repeat starts from the original single-hit timeline. The table compares the last visit of each branch. HP excludes the high status bit. The receiver column is the row selected before decrementing the hit timer. The action pair is the final numeric action and substate in decimal.

| Case | Visit | Receiver | Native HP | Managed HP | Native action | Managed action | Different visits |
|---|---:|---:|---:|---:|---|---|---:|
| ice_ground_live | 654 | 10 | 29 | 29 | 6/0 | 6/0 | 49 / 225 |
| ice_air_live | 564 | 10 | 29 | 29 | 6/0 | 6/0 | 9 / 135 |
| ice_charged_live | 654 | 10 | 28 | 28 | 6/0 | 6/0 | 49 / 225 |
| ice_empty_live | 550 | 10 | 32 | 32 | 6/0 | 6/0 | 0 / 1 |
| ice_buster_live | 550 | 10 | 31 | 31 | 6/0 | 6/0 | 0 / 1 |
| ice_again609_live | 609 | 5 | 29 | 29 | 10/4 | 10/4 | 0 / 1 |
| ice_again610_live | 610 | 10 | 26 | 26 | 10/4 | 10/4 | 0 / 1 |
| ice_again653_live | 653 | 10 | 26 | 26 | 10/8 | 10/8 | 0 / 1 |
| ice_again654_live | 654 | 10 | 26 | 26 | 10/0 | 10/0 | 0 / 1 |
| ice_ground_fields | 654 | 10 | 29 | 29 | 6/0 | 6/0 | 0 / 225 |
| ice_air_fields | 564 | 10 | 29 | 29 | 6/0 | 6/0 | 0 / 135 |

## Native sequence

The stage 06 room and entrance run through visit 428. With seed word 3 before 429 the boss chooses the [leap](../native-code/x1/x1-shared-88a17d.md). Starting at X=7632 with fixed player X=7576, horizontal speed is −224 subpixels. The marker sets airborne on 450. The first step occurs on 451. The floor at (7583,963) ends flight on 506. The landing pose sets a 32-visit recovery on 518.

For ground, charged, empty and buster, the controlled player position is (7576,930). The real request helper at $81:93A8 receives A=0 and a supplied weapon, charge request and pose. Starting from $DC00, weapon $10 with request zero leaves $DB00 and creates ID $0E. Request four leaves $DA80 and creates $17. The two shots start at (7592,927). With only $C0FF the ordinary request has no whole energy point. No weapon activates. A buster in the same position deals one without canceling the choice.

The normal weapon loop $80:D3F3 and trail loop $80:D450 run before the regular actor. The draw at $88:A37D writes $06. The collision call at $88:9DA5 then detects the new shot, dealing three or four HP. $88:9E0D writes $0A and clears the substate. The hit timer ends the visit at 59. [Freeze](../native-code/x1/x1-shared-88a275.md) loads its separate 60-visit hold on 551. Thaw begins at 612 and releases 16 fragments on 624.

| Second request | Hit result in the original routine |
|---:|---|
| 609 | Old hit timer 1 selects row 5. HP stays at 29. The timer reaches zero. |
| 610 | Row 10 deals three. The active freeze keeps substate 4 and timer 1. |
| 653 | Three damage. Thaw recovery still owns action $0A, substate 8. |
| 654 | Three damage. The draw has replaced $0A with $06, so freeze starts over. |

For air, the player remains at the entry fixture's (7576,840). A primary on 459 moves from (7592,837) to (7600,837) for the hit on 460. Velocity clears on 461. Landing on 482 leaves 39 hold visits. Thaw and the burst occur at 522 and 534. A separate synthetic timer of zero before 462 confirms that even an expired hold cannot skip the floor check.

## Managed comparison

The .NET 9 fixture uses SparkMandrillControl.Advance, IMandrillFrame, MandrillAtlas, MandrillContact.Damage and MandrillContact.Resolve. It supplies the initial action, material function checked against the stage, the draw sample 3, 16 free effect slots, and the column at each measured contact. The host suppresses damage on receiver row 5. The managed player, weapon geometry, damage admission callback and effect allocator are outside the comparison. Timer and state agreement applies after these inputs.

On the 3f93d11e build, every recorded state and ordered contact count agrees. The live controller's second and third side Y samples still differ. The temporary descriptor at $88:A1BD is $CFB8. Using fields +5..9 gives the same center and extents as the managed collider, but an inset of eight at $86:CFC1. At the first step the side X is 7613. The original Y sequence is 923, 902, 944. The managed sequence is 923, 894, 952. The same two Y samples differ on 49 visits in each full leap and nine in the interrupted flight. The fields control changes only that inset and matches every sample. The stationary frozen fall never reads the inset.

## Replay limits

The native fixture holds camera and player position, gates damage to the player and supplies the request at its helper. It runs the first boss slot and the subsequent small-effect loop after launch. Rendering requests use fresh queues. It does not run player travel, charge accumulation or the full scene scheduler. These visits have no claimed conversion to video frames.

The two CSV files share the header of native.csv. Positions and speeds use 256 subpixels per pixel, with Y positive down and upward velocity positive up. Draw holds the action written before weapon contact, or −1 if absent. Each probe pair is an integer point. The samples column counts valid pairs. Single-row controls replay from 430 and retain only the selected endpoint. comparison.json includes the input schedule, field differences and source hashes.

Set XSHARP_TEST_ROM_X1 to the approved private image. The managed replay also needs .NET 9.

~~~sh
python -B tools/parity/native_mandrill_ice.py
python -B tools/parity/native_mandrill_ice.py --compare-managed
python -B -m unittest discover -s tools/parity -p 'test*mandrill*ice.py'
~~~
