# Original weapon energy and armor discounts

The common emission routines were checked statically in the pinned USA ROMs.
They charge a **base parcel**, followed by an **additional charged parcel** for
request04. A charged table entry is not the complete price of a charged shot.
The engine keeps fractional units (256 per HUD point) and clamps spending at zero.

| Equipment from the weapon's game | X1 base / extra | X2 base / extra | X3 base / extra |
| --- | --- | --- | --- |
| No helmet | full / full | full / full | full / full |
| Helmet alone | full / full | full / half | full / half |
| Helmet and body | full / full | half / half | half / half |

Arms and boots are not tested for this discount. Mixed equipment counts only the
matching game's head/body. Enhanced X3 parts still supply their base part bits;
chips do not add another halving here. This does not describe actor-specific
refunds, sustained attacks or special abilities; those retain their own rules.

Evidence is regenerated with:

```powershell
python tools/parity/extract_armor_source.py --rom-dir XSharp/Assets/ROMs
python tools/parity/extract_armor_source.py --rom-dir XSharp/Assets/ROMs --check
```

The receipt is `docs/parity/player-armor-source.json`:

- X1 `81:94A5..9535` subtracts `06:BA92` then `06:BAA4`, without reading
  armor ownership. No armor discount applies to this common path.
- X2 `08:B888..B901` reads `1FD0 & 0005` (head+body) for base costs at
  `06:AF28`, then `1FD0 & 0001` (head) for additional costs at `06:AF3E`.
  Actor helper `08:E2BA..E2C8` only tests head+body, independently of charge.
- X3 `04:A55A..A5D8` performs the same two tests on `1FD1`, with tables
  `06:B352` and `06:B368`. Hyper Charge's per-emission base discount already
  followed the head+body rule; its chip resource is not a generic weapon grant.

`NativeWeaponEnergyCost` implements the arithmetic without an engine or devices.
Native weapon assets opt in through `nativeEnergyCosts: true`; `shotCost` is the
base and `chargedShotCost` is the undiscounted **total**. Custom weapons keep
explicit prices unless they opt in, and controller callbacks can still implement
different resource policies. Minimum admission remains independent of price.

For Spin Wheel, base `0100` plus extra `0200` means a charged emission costs
3 points without discounts, 2 with the X2 helmet, or 1.5 with head+body. An
ordinary shot emitted on the initial press is a separate emission. For Strike
Chain, base `0080` plus extra `0000` means both versions initially cost half a
point, or a quarter with head+body; the helmet alone cannot halve zero into a
discount of the base. Its later ordinary/charged impact debits (`0080`/`0010`)
use the actor-side head+body helper.

Validation combines ROM-reproducible receipts, arithmetic/equipment/admission
tests and host integration. These checks do not establish complete frame parity
for every special weapon in the three games.
