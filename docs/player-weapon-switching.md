# Player weapon switching and simultaneous shots

Shoulder switching follows the active native pause menu's slot order and explicit
slot bindings, skips unavailable equipment, includes buster and wraps. L moves up;
R moves down. Custom menus consume the same ordered inventory enumeration, so
the visible list and shoulder traversal agree. Mixed inventories append remaining
native families in X1/X2/X3 order, followed by custom IDs. Original native menu
panels still have their original slot capacities; a complete scrolling native
panel for arbitrary mixed inventories remains separate menu work.

By default, L/R and the L+R buster chord are blocked while any player shot is
alive or awaiting its spawn. This includes buster shots. Enemy-owned shots do not
block the local player. The Z-Saber melee action may still be cancelled through
weapon selection for Saber Neon; its beam is a shot and does block switching.

Selecting a different weapon through the menu, console or `TrySelectWeapon`
removes the previous player shots by default. They become invisible and are
marked for removal immediately, running their normal death cleanup. Paused
custom-menu navigation uses this selection path rather than the gameplay
shoulder gate.

The opt-in coexistence policy is controlled by:

| Convar | Default | Meaning |
| --- | --- | --- |
| `sv_weapon_multi` | `0` | Permit shoulder selection with shots in play and retain old shots when selecting another weapon. |
| `sv_weapon_max_active_families` | `2` | Maximum distinct shot families allowed to coexist when the opt-in is enabled; range 1..32. Buster is one family. |

For example:

```text
sv_weapon_multi 1
sv_weapon_max_active_families 3
```

Startup environment equivalents use the standard convar mapping:

```ini
XSHARP_CVAR_SV_WEAPON_MULTI=1
XSHARP_CVAR_SV_WEAPON_MAX_ACTIVE_FAMILIES=3
```

The limit controls admission of a new family; normal per-weapon shot limits and
energy costs still apply. Additional shots of an already active family do not
consume another family slot. A rejected family request does not spend energy.
Reducing the limit does not retroactively delete existing shots; it prevents new
families until slots become available. Returning to the default selection policy
removes old shots on the next actual selection change.

`Weapon.InventoryFamily` records the inventory registration that emitted a shot,
independently of the damage/variant identity. Registered custom firing callbacks
automatically tag their newly emitted player weapons. Custom delayed children
should inherit that value or publish a consistent `AttackIdentity`. Registered
buster factories tag custom pellets/semi/full shots as `buster`. Save states retain
this identity and both policy convars. Strike Chain and charged Speed Burner
retain their controllers across selection changes while coexistence is enabled.

Charge preservation on weapon selection is still an unchecked follow-up; this
policy does not claim to repair the separate X1/X2/X3 charge-clock conversion.

## Validation

The focused engine cases cover native order/bindings/wrapping, buster/chord
gating, menu cleanup, family limits, rejected energy debit, custom shot identity,
live convars and Saber Neon cancellation. The full engine suite passes 6,780 tests
with 35 existing skips. `XSharp.LevelSmoke --weapon-switch` exercises real native
projectiles on the muted DX9 host, including save/restore and cached asset counts.
