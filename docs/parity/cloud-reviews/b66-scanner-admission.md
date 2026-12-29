# B66 · Centipede room admission in X2 stage 05

The scanner and the falling blocks start at different markers.
At [999a448e](https://github.com/sharivan/XSharp/tree/999a448e642383ac27becbd99b747a622864db12)
the active package path for the reticle produces one scanner.
The same controls find no prepared action for the earlier falling
block owner. Look for the missing action before adjusting the
reticle or adding individual block placements.

## Three different records

| Object | Type and ID | Original event and address | Position | Authored object |
|---|---|---|---|---|
| [Column owner](../native-code/x2/x2-pool-f59a-15.md) | 0, $15 | 59 at $29:E75D | (3960,400) | No row at this origin |
| [Scanner](../native-code/x2/x2-actor-3d.md) | 3, $3D | 78 at $29:E7E7 | (4240,1608) | Index 66, `original_object` |
| [Falling block](../native-code/x2/x2-actor-41.md) | 3, $41 | Runtime request at $03:EA34 | Chosen from the current camera and draw | No direct placement |

For the headerless USA image the corresponding file offsets are
`$14E75D`, `$14E7E7` and `$01EA34` in table order.
Both placed markers have subtype zero. Type 0 and type 3 have
different dispatch tables. A fake type 3 enemy with ID $15 would
select another controller. The owner must already be tracking the
alarm during the descent. Its marker Y does not set the height
of any falling block.

## Remove one row at a time

The [test](../../../tools/parity/test_x2_scanner_admission.py)
reads `05.xlevel` as shipped, with 119 native events, 111 authored
entities and native controllers enabled. The two negative controls
use independent memory streams. Each drops a single JSON array
entry without renumbering fields in the other records. The original
file is read only.

| Input to `LevelEntityLoader.Prepare` | Actions | Comparison with the original plan |
|---|---:|---|
| Complete stage | 115 | 50 actions with captured ID and position |
| Remove native record 59 | 115 | Identical ordered keys |
| Remove authored object 66 | 114 | Identical ordered keys after omitting the single $3D action |

For actions with captured ID and position the key includes both,
plus subtype. Other actions use the compiled method token.
Equality of these keys alone cannot exclude different data inside
another closure. The [native record loop](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp/Engine/IO/LevelEntityLoader.cs#L187-L299)
has no stage 05 type 0/$15 case. The [enemy module](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp.Enemies.X2/Module.cs#L14-L26)
registers $3D directly.

## Exercise the compiled factories

Run the nine Sandbox modules with the original slot option either
enabled or disabled. In each case switch native camera bounds,
player animation and dust together. Repeat all four cases with
and without mounting the test assembly through `PrepareRoomGraphics`.

- In all eight cases the live action for the reticle creates one
  `TargetingScanner`. A direct lookup for X2/$41/0 at (4240,1472)
  returns false and a null sprite. The child lookup is a capability
  check. The original game asks the owner to allocate children.
- With the three switches off, `CreateLevelControllers(X2,5)` returns
  an empty list. With the switches on it returns only
  `CameraBoundsController`, `PlayerAnimationController` and
  `PlayerWeaponController`. The test inventories these controllers
  before ticking any of them.
- The test checks the digest of `Objects/X2/TargetingScanner.bin`
  whenever the active loader can open it. Mounting an assembly and
  finding the bank are separate checks. Use the explicit bank flag
  below to distinguish a missing resource from a missing factory.

The eight configurations were run three times. The first build had no
scanner bank. The second carried the bank only in the enemy assembly,
with its digest checked against the reference
[resource target](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/build/StageEffectResources.targets#L1222).
The third also embeds the same bank in the test assembly. All 24
runs agree on actor and controller counts. The test checks the active
resource digest. It cannot distinguish two providers of the same
bytes by digest alone. These builds use the referenced revision.
The newer `ec8ed7b1` changes several loader files. Test it separately.

For the interaction after admission see [the order of the falling
blocks and scanner](b66-scanner-blocks.md).

These checks isolate the prepared actions, the module inventory and
one actor creation. They leave continuous engine scheduling, camera
activation, actual visible reticle and block drawing open.

## Reproduction

Run `python tools/parity/test_x2_scanner_admission.py` in the research
checkout. The public test checks the two index spaces and stage
SHA-256 `4d2c527cb54284e455d70d9362b759ff1c55204d82a5ed972502bf9a505c0926`.
For the compiled controls set `XSHARP_TEST_CLOCK_BUILD` to the
reference .NET 9 `XSharp.Tests/bin/Release/net9.0` directory including
dependencies, X2 modules and portable symbols. The reference Git
object is required. The [symbol checks](../../../tools/parity/managed_field_symbols.py)
cover the listed sources and linked Sandbox factory.

Set `XSHARP_TEST_SCANNER_BANK=1` to require the original bank in
every configuration or `0` for the private resource-omission control.
No display, audio device or recording is required.
