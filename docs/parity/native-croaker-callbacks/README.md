# X2 charged buster contact before the damage update

**An early overlap can survive the first visit with positive damage without a hit.**
The [CPU and historical XSharp controls](../native-croaker-hit/README.md) cover
two scenes, seven trials of 50 visits and a 65-position Retreat sweep.
This comparison keeps the same inputs and separates damage at the moment
of contact from `CanHit` at the end of the update.

## Measured source revisions

| Commit | Source files | Cases changed from 62966228 | With and without listeners |
| --- | ---: | ---: | --- |
| [62966228](62966228.json) | 3,396 | 0 | ordinary fixture only |
| [9f2202ec](9f2202ec.json) | 3,427 | 0 | same visit data, 213 events |
| [37ae8f91](37ae8f91.json) | 3,427 | 8 | same visit data, 246 events |
| [cd6a24c2](cd6a24c2.json) | 3,525 | 8 | ordinary fixture only |
| [3f93d11e](3f93d11e.json) | 3,525 | 8 | ordinary fixture only |

`9f2202ec` is the direct parent of `37ae8f91`. For each of these two builds
we also ran a second copy of each test with public listeners on the weapon.
Removing the six extra fields reproduces every ordinary row in the same build.
The last two revisions reproduce the later ordinary rows. Their callback
sequences were not measured. [Source identities and totals](summary.json)
identify the code and the fixture independently of the branch names.

## Retreat at X=640

With the body at (656,884), the CPU takes eight HP on visit 5.
The parent takes eight on 4, when Start reports 8 against 12 HP.
At `37ae8f91` the first callback sees zero damage. The following
two visits retain this pair even as the stored buster becomes active.

| Visit | Body event | Damage in event | HP in event | Damage after | CanHit after | HP after |
| ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 4 | start | 0 | 12 | 0 | 0 | 12 |
| 5 | continuing | 0 | 12 | 8 | 1 | 12 |
| 6 | continuing | 8 | 12 | 8 | 1 | 12 |

Ending contact on 17 leaves the body at 12 HP. The next request starts
with damage 5 on 35. The body keeps 7 HP and the child stays active
through 50. Disabling the body's touch check through 4 delays the first
zero-damage contact to 5. Through 5, the new contact on 6 takes eight.
That artificial gate changes when the pair first overlaps in the host.
It does not reproduce the cartridge timing.

### Changing only the muzzle position

An offset is muzzle X minus body X. These are the actual inclusive
intervals in the sweep. Positive indicates damage above zero in the
listener. CanHit and HP are sampled after the update.

| Build | Visit | Start at zero | Positive start | Positive continuation | CanHit | Lost HP by now |
| --- | ---: | --- | --- | --- | --- | --- |
| 9f2202ec | 4 | none | -20..22 | none | none | -20..22 |
| 9f2202ec | 5 | none | none | none | none | -20..22 |
| 9f2202ec | 6 | none | none | none | none | -20..22 |
| 37ae8f91 | 4 | -11..13 | none | none | none | none |
| 37ae8f91 | 5 | none | none | none | -24..20 | none |
| 37ae8f91 | 6 | none | -23..-12, 14..19 | -11..13 | -24, -11..13, 20 | -23..-12, 14..19 |

The CPU damages 45 of 65 positions by visit 5 (−24..20). The parent
damages 43 by 4. After the change 18 have lost HP by 6. The two
outer offsets −24 and 20 satisfy CanHit after 5 but have no start
through 6. The 25 central offsets have a continuing touch on 6.

At player X=624 (offset −16) a new positive start takes eight on 6.
The next shot defeats the body on 35. Its child gets a zero-damage
start on 36, an end on 37 and a fresh start with damage 5 on 38.
The CPU takes the child's three HP on 37 in this placement.

## Code path at 37ae8f91

- `BaseEngine.cs` lines 5114 and 5142 choose `ShootX2BasicCharge`.
- `Entity.OnFrame` raises Start or Touching before `OnThink`
  (`Entity.cs` lines 1079, 1089, 1113 and 1125).
- `Weapon.OnStartTouch` first invokes the base handler that raises the
  event. It then calls `Hit`, which requires positive damage
  (`Weapon.cs` lines 283–295). A continuous touch does not repeat
  this call.
- `X2StoredBuster.OnThink` steps the control after the initialization
  frame. `Sync` assigns damage from `CanDamage`. `OnHit` can also
  clear damage (`X2StoredBuster.cs` lines 87–128).

Observe the first eligible receiver pass and the second receiver
separately. Enabling arbitrary repeated hits during overlap has not
been tested. These controls cannot establish whole-room parity.

## Repeating the comparison

Run `python tools/parity/native_croaker_callbacks.py` to check the
archived measurements. Add `--write` to regenerate derived files.
Use `--compare-managed` with the .NET dependencies to run eight
ordinary and eight instrumented cases against this checkout.
An optional `--record FILE` saves the live result to a new file.
An unrecognized source set is reported separately.

[events.csv](events.csv) uses receiver 0 for the body and 1 for the
child. Events 1, 2 and 3 mean Start, Touching and End. Sample is
the visit except in the sweep, where it is the offset. Absence means
no event from the observed weapon for that receiver. [later.csv](later.csv)
uses the [ordinary observation fields](../native-croaker-hit/README.md)
with the case name first. The sweep stores the fields for visits 4–6
in order. Both data sets are measurements of the managed fixture.
