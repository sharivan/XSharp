# P04 • X3 stored shot, delayed release and the first accepted L edge

On Frost Shield **1205 still rejects a new L press**. The last
orbiter releases its slot later on the same visit. An injected fresh
press on 1206 works. The recorded L input spans 1198–1206, so the
next real edge is 1219. The CPU and `999a448e` controls agree on
that sequence.

## Two consecutive gates

The [ROM controls](../../../tools/parity/test_x3_arm_exit.py)
enter the standing first shot at $4A/00 with both stocks at two,
floor supplied, D=$09D8, DBR=$06, M=8 and X=8. The player stands
at (2249, 1167) with a fixed camera at (2121, 1024). Two inventory
entries are selectable. The controls run the [shoulder check](../native-code/x3/x3-shared-04afbf.md)
before the action dispatcher and the ordinary weapon sweep afterward.
The sample numbers align the visits with the recording. Slot residues
and charge processing outside the action are separate in this control.

| Visit | Before the weapon pass | End of visit |
|---:|---|---|
| 1120 | Enter $4A/02 and raise +$7E bit 0 | Image 82, one tick |
| 1121–1126 | $04:AFDE rejects on that bit | No live shot yet |
| 1127 | The bit still blocks a press. $04:9CD9 increments $0A0D | One core and three orbiters |
| 1128–1135 | $04:AFD5 rejects before the bit test | Count four |
| 1136 | $04:9477 clears the action bit. $04:A6F0 requests idle | Image 85, seven ticks, still four weapons |
| 1137 | Idle installs $3F:CEBD | Image zero, 80 ticks |
| 1175 | $04:AFD5 still sees four | Core retires, count three |
| 1203–1205 | Each pass sees a positive count | Remaining counts two, one, zero |
| 1206 | $04:AFEF can read an edge again | Holding L supplies no new edge |
| 1219, 1255 | The [descending scan](../native-code/x3/x3-hyper-charge.md) accepts L | Selection $10, then $0E |

The [arm script](../native-code/x3/x3-shared-04a873.md) leaves
$1F44 at $60 after the shot. It stays there through both accepted
changes. The active gate is $0A0D. The [three children](../native-code/x3/x3-pool-f7a8-1d.md)
each increment it at $01:C26B. The core subtracts one at $01:C248.
Each orbiter entering routine ten initializes a 30-visit countdown
and writes the end marker to its history on the next visit.
$01:C3B0 starts decrementing **one visit later**. $01:C3B4 releases
the count when the timer reaches zero.

| Variant | Routine ten | Initialize | First decrement | Release |
|---:|---:|---:|---:|---:|
| 2 | 1172 | 1173 | 1174 | 1203 |
| 1 | 1173 | 1174 | 1175 | 1204 |
| 3 | 1174 | 1175 | 1176 | 1205 |

This explains why L at 1177 and 1198 fails after the core has gone.
The earlier recorded edge at 1153 sees all four parts.

## Managed comparison

The [optional test](../../../tools/parity/test_x3_catfish_managed_arm_exit.py)
uses `ChargeSwitchPlayer` with the X3 arm, two selectable stand-ins
and single-family switching. It restores the previous player charge
and three retained fields of each vacant weapon slot, the X and Y
fractions and contact byte. It sets the viewport to 256×224, translates
the player and camera together and supplies a flat floor. The original
slots, player input, `X3ArmOrbWeapon`, `X3ArmOrbTrail` and selection
methods run in order. No future projectile positions, retirements or
shoulder decisions are supplied.

Across 155 visits, 1120–1274, the following agree with the recording.

* All eight player charge and stock fields, the slot count before and
  after the weapon pass as a blocking condition and the two changes of
  selection. The fixture uses the order of two dummy chargeable weapons
  to compare with the two available descending selections.
* All 279 live weapon records, including the 48 core positions and
  231 orbiter positions. The check includes subpixels, variant, routine,
  state, substate and retained contact.
* All 297 reader positions and subtype/owner pairs, including 15
  uninitialized positions at the absolute sentinel. Of these 297
  records, 276 are submitted. The fixture's 512×512 viewport would
  submit six more at 1174–1177. The wider control preserves the
  positions and weapon lifetimes.

As in the [arm comparison](../native-x3-catfish-managed-arm/README.md),
the last active cell agrees at 1135. On 1136 the native slot retains
85/7 through idle setup. `TryGetNativeArmorPose` returns false,
`NativeArmGunImage` is empty and `CurrentAnimationName` is `Stand`.
This locates the first difference in the queried pose. The following
weapon and inventory results remain aligned. These controls use
blank logical sequences, omit damage contacts and do not establish
a displayed image or a complete stage run.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image for the CPU check.
For the optional managed check, set `XSHARP_TEST_X3_CAPTURES` to
the private scene directory and `XSHARP_TEST_X3_WALL_MANAGED` to
a trusted local .NET 9 test build of `999a448e`.

```sh
cd tools/parity
python3 -B -m unittest test_x3_arm_exit test_x3_catfish_managed_arm_exit
```
