# X2 Croaker Hopper and automatic buster hits

**One shot can defeat the body and the mounted companion in the same enemy pass.**
This needs a lethal first receiver, a visible companion and a second overlap.
With the same two firing requests, the hidden companion falls until it touches terrain.

## Timing

Visit 0 initializes the body. The [stage 02 weather test](../native-croaker-weather/README.md)
provides the controller and placements. FireOnly starts at (432,948) on logic count 0.
Retreat uses (656,884) on count 20 after the switch receives the earlier shot.
The [retreat path](../native-croaker-retreat/README.md) changes scene before visit 2.
The CPU stages a right-facing player at (bodyX + dx, bodyY + 1) on visit 4.
It requests a full shot on 4 and a semi-charged shot on 35. Both use $08:B711.
The initial muzzle is (bodyX + dx + 16, bodyY − 2). Damage, receiver HP, links,
shot state and priority all come from the cartridge.

The last three columns show CPU / managed visit numbers. A gate value suspends only
the host body's CheckTouchingEntities from visit 4 through the indicated visit,
inclusive. Early selects host player physics before actors. Both controls reuse
their respective unmodified CPU reference. Last child counts active phase 2 on CPU
and an alive child with no removal pending in the host.

| Scene | dx | Gate through | Early | Body loses HP | Child loses HP | Last child |
| --- | ---: | ---: | ---: | --- | --- | --- |
| FireOnly | -16 | — | 0 | 5, 35 / 4, 35 | none / 36 | 44 / 35 |
| Retreat | -16 | — | 0 | 5, 35 / 4, 35 | 35 / 36 | 34 / 35 |
| Retreat | -32 | — | 0 | 5, 35 / 4, 35 | 37 / 36 | 36 / 35 |
| Retreat | -16 | 4 | 0 | 5, 35 / 5, 35 | 35 / 36 | 34 / 35 |
| Retreat | -16 | 5 | 0 | 5, 35 / 6, 35 | 35 / 36 | 34 / 35 |
| Retreat | -16 | — | 1 | 5, 35 / 4, 35 | 35 / 36 | 34 / 35 |
| Retreat | -32 | — | 1 | 5, 35 / 4, 35 | 37 / 36 | 36 / 35 |

The [shared receiver](../native-code/x2/x2-actor-croaker-hopper.md) uses response
row 2 for the owner and 3 for the child. The full shot selects column 3 but
cannot hit on its first visit. The slot still holds an old descriptor in the
Retreat case. On 5 the body loses eight HP and the shot enters phase 8.
Only the semi-charged shot on 35 takes the four remaining HP. Its phase becomes
6 and +$30 stays clear. $07:A6EB posts command 4 to the mounted companion and
the child advances downward by 1/4 pixel before checking the same weapon slot.

- At dx −16 the exposed companion loses its three HP on 35. At dx −32 it
  clears the first test and loses them on 37, after the slot returns to phase 2.
- In FireOnly the companion retains +$3C=1 after release, skips its own weapon
  pass and still has three HP on terrain retirement at 45. The slot clears on 47.
- A normal second shot leaves the body at one HP, entering the nonlethal branch
  without a drop roll or a release. With the semi-charged request at a controlled
  center of (656,884), the body accepts X offsets −17..19 and Y offsets −33..15.
  The second hit needs −15..15 and −18..8 respectively, varying one axis at a time.

## Full charge at the muzzle

Each offset is muzzle X minus body X. This sweep covers all 65 integer offsets
from −32 through 32 with Retreat and the standard scheduler choice. Ranges are
inclusive. Damaged means body HP below 12 **by the end** of that visit. Touch and
CanHit sample the live weapon after the pass. A successful hit can consume its
damage before this sample. Neither diagnostic proves a callback occurred.

| Visit | CPU damaged | Managed damaged | Managed touch | Managed CanHit |
| ---: | --- | --- | --- | --- |
| 4 | none | -20..22 | -20..22 | none |
| 5 | -24..20 | -20..22 | -20..22 | none |
| 6 | -24..20 | -20..22 | -20..22 | none |

## What to replay

The fixture starts the two X2 enemies through the content loader and invokes
ShootCharged, ShootSemiCharged and AdvanceEntityControllers. It leaves automatic
touch enabled except in the two gate controls. No direct Hit call occurs.
Compare the first OnStartTouch against Weapon.Hit, the damage published by
OnThink and the persistence of a touch across visits. Also check whether the
companion receives a contact in the very pass that detaches it.
The fixture supplies the scene choice and a local floor. Early updates can move
the player, while the requested muzzle remains fixed. Neither route models
a pad recording, a full room traversal, rendering or audio.

Each [managed record](managed.csv) has the case key followed by
visit, bodyHP, childHP, bodyLive, childLive, childGate, childY256, shotX, shotY, damage, canHit, touching, storedRoutine, ownerX, ownerY. Child Y uses 1/256 pixel. Dimensions use pixels
otherwise. Missing coordinates and damage use −1. Stored routine is −1 for a
missing weapon or an implementation outside X2StoredBuster. The child gate
records the CPU collision call or the managed eligibility flag. The final 65 rows
contain the muzzle offset followed by the same fields without visit, repeated
for 4, 5 and 6. Run `python -B tools/parity/native_croaker_hit.py` with the
pinned X2 USA image. Add `--compare-managed` for a fresh comparison against
the recorded engine inputs. Use a separate replay receipt for another revision.
