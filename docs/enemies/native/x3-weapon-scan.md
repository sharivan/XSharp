# X3 player weapon contacts

## Evidence

X3 USA, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. The catalog in
`MegaEDXCore/Research/mmx3-weapon-scan.json` records the dispatch, the damage
entry, the track descriptors and 36 calls from 29 reviewed controllers.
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

## Runtime and limits

`CheckFirstX3Weapon` respects existing slot addresses without creating a pool.
Unnumbered attacks follow numbered records in linked entity order. This
fallback also supports custom shots beyond the nine native records.
`XSharp.Tests/X3WeaponScanTests.cs` exercises reflection, priority in both
facings, the gap between the tracks, extra shots and the field early exit.

The review covers contact ordering for the listed callers. The special $12
gate, other callers, damage tables and full frame-by-frame playback remain
separate validation tasks. X1 and X2 keep their existing dispatch.
