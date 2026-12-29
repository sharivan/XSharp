# X3 Doppler III weapon dispenser

## Placement and receiver

Stage 12 record 19 belongs to the enemy list. The old factory had no
registration for ID `$65`. The original dispatcher at `$39:A2A8` takes
the integer placement from the map, then `$39:A2F5` replaces X and Y
with 880 and 1151 while retaining both fractional bytes. Like the pads,
this actor blocks the exit until all eight rematch bits are set.

Initialization sets 64 HP, eight small reserves, two large reserves and
an admission countdown of one. A hit that consumes either kind reloads
120. During the intervening 119 scans receiver `$01` can still report a
hit, reflect column 4 or enter the drill stun. It cannot spend another
reserve. Columns 12 and 21 leave the incoming projectile alone. Stun owns
the whole visit, including the one returning to action 2. In the control
with no Tornado Fang selected, column 4 holds 69 visits and columns 14
and 23 hold 17. A zero HP receiver remains in place. It cannot dispense
again, and its HP alone does not replace the wall.

## Dispatch and exhaustion

The item selection uses the low nibble from `$04:BE35`. The native
weapon column belongs to the incoming attack.

| Columns | 0–2 | 3–7 | 8–11 | 12–15 |
|---|---|---|---|---|
| 0, 1, 6, 10 | Small ammo | Small health | Big ammo | Big health |
| 2, 4, 5 | Life | Life | Life | Life |
| Other accepted hits | Big health | Big health | Big health | Big ammo |

Life spends the entire large reserve and draws no random number. All
other accepted hits spend one reserve before the allocation at
`$02:D83F`. A full sixteen-record bank at `$1518` does not refund it.
The launch uses the dispenser's integer center minus 32 vertically and
the vacant item's own fractions. The horizontal sign follows the word
returned by `$04:D308`, including the high part of its slope accumulator.
On their setup visits the pickups replace both launch speeds. A life
retains the old subtype's sign, unlike the ammo and health paths.

When either reserve empties, the two columns of four foreground maps
change together. Destruction lasts 40 visits, followed by release. Moving
smoke samples the logic clock, while the two burst tests sample the task
clock independently. The burst chooses an offset before requesting an
effect slot. Smoke only spends its two random draws after allocation.

## Validation and limits

Run `python -B -m unittest test_x3_weapon_dispenser` from `tools/parity`
with the authorized USA image in `XSHARP_TEST_ROM_X3`. This exercises all
38 receiver columns, boundary nibbles, cooldown, empty and full pools,
item dispatch, direction, transitions and independent effect clocks.
The managed filter is `FullyQualifiedName~X3Dispenser|FullyQualifiedName~X3WeaponDispenser`.
The local build verifies both object palettes, the 20-tile transfer span
with its untouched gap and the original piece list before embedding them
in the X3 enemy module. No generated bank is stored in the repository.

These are actor controls. They do not measure the complete resource
scheduler, video submission, live sound, or a played route through all
eight rooms. On-screen colors and order still require the authorized
256 × 224 BSNES comparison at normal speed with 8:7 display aspect.
