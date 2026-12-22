# X3 player weapon contacts

## Evidence

X3 USA, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. The catalog in
`MegaEDXCore/Research/mmx3-weapon-scan.json` records the dispatch, the damage
entry, the track descriptors, 45 calls from 38 reviewed enemy controllers,
eight boss calls, ten projectile calls, five Gravity Well phase writes
and 49 references for the charged Triad Thunder field.
`tools/parity/test_sync_studio_research.py` checks each span against the supplied
image and checks the destination of each four-byte call.

## A single receiver pass

- $04:CB74 checks the receiver's HP (+27), inhibition (+30) and submission (+0E).
  Each actor determines when to submit a box and request a scan.
- $04:CB86 starts at $10D8. The loop advances by $40 up to $1318 exclusive,
  giving nine records. It skips inactive and inhibited records. The $12
  column has a separate receiver +2F check.
- The $0C and $15 paths at $04:CBA2 exit before overlap. An active Gravity
  Well field therefore stops later shots even outside the receiver.
- $04:CBAA calls $04:CC5C. An overlap jumps from $04:CBB0 to $04:CEDC.
  A reflected shot also ends this scan. A second overlapping shot cannot
  damage the same box on that pass.

## Crablaster contact timing

$07:B729 skips the body weapon and player checks after a discharge
request, even with no free slot. The ring has its own scan at $04:F166.
See [Crablaster](review/X3-Crablaster.md) for allocation and slot reuse.

## Escanail contact timing

$05:B864 checks weapons after patrol and player contact. Ordinary buster
hits skip shared stun at $04:CF77. Shell loss inhibits further scans and
turns the actor into a moving platform. See [Escanail](review/X3-Escanail.md)
for the distinct mode 0A countdown and rider tests.

## Atareeter contact timing

$07:DC5A submits the current position before animation and terrain updates.
$07:DC6B then scans weapons, so a surviving column 09 hit inhibits future
bites without undoing a change from this update. See
[Atareeter](review/X3-Atareeter.md) for defeat and terrain effect ordering.

## Caterkiller contact timing

The body at $07:A31C scans before advancing its animation. The two projectiles
at $04:EE07 scan after advancing theirs and only while charging. The launch
tick already uses the smaller flight box and skips weapon contact.
See [Caterkiller](review/X3-Caterkiller.md) for the two receivers and tests.

## Blady contact timing

At $07:860B the body checks player weapons after animation, before
player contact and submission. The stored attack column controls the
next rolling update. Only 00 arms the blades. Airborne updates defer
deployment and exclude the Triad Thunder field until landing.
See [Blady](review/X3-Blady.md) for receiver 06 and the defeat paths.

## Earth Commander contact timing

The body at $07:99DE and rotor at $04:EBB0 each test receiver 03 using
their own previous submission. Only the body checks player contact.
Projectile 04 at $04:EC85 checks its owner before projecting damage
to the player. It never scans player weapons. See
[Earth Commander](review/X3-EarthCommander.md) for the spark boxes.

## Helit contact timing

The body at $07:A995 and missile at $04:EF71 use the previous submission.
The missile additionally has a 64-pixel lifetime check before the scan
and a 32-pixel draw check afterwards. See [Helit](review/X3-Helit.md)
for the two defeat paths and the selection-dependent drill timer.

## Multiple regions

Head Gunner tests the upper box at $07:C51F first. A miss allows the lower
test at $07:C530. A low-numbered shot at the lower region does not preempt
a shot at the upper region.

Hell Crusher tracks call $04:CB31 for the player and $04:CB74 for weapons
at $3C:A4FC/$3C:A500 and again at $3C:A50D/$3C:A511. The first pair uses
$06:C48C (center -32,-12 and half-size 20,16). The second uses $06:C4A0
(center 36,-2 and half-size 6,4). Each end gets a separate pass. The support
at $06:C496 between the two ends can carry the player. A shot in the gap
must pass through.

## Boss calls

All eight Maverick bodies call the same routine after action dispatch.

| Body | Call | Body | Call |
| --- | --- | --- | --- |
| Blast Hornet | $39:9E03 | Blizzard Buffalo | $03:CA0D |
| Toxic Seahorse | $13:E64E | Tunnel Rhino | $3F:E7A7 |
| Volt Catfish | $13:EBF9 | Crush Crawfish | $03:D1EF |
| Neon Tiger | $13:DE4D | Gravity Beetle | $13:F3F7 |

The eight controllers and the following projectile receivers delegate the
weapon pass to `CheckFirstX3Weapon`. The caller still selects its receiver
and determines when to check contact with the player.

| Projectile | Calls to $04:CB74 |
| --- | --- |
| Blizzard Buffalo ice and beam | $08:9D9C and $08:9E86 |
| Blast Hornet volley and bee | $08:A202 and $08:A3B0 |
| Crush Crawfish claw | $08:A808 |
| Tunnel Rhino line and spread drills | $08:ABEF and $08:AD51 |
| Volt Catfish charge pair | $08:B13D |
| Toxic Seahorse single and paired orbs | $39:A638 and $39:A73D |

The boss-specific +2F writes below gate only column $12. The shared
floor correction at $04:C622 clears the indexed receiver flag.

| Receiver | Set | Subsequent updates |
| --- | --- | --- |
| Blast Hornet | $39:9CDF | Floor correction |
| Homing bee | $08:A179 | Excluded during flight |
| Ordinary volley | $08:A1D2 | $08:A23B clears on terrain contact |
| Neon Tiger | $13:E2CE | $13:E2FF clears |
| Toxic Seahorse | $13:E70D | $13:E749 increments to two on descent, $13:E730 clears on landing |
| Volt Catfish | $13:ED23 and $13:EF23 | $13:ED68 clears |
| Gravity Beetle | $13:F4FF | $13:F540 clears |

The +30 test precedes the column check. Ordinary Gravity Well sets +30
at $01:A3F3, clears it at $01:A4BD and increments it at $01:A4EE.
Charged Gravity Well increments it at $01:B937 and clears it at $01:B9BD.
The runtime uses the field controller's active window when available.
An eligible raw $0C or $15 record stops the scan at its own slot.

`XSharp.Tests/X3BossScanTests.cs` creates weapons in order 8, 0, 3 and
checks both a hit and a miss at slot 0 for each boss. Separate tests
cover the claw, field priority, Triad Thunder exclusions and fallback
order with the original pool disabled.

## Runtime and limits

`CheckFirstX3Weapon` respects existing slot addresses without creating a pool.
Unnumbered attacks follow numbered records in linked entity order. This
fallback also supports custom shots beyond the nine native records.
`XSharp.Tests/X3WeaponScanTests.cs` exercises reflection, priority in both
facings, the gap between the tracks, extra shots and the field early exit.

The review covers contact ordering for the listed callers. Other callers,
damage tables and full frame-by-frame playback remain separate validation
tasks. X1 and X2 keep their existing dispatch.

## Charged Triad Thunder

$04:CB98 tests the weapon column before geometry. For $12, a nonzero
receiver +2F branches to $04:CBB3, which advances one slot. When +2F is
clear the scan continues to $04:CBAA. An excluded field causes no damage,
reflection or stop. A subsequent buster can still connect. This differs
from the early exit for Gravity Well. The two ground bolts ($0F), nodes
($09) and arcs ($1B) bypass the field restriction.

`IgnoresTriadThunderField` expresses the receiver rule. The same property
applies when a projectile initiates the contact and when a target scans
player slots. Deriving it from height alone would reject the hanging rock
and the stationary Ganseki Carrier. The field check is separate from the
damage table, so a forced damage call can still query that table.

| Receiver | +2F behavior in the X3 USA image |
| --- | --- |
| Wild Tank shell | $04:F929 sets it for flight. $04:FA3C clears it during planting before the same update's weapon pass. |
| Ganseki Carrier | $3C:AB6D sets it. Deployment 2 clears it at $3C:ABD2. |
| Victoroid | $07:D6A2 sets it at launch. $07:D6C6 clears it on floor contact before the animation check. |
| Victoroid Customer parts | $04:FB78 sets it for grenades. $04:FBEC clears it for the armor. |
| Earth Commander | $07:9983 sets it. $07:9B18 clears it on landing. $07:9B46 and $07:9B51 distinguish unsupported and supported running. The rotor sets its own flag at $04:EB4A. |
| Snow Rider pilot | $07:DE9F clears it on entry. $07:DF19 sets it for ejection and $07:E064 clears it at landing. |
| De Voux | $07:EA5B clears it while hanging. $07:EA68 and $07:EB41 set it on either drop path. Shell setup sets its own flag at $08:C0B2. Shell break at $08:C19B does not clear the core's flag. |
| Drimole-W | $08:BECA clears it for the drill. $08:BEFB sets it for the lob. The lob also has an independent inhibition flag. |
| Helit | $07:A92C and $07:A98A set it for the body. $04:EF21 sets it for the missile. |
| Hotareeca | $3D:F90F sets it for the body. $3D:FD5E and $3D:FDA7 set it for projectiles. |
| Other excluded receivers | Escanail ($05:B7C8), Tombort ($07:D852), Head Gunner shot ($04:F655) and Carry Arm payload ($04:F7F1). |
| Hanging rock | $3C:AA3A clears it. The field is the attack that releases the rock. |

`XSharp.Tests/X3TriadReceiverTests.cs` exercises state transitions, shot
arbitration and independent receivers. The Tunnel Rhino level scenario
`--rhino-rocks` equips the arms, unlocks the weapon and fires it at both
rock placements. The flag belongs to the original receiver record. The
engine models its effect through actor state, without retaining arbitrary
bytes from a previous occupant of the slot.
