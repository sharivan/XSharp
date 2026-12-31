# P02 and P04 • The rotor, its two arcs and the next health drop

## Current controller check

The current receiver admits the rotor through its own `CanHit`
test. Overriding that decision and applying the former correction
give the same observed result as leaving both alone. The test also
checks the original receiver order and its lower surviving slot,
the subsequent cleanup, death and item order. The alternate CPU
response and the reversed scan center remain negative controls.

## Earlier investigation

At Frost Shield 2972 the rotor intersects the charged parent in
both comparisons. The [earlier CPU study](../native-x3-catfish-shield-contact/README.md)
shows why the order matters. This experiment separates incoming
weapon eligibility, damage, late response and arc geometry in the
`999a448e` assemblies. It also tests what happens if a **successful**
rotor hit is followed by a zero late response.

## The two pass decisions

The incoming receiver is $1318, enemy $03 with 12 HP. The dry
parent at $10D8 has weapon ID $16 and phase 4. At 2971 the two
trials have the same positions. The CPU keeps parent routine 6
and the managed control has 2, as in the earlier comparison.

The managed host checks a submitted, active Earth Commander receiver
that owns the weapon collision pass. It observes intersection before
and after that receiver's visit. The attack has positive base damage
5 and the row-three lookup gives 15 in both cases.

| Visit | Target | Intersection before and after | `CanHit` before | HP after normal call |
| --- | --- | --- | --- | --- |
| 2972 | $1318 rotor | Yes | False | 12 → 12 |
| 2973 | $0D98 owner | Yes | True | 5 → 0 |

- `X3FrostShieldWeapon.CanHit` excludes `IEnemyProjectile` from
  incoming hits by a charged, attached phase-four shield. The rotor
  implements that contract. In the admission trial, call the actual
  `Weapon.Hit` once after the rotor's own visit and before its owner.
  The existing damage path takes the rotor to zero HP, requests
  retirement and moves the weapon to routine 6. This extra call is
  later than the CPU contact inside the rotor dispatch.
- Independently, `X3FrostShieldWeapon.Intercept` takes an explicit
  `ShieldResponse` or falls back to `ContactDamage`. The rotor supplies
  no explicit response. Both the managed contact value and native
  +$26 are zero. Native +$28 is three. Change just the fallback
  available during the late shield call to three, then restore it.
  At this point player collision and the owner's actor visit are over.

The [six profiles](../../../tools/parity/test_x3_catfish_managed_frost_rotor.py)
each start at the pause and make 3,265 observations through 3277. The
first four use the original managed arc geometry. The table shows the
three relevant projectile slots **after** update 2972.

| Admit rotor damage | Response | $1318 | $1418 and $1458 | RNG at 2973 | Drop at 3019 | Reserve at 3041 |
| --- | ---: | --- | --- | --- | --- | ---: |
| No | 0 | Live | Both absent | $6267 | Large | 13 |
| No | 3 | Free | Both absent | $6267 | Large | 13 |
| Yes | 0 | Pending retirement | Both reserved | $278D | Small | 12 |
| Yes | 3 | Free | Both reserved | $6267 | Large | 13 |
| Recording | 3 | Free | Both reserved | $6267 | Large | 13 |

A positive late response alone clears the rotor after the owner has
already run. That managed owner reacts on the following visit, when
the CPU with the early contact blocked produces no pair. The two
decisions cannot be inferred from the reserve alone.

## Keep the receiving row when returning zero

The [CPU reader](../../../tools/parity/native_x3_frost_rotor_probe.py)
can block the early contact through the existing $04:EBB0 control.
A second switch returns zero only to the late $04:CC2A load when
X=$1318 and D=$10D8, with byte A and 16-bit indices. The +$28 byte
stays three in WRAM. All four paths start from the recorded wait
at 2971. The unmodified path checks all 8 KiB through 2978.
The successful-hit path with zero response continues to 3045.

Keeping the pending explosion costs four additional RNG calls at
2973. This changes the roll for the drop at $1518. The matching
managed trial agrees with the changed CPU branch through the pickup
in the per-visit RNG words, reserve and three projectile occupancies.
An isolated admission change would therefore introduce a second
difference in the recorded route.

## The next two interceptions

With the rotor hit and its response restored, both arcs start at
(2018, 1161). At 2973 both shield tests use the earlier position.
The CPU at $04:CCF9 and $04:CD50 compares summed half extents with
absolute center distances. The horizontal miss returns before the
vertical test. The late scan still walks upward in slot order.

| Visit and slot | Descriptor | X limit and distance | Y limit and distance | Result |
| --- | --- | --- | --- | --- |
| 2972 $1318 | $D14D | 22, 19 | 21, 19 | Clear rotor |
| 2973 $1418 | $D15F | 26, 31 | Skipped | Keep lower slot |
| 2973 $1458 | $D173 | 22, 3 | 29, 19 | Clear upper slot |
| 2974 $1418 | $D15F | 26, 4 | 23, 5 | Clear lower slot |

At 2973 the shield X interval is 1993–2013. The managed lower and
upper arc intervals are 1986–2018 and 2018–2042, respectively.
Their centers are 2002 and 2030. The CPU distances correspond to
2034 and 2006 around the same origins. The direction bits themselves
agree at that point.

Two further profiles reverse the near rotating arcs' facing only
for the late weapon call and restore it immediately. Both give
intervals 2018–2050 and 1994–2018. This clears $1458 first. On 2974
the remaining CPU arc has changed its facing bit. The managed arc
has retained its incoming direction as it retires. Applying the same
reversal again leaves the lower edge two pixels beyond the shield's
right edge. Restricting the reversal to arcs **before** retirement
correctly clears $1418 on 2974. This geometry control does not establish a
general facing rule for the engine.

The two reversal profiles' actor results differ only on 2974.
Compared to the original geometry, the second one also affects the
next two appearances of $1418 on 3027–3028. Its pending and active
records then match the CPU, including the retained coordinates
(164691, 68708) in 1/256 pixels relative to (1280, 896). The
uncorrected values are (164665, 68685). Timing and the owner's
other internal fields have not been equated.

## Reproduction

From `tools/parity` run

```sh
python -B -m unittest -v test_x3_frost_rotor_damage test_x3_catfish_managed_frost_rotor
```

Use `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES` for the
[CPU tests](../../../tools/parity/test_x3_frost_rotor_damage.py).
Add `XSHARP_TEST_X3_FROST_INITIAL_WRAM` and
`XSHARP_TEST_X3_EARTH_MANAGED` for the isolated host as in the
[camera comparison](../native-x3-frost-fragment-camera/README.md).
The same metadata-only enemy projection, silent host, input-driven
patrol and outgoing arc controls, and supplied suspension schedule
apply. No engine files are changed and these profiles do not re-time
the display interrupt.
