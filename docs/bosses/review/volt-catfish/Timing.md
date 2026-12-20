# Volt Catfish body timing

The supplied X3 USA image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
See the [body review](../X3-VoltCatfish.md) for dispatch and the
[encounter review](../../encounters/X3-VoltCatfish.md) for host responsibilities.

## Pose and action order

The 15 body selectors in `VoltCatfishControl` use assembly `$AE`. At
`$3F:BA24`, each little-endian selector offset points to triples of duration,
flags and pose. The signed word after the terminal triple is relative to its
own address. Selector 10 holds pose 18 for ten ticks and falls into selector
11. Its branch repeats poses 19 through 34 every 32 ticks.

`$04:B967` selects the first triple. `$04:B94A` decrements its remaining
duration on that same update. Actions read the current flags before this
advance. A release on the first tick of flag `$40` consumes the volley even
if allocation fails. Flag `$80` can indicate the end while the pose stays
unchanged, as in selector 9. Only the second ordinary landing recovery draws
the attack bit at `$13:ED81`.

## Position and receivers

The entry writes integer position words and retains both subpixel bytes.
The first ordinary displacement skips terrain. The charge probes immediately.
During a dash the terrain resolver receives horizontal motion alone. A floor
correction clears the airborne flag via `$04:C622`, including during stun.
Direct integer floor and wall inputs remain available for isolated tests.

The weapon callback runs after the action and before the final pose advance
at `$13:EBEC..EC7E`. A wall restores receiver `$16` before that scan. A hit
on this tick uses the restored row. Entry and defeat skip the scan.

## One-update cue requests

| Cue | Condition |
| --- | --- |
| `$15` | Each successful HP increment during fill |
| `$3C`, `$3D`, `$3E` | First volley, second volley and finisher before allocation |
| `$74`, `$70`, `$71` | Charge effect, receiver change and start of pulsing |
| `$48` | All eight group boundaries, including the transition to dash start |
| `$21` | Separate nonlethal hit cue, including a reflected weakness |

`X3VoltCatfishControlTests` exercises the timing boundaries with synthetic
inputs and callbacks. The source comparison covers the body script triples
and loop destinations. It does not establish video timing or audio playback.
