# X2 weapon damage, penetration and repeat contacts

[R05](field-reports-2026-12-29.md#r05-x2-strike-chain-on-a-bubble-crab-jellyfish-b51) identified a jellyfish in Bubble
Crab's stage. [R15](field-reports-2026-12-29.md#r15-x2-weapon-recontact-and-penetration-b167)
extends the question to Spin Wheel and Speed Burner. The original X2
receiver selects a damage row before the hit updates the weapon's state.
The next receiver tests that state. Applying a fixed damage amount or
always retiring the shot on its first hit loses this distinction.

## First hit

For the sampled ordinary enemies, Tiranos reads row one at $06:F40A.
Jelly Seeker, Sole Solar and the Pararoid armor receiver retain the
third row at $06:F4C8. The latter also applies to the two previously
covered mounted guns. Protected and custom receivers have their own
policies.

| Weapon | Native column | Tiranos | Row three |
| --- | --- | ---: | ---: |
| Ordinary Spin Wheel | $0A | 5 | 25 |
| Charged wheel parent | $13 | 10 | 50 |
| Ordinary Speed Burner | $0E | 5 | 5 |
| Charged Speed Burner | $17 | 1 | 1 |
| Submerged ordinary root | $23 | 1 | 1 |

The [Strike Chain approaches](x2-jelly-chain.md) remain separate.
A charged hook can land four consecutive hits for one point each
on the same Jelly Seeker. Ordinary fire has a different response.

## When another hit is possible

- $08:DB28 selects state 6 on a kill and preserves eligibility and the
  secondary phase. A later receiver in the same pass can still be hit.
  A survivor instead inhibits the shot at $08:DB02. The later weapon
  handler determines what happens next.
- A stopped ordinary wheel begins a ten-count impact delay. The tenth
  decrement at $07:8818 reopens contact on that visit. The charged
  parent can still split into eight fragments after a kill. A survivor
  or a reflection ends that parent. The moving Pararoid controls check
  the last overlapping pixel and its neighbor for both wheel forms.
- Ordinary Speed Burner can remain eligible after a kill but cannot
  repeatedly damage a surviving enemy with the same fireball. The
  hidden wet root uses column $23 and can still contact the target.
  The separate plumes and vapor effects do not inherit its damage.
- The charged follower at $02:B0B3 toggles the contact bit separately
  from drawing. With a dry controlled player dispatch, the Jelly Seeker
  at event 49 takes a point on ages 2, 4, 6 and 8 at player X positions
  1033, 1024, 1015 and 1006. The intervening visits cost no HP.
  For a moving waterline the low byte of the threshold supplies the
  inhibit field. The synthetic 767, 768 and 769 controls are all hidden.
  Only 768 stores zero. Terrain water instead stores one.

## Evidence and limits

See [the CPU tests](../../../tools/parity/test_x2_jelly_weapons.py),
[receiver and controller tests](../../../XSharp.Tests/X2WeaponRecontactTests.cs),
[Spin Wheel](../x2-spin-wheel/README.md) and
[Speed Burner](../x2-speed-burner/README.md). The research branch
provides the independent Spin Wheel and Speed Burner controls from
ENG-20261229-08. The local rerun passed 13 of those tests and five
additional tests of the Jelly Seeker approaches. The original twelve
managed regression cases failed before the change. Two more controls
then reproduced 2 instead of 25 and 50 on Pararoid armor. After the
changes all 67 managed cases passed across the contact, ordinary wheel,
charged wheel and Speed Burner suites.

The contacts use controlled placements, energy, player motion and,
where explicitly indicated by the tests, modified initial HP. They
establish neither a complete route nor the unidentified exact jellyfish
in the user's session. Recheck the full stage and water effects on
Windows before accepting visual or input parity.
