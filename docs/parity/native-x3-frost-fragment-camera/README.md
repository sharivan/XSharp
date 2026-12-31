# P02 and P04 • The last Frost Shield piece and the camera

## Current controller check

The current comparison uses the unmodified damage result at 5032.
The extra contact at 5106 belongs to the changed-column CPU trial
only. The test compares the fragment slots against the recording
through 5515 with both camera arguments. Without dispatch during
recovery, the first different edge decision is at 782 for slot
$1858. At integer X 507, camera 573 places it at −66 and the older
570 at −63. The comparisons of the camera argument and the dispatch
gate remain independent. See the [recovery experiment](../native-x3-frost-freeze/README.md).

## Earlier investigation

The previous [charged run](../native-x3-frost-charged/README.md)
used the camera from the start of the player update for all effects.
This accounts for one extra visit of the last ice piece and one fewer
unit of charge at 5294. It is a limitation of that test host.
`X3WeaponFragment.UpdateAfterCamera` in
`XSharp/Engine/Entities/Effects/X3FrostFragment.cs` already asks for
the late pass in `999a448e`. `BaseEngine.AdvanceAfterCameraControllers`
runs that group after camera motion. The [damage column of the
detached child](../native-x3-detached-impact/README.md) remains a
separate difference in the engine.

## Reset the comparison at the same damage branch

The recording itself has no such piece at 5106. Keep the earlier
control that redirects the damage index at 5032, causing the small
health drop and extra ice. Start both [CPU windows](../../../tools/parity/test_x3_frost_fragment_camera.py)
from its state at 5105. The ordinary window must reproduce all
five resulting low-WRAM blocks exactly. The second substitutes the
old camera value for the **first** $02:D58F read at D=$18D8 and keeps
the actual camera in memory. The movie controller and scheduler wait
positions are identical in both windows.

The last $37 piece starts at (2031.75, 1280.9375). $02:FDC6 calls
$02:D58A before motion. With 16-bit A, eight-bit indices and carry set,
$02:D58F subtracts the camera X from the integer position. $02:D593
adds 64, then $02:D596 compares with 384 as an unsigned word.
The Y comparison uses 352 with the same bias.

| Input for the 5106 read | X relative to camera | A at CMP | Carry | Next action |
| --- | ---: | ---: | ---: | --- |
| 1711, after movement | 320 | 384 | 1 | $02:FDD2 decrements $0A82 to zero |
| 1714, before movement | 317 | 381 | 0 | $02:FDD9 integrates motion to X 2033.25 |

At 5107 the single-read control returns to camera X 1707. The
comparison gives 390 and the piece goes away. The old managed
profile still uses the preceding position at 5107, giving 386.
Both retire on this visit. The five RNG words agree across the CPU
experiment.

## Isolate the camera in the existing host

The [two profiles](../../../tools/parity/native_x3_frost_fragment_probe.py)
use the same startup, terrain, logical enemy metadata, slot reservations,
controller inputs, interruptions, patrol and outgoing arc controls as
the charged study. They have no later position inputs. Both observe
the firing pose around the player and actor passes. `fragment-old`
keeps the existing camera. `fragment-motion` temporarily uses the
player's completed integer X minus 128 for `X3FrostFragment` only.
Vertical camera position is fixed here. Test coordinates are relative
to (1280, 896). Restore the old camera after each activation. There is
no intervention in the weapon controller, damage or RNG.

| Observation | Old host camera | Completed movement | CPU with changed column | Recording |
| --- | ---: | ---: | ---: | ---: |
| Last counted piece disappears | 5107 | 5106 | 5106 | 5055 |
| Both weapon records gone | 5109 | 5108 | 5108 | 5057 |
| Charge restarts | 5110 | 5109 | 5109 | 5058 |
| Charge at 5294 | 183 | 184 | 184 | 201 |

Across all 5,503 observations the main outputs change only in the two
shield rows at 5107–5108 and the player data at 5108–5515. Actor
records, items, RNG, reserve readings and the separate firing observations
are unchanged **between profiles**. From the column change to 5515,
the completed-motion profile agrees with that CPU branch on all 484
actor occupancies, items, RNG words, player motion, shield counts,
HP, weapon energy, selection, charge and stored attacks. The separate
firing-timer projection still differs on 5294–5408.

### Earlier pieces remain an independent check

Skip repeated packets at suspended updates and retain the preceding
active pieces when the manual host freezes them. The tests apply
the pre-motion bounds to every initialized visit and verify the slot
number captured **before** retirement.

| Profile | Updates with piece callbacks | New | Surviving steps | Retirements | Observations with different physical slots |
| --- | ---: | ---: | ---: | ---: | ---: |
| Start of player update | 1310 | 76 | 4943 | 76 | 203 |
| End of player update | 1309 | 76 | 4940 | 76 | 202 |

There are 67 observations with a different count in either profile.
Including positions in the slot comparison gives 1,260 different
observations with the old camera and 1,252 after movement. The first
is 349. The CPU continues to move the four pieces on the first health
pickup while this host suspends their whole group. Slot counts first
differ at 351. The camera control does not address the health gate,
earlier fractions inherited from reused slots or frame presentation.

## Reproduction

Use the same private inputs as the charged run. From `tools/parity`
run

```sh
python -B -m unittest -v test_x3_frost_fragment_camera test_x3_catfish_managed_frost_camera
```

The CPU checks require `XSHARP_TEST_ROM_X3` and
`XSHARP_TEST_X3_CAPTURES`. The [managed comparison](../../../tools/parity/test_x3_catfish_managed_frost_camera.py)
also requires `XSHARP_TEST_X3_FROST_INITIAL_WRAM` and
`XSHARP_TEST_X3_EARTH_MANAGED` with the current .NET 9 assembly
directory and the logical metadata. No screen, device
timing or independent NMI phase is inferred here.
