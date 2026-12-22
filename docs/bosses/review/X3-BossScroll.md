# X3 boss foreground scroll

US X3 SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
[X3BossScrollTests](../../../XSharp.Tests/X3BossScrollTests.cs) checks the
operands and dispatch sites below against the original image. Each placement
address points to the addition with $1E5D. The following addition uses
$1E60, except for Buffalo who copies $1E61 into the high byte of Y first.

| Actor | X addition | Entry submit | Motion gate | Weapon | Player | Battle submit |
| --- | --- | --- | --- | --- | --- | --- |
| Blast Hornet | 39:9CF9 | 39:9D35 | 39:9E8D | 39:9E03 | 39:9E1D | 39:9E6E |
| Blizzard Buffalo | 03:C92F | 03:C95F | 03:C989 | 03:CA0D | 03:CA2E | 03:CA53 |
| Gravity Beetle | 13:F307 | 13:F34B | 13:F378 | 13:F3F7 | 13:F405 | 13:F47A |
| Toxic Seahorse | 13:E556 | 13:E59A | 13:E5C1 | 13:E64E | 13:E65A | 13:E6BC |
| Volt Catfish | 13:EB16 | 13:EB48 | 13:EB6F | 13:EBF9 | 13:EC0E | 13:EC73 |
| Crush Crawfish | 03:D10C | 03:D141 | 03:D168 | 03:D1EF | 03:D20B | 03:D26B |
| Tunnel Rhino | 3F:E6BE | 3F:E6EB | 3F:E71A | 3F:E7A7 | 3F:E7C2 | 3F:E7E7 |
| Neon Tiger | 13:DD65 | 13:DD98 | 13:DDBF | 13:DE4D | 13:DE60 | 13:DEB4 |

On an ordinary combat update the motion handler runs before the contacts.
The $04:CB74 weapon and $04:CB31 player helpers both read the incoming
+$0E flag. Hornet has a second player path at $39:9E33. Actor-specific
capture probes are independent. Both submission paths call $02:D636
before $04:B94A. Compare integer X and Y with the foreground scroll,
including the last camera pulse. Unsigned differences plus 32 must be
below 320 and 288 respectively. A culled body still runs its scripts.
The same [window](tunnel-rhino/Drills.md#shared-projectile-visibility)
also applies to projectiles with their own contact order.

For the six ground drops the floor probe starts below foreground Y + 152.
Hornet checks flight against Y + 88 and Buffalo brakes at X + 192.
Volt Catfish also uses X + 128 for its horizontal aiming at $13:EEE6.
The host reads WorldCameraLeftTop without moving the camera lock or the
player and without adding shake to the world position each tick.

The packaged Toxic Seahorse test injects a vertical env_shake pulse
during descent. At foreground Y 1040, body Y 1001 is outside the top
margin despite a room lock at Y 1024. The test checks each step, the
pose timer, and reappearance before continuing the encounter. This is
a controlled boundary case. It does not establish a naturally occurring
shake during that entrance or complete playback parity.
