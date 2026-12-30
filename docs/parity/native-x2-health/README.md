# B99 • X2 ordinary health refills and the first resumed pose

The first difference depends on what X is doing. In a plain walk, both
builds keep image 7 with two ticks during the wait. The first HP write
belongs to visit 4 after contact. XSharp at `999a448e` waits until visit 5.
With a visible Buster charge, the display timer already differs on visit 1.

The two useful HP from a small capsule hide a timing error. Both paths
resume on visit 10. Changing only the missing HP to one makes XSharp
resume a visit early. An eight-HP fill resumes six visits late.
Heart Tanks are outside this test.

## Contact is visit 0

| Useful HP | Native HP writes | Native release | First native motion | XSharp HP writes | First XSharp motion |
|---:|---|---:|---:|---|---:|
| 1 of 2 | 4 | 5 | 6 | 5 | 5 |
| 2 of 2 | 4, 8 | 9 | 10 | 5, 10 | 10 |
| 8 of 8 | 4, 8, 12, 16, 20, 24, 28, 32 | 33 | 34 | 5, 10, 15, 20, 25, 30, 35, 40 | 40 |

Each row uses capacity 16. The [X2 CPU test](../../../tools/parity/test_x2_health_stance.py)
settles the selector-2 slot at $1518 on a flat floor for 48 visits. The
small and large tests start X at integer (98,111) and (96,111)
respectively. They reach pickup range on the 17th Right visit, at X=118
or 116. Both reach the same walk image, time and script cursor. The
control removes the item immediately before that visit. Its next two
ordinary player advances match the two resumed positions, velocities and
script states in each row.

* $00:CE73 runs the player before the supported pickup. $01:D59A
  compares the low seven HP bits with capacity. With full HP and no
  owned tank, both sizes schedule removal without requesting a hold.
  Below capacity, [$01:D5EE](../native-code/x2/x2-sub-tanks.md)
  sets the seven actor and terrain locks $1F25..2B and leaves the
  player gate $1F24 clear. The drop keeps its draw bit on contact.
  It clears that bit on visit 1 and keeps its slot throughout recovery.
* [$08:DC64](../native-code/x2/x2-intro-door.md) saves action
  $09DA and step $09DB in $0A42 and $0A7E. It sets $0A46 and queues
  $98 in $0A7B. On visit 1, $08:9611 consumes that request and
  $08:A734 returns immediately. The pose, script pointer and remaining
  ticks survive. An existing pending action instead supplies the saved
  byte and resets the saved step to zero. A second request while active
  action $18 leaves the existing saved pair alone.
* $01:D62A decrements the four-visit timer. The due store at $01:D64D
  sets bit seven on the capped result. Either reaching capacity or
  spending the last unit selects item step 4. On the following visit
  the player still executes $08:A734 before $01:D65F clears the locks.
  The late terrain test $08:C314 runs again on this release visit.
* $08:DC9C queues the saved action and sets bit seven of $0A7D.
  The next player dispatch copies $0A7E to step $03 at $08:962B.
  The first two ordinary walk cells are image 7 with one tick, then
  image 8 with two. No reset of the X2 walking cycle is indicated.

## Adjacent X2 states

Each small pickup below starts from eight HP. Values are hexadecimal
action, step and raw image byte, with decimal remaining ticks.
The nine held visits use action $18, step zero and the contact image
and time. The last column is visit 10.

| Input at pickup | Contact action/step | Image and time | First free action/step | Image and time |
|---|---|---|---|---|
| None, standing | 00/02 | 80 × 80 | 00/02 | 80 × 79 |
| Right, starting | 02/02 | 51 × 6 | 02/02 | 51 × 5 |
| Right, walking | 04/02 | 07 × 2 | 04/02 | 07 × 1 |
| Right and Dash | 14/01 | B8 × 2 | 14/01 | B8 × 1 |
| Right and fresh Jump | 06/00 | 31 × 5 | 06/02 | 17 × 3 |
| None, falling | 08/02 | 1B × 1 | 08/02 | 9B × 4 |

The dash counter stays at 26 through release and becomes 25 on the
first free visit. The jump request already selected action 6 at contact.
Its initial step has yet to run. The fall entered with a single tick left,
so its next free visit selects the following raw image byte.

## Visible charge

A matched Right and Shot control reaches the pickup with charge count
47, phase 4, level 1, timer 2 and next selector 2. The count stays 47
through release and becomes 48 on visit 10. The player runs
[$08:BBD4 → $08:BE18](../native-code/x2/x2-shared-08be18.md)
before the $0A46 test at $08:BC04. The timer becomes 1 on visit 1.
The selector changes on visits 2, 4, 6 and 8. The charge-phase
dispatcher stays blocked until visit 10. XSharp's X2 freeze holds
the timer at 2 and the selector at 2 through visit 9. On visit 10
the native pair is (2,0) and the managed pair is (1,2). These checks
measure display state and requests. They do not compare rendered colors.

## XSharp and the cross-game controls

The [compiled control](../../../tools/parity/test_x2_health_managed.py)
runs 14 cases against the `999a448e` engine and tests. It clears the
fixture's armor, supplies a supported walk and runs eleven ordinary
moving visits through the matched contact pose. It invokes
`SmallHealthRecover.OnCollecting` or `BigHealthRecover.OnCollecting`
after that player visit. The no-item case continues immediately.
Subsequent visits call `HandleScreenEffects`, push input on held visits
and use the player fixture's `Tick` on free visits. The measured fields
include health, motion, walking presentation, charge state and the
actual freeze and player gates.

`Player.Heal` clamps the requested amount first. For X1-strict and X2,
`BaseEngine.StartHealthRecovering` calls `Freeze(4)`, which resets
`FreezingFrameCounter` to zero. `HandleScreenEffects` tests the limit
before incrementing. `HealthRecoveringStep` thus runs every fifth
visit and allows movement on the last award. X3 uses
`FreezeForUpdates` and holds the player on its separate release visit.
Its award and release times agree with the table's native columns.

The [item comparison](../../../tools/parity/test_x2_health_cadence.py)
runs 45 native cases. All three controllers give useful HP on each
fourth visit and clear the locks one visit after the last award. The
state transfer differs.

| Game | Item dispatch | Action transfer |
|---|---|---|
| X1 USA 1.0 | $82:E4CE | $84:9F85 writes action $18 directly. $84:9FAD writes the saved action back. The tested pairs retain their step. |
| X2 | $01:D58D | $08:DC9C requests step restoration for all five tested actions. |
| X3 | $01:D820 | $04:D130 requests step restoration for dash in this set. Neutral, walk, jump and fall re-enter at step zero. |

The separate X3 Catfish health review shows why this matters. Frost
Shield contact 4363 holds walking image 10 with one tick. On 4369
the original starts image 3 while the compiled player continues to 11.
The X2 walk control instead advances from its saved cursor.

## Reproduction and limits

From the repository root with the pinned USA images configured, run

```sh
python -B -m unittest discover -s tools/parity -p 'test_x2_health_*.py' -v
```

Set `XSHARP_TEST_CLOCK_BUILD` to the local directory containing the
corresponding XSharp and test assemblies and provide .NET 9 to include
the compiled cases. Without that directory the compiled control skips.

The X2 CPU pass uses mapped inputs, drains presentation queues and
executes the complete actor pass on synthetic terrain. The item-only
comparison supplies acceptance of the queued hold in X2 and X3.
It stops X1 at $84:9F97 and $84:9FB6 after the relevant writes.
The managed control starts at the collection callback and reads the
walking clock. It does not establish contact geometry, slot lifetime
or raster output in a full managed scene. No ordinary refill in the
available X2 recordings anchored the field report to a particular
stage or input sequence.
