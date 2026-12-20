# Volt Catfish contact review

Source is the supplied X3 image, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
See [body control](../X3-VoltCatfish.md) and [encounter integration](../../encounters/X3-VoltCatfish.md).

## Body and weapons

`$13:EB30` points to the centered 24 by 24 half-extents at `$06:ECF2`.
The terrain record immediately following has the same edges. The native
overlap test at `$04:CC5C` discards fractional origins and includes equality.
The damage byte at +$26 goes from 2 to 6 for the dash and back to 2 on wall impact.

`$13:EBEC` processes recovery and runs the action before scanning weapons.
`$04:CB74` requires visibility, HP and a free hit timer. Columns `$0C`
and `$15` end the scan while `$12` skips one slot when +$2F is set.
`$04:CEDC` looks up a relative offset at `$06:E4A5` by receiver, then
indexes the selected 38-byte row by weapon column.

| Receiver | Address | Tornado Fang $0E / $17 | Saber $02 / $04 / $05 |
| --- | --- | --- | --- |
| Ordinary $16 | $06:E7E3 | 2 / 3 | 16 / 8 / 4 |
| Charged $0D | $06:E667 | reflect both | reflect all |
| Recovery $01 | $06:E641 | ignore both | ignore / reflect / ignore |

These are raw weapon responses. `$13:EBFD` checks lethal, reflection
and positive damage in that order. Each bypasses player contact. Only a
zero result without reflection reaches the living-body and player-state
checks before `$04:CB31`. The reflection branch at `$13:EC14` tests
the Fang columns via `$13:EC7F` and subtracts up to two HP, stopping at
zero. A surviving weakness hit starts stun. A wall impact on that update
has already restored the ordinary row, so the charged Fang deals three.

## Child contact

`$13:F1CC` gives the children receiver `$16`. The initializers at
`$08:AEC2..AFAC` set player damage at +$26 separately from HP at +$27.
The records have centered half-extents in pixels.

| Forms | Descriptor | Half-extents | Player damage | HP |
| --- | --- | --- | --- | --- |
| Single and both volleys | $06:EFF7 | 6 × 6 | 2 | 2 |
| Finisher | $06:F001 | 6 × 24 | 6 | 6 |
| Pulse | $06:EFF7 | 6 × 6 | 2 | 2 |
| Charge pair, each | $06:F001 | 6 × 24 | 4 | 32 |

Only the charge pair calls the weapon scan at `$08:B13D`. Its negative
result retires the individual child. The body-specific stun and reflected
Fang subtraction are absent. The common player check follows the child
action at `$08:AFEB`. The pulse also calls it at `$08:B157`.

## Regression scope

`X3VoltCatfishContactTests` covers inclusive edges, slot gates, weapon
responses, the player branch and the controller's dash-wall and recovery
order with synthetic terrain. Setting `XSHARP_TEST_ROM_X3` enables the
source check for the descriptors, damage stores, rows and branch opcodes.
These tests do not measure live player invulnerability, weapon lifetimes,
rendering or whole-scene parity.
