# X3 player weapon contacts

## Evidence

X3 USA, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. The catalog in
`MegaEDXCore/Research/mmx3-weapon-scan.json` records the dispatch, the damage
entry, the track descriptors, 36 calls from 29 reviewed enemy controllers,
eight boss calls and 34 references for the charged Triad Thunder field.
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

These are source references. The boss controllers currently use
`X3BossProjectiles.OfferFirstShot` or their own loops in Blast Hornet and
Gravity Beetle. Their iteration follows entity order. A regression with
reused weapon slots in a different order is still needed for these paths.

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
