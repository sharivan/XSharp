# func_breakable

`Breakable` is a map-backed damage receiver. The placed tiles supply graphics
and solidity; the entity supplies HP, weapon acceptance and destruction outputs.
It stays anchored, drops no enemy item, and creates no generic enemy explosion.
It can also use an explicitly precached sprite sheet.

| Property | Meaning |
| --- | --- |
| `StartingHealth` | Positive starting HP, default2. |
| `Bounds` | Local damage box (`origin`, `mins`, `maxs`), default half-size9x9. |
| `AcceptedWeapons` | Comma-separated names or `name:variant` tokens. `*` accepts all; empty accepts none. Matching ignores case. |
| `RejectedWeapons` | `Ignore` or `Reflect`. Reflection applies to projectile weapons. |
| `WeaponDamage` | Semicolon-separated `name=damage` / `name:variant=damage` rules. Variant wins over family, then `*`; otherwise retain incoming damage. Zero accepts without damage. |
| `SoundProfile` | Optional X1/X2/X3 feedback profile; otherwise the current level's game. |
| `ReplaceMapOnBreak` | Apply local foreground replacements, defaulttrue. |
| `ReplacementMapOffset` | Optional successor relative to the current map ID; otherwise use the map's prepared `breaksTo`. No prepared successor clears that cell. |
| `MapReplacements` | Ordered relative pixel `x,y,map` triples separated by semicolons. Overrides the single-cell rule. |
| `ReplacementTilemap` | Atlas supplying those map IDs, default `ForegroundTilemap`. Empty uses layout map IDs. |

An X2 small drilling block uses HP2, accepts
`spin_wheel,shoryuken,giga_crush`, reflects other weapons and defines:

```text
spin_wheel=1;spin_wheel:charged=5;shoryuken=16;giga_crush=1
```

Only the placed cells change; other instances sharing a map template remain
unchanged. HP/entity state and placed-map changes are saved/restored. A destroyed
receiver cannot respawn until the level itself resets. Existing `SpawnOnNear`,
`Respawnable` and `KillOnOffscreen` control admission/retirement beforehand.

The `Break` input uses the normal destruction lifecycle. The `OnBreak` output
can run scripts or trigger effects. Set `ReplaceMapOnBreak=false` when outputs
own more complex terrain changes. Assets must be prepared during level precache.

Implemented projectile families expose `IWeaponAttackIdentity`, using inventory
names instead of class names/native numeric columns. Buster variants include
`normal`, `dash`, `semi_charged`, `charged`, `super_charged` and `cross`.
Ride Armor exposes `ride_armor:punch` / `ride_armor:dash_punch`. Custom C# attacks
can implement the same interface; script-defined attacks can use that adapter
boundary in the future.

Native X1 boot/helmet probes and the igloo controller remain separate. See the
[native family audit](../parity/x2-spin-wheel/drillable-blocks.md) for reviewed
placements, source receipts and pending X3/Tornado Fang adaptations.
