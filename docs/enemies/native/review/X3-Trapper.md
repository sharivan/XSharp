# X3 Trapper (3D)

The supplied X3 image matches the SHA-1 in [the alarm receipt](../trapper-alarm-source.json).
The normal body dispatch at `$05:BE32–BE52` checks for a target **before**
advancing a scan timer. The dispatch table at `$05:BE84` also sends both
outer turn waits and the closed state through `$05:BF7D–BFA3`.

* At either extreme, 18 updates are followed by a 60-update hold and an
  11-update reload before the angle changes. At the first center crossing,
  `$05:BED0–BEF1` sets a nine-update timer on reaching center and again
  on clamping back to center. The final center wait is 9 + 60.
* On a miss, `$05:BF3B–BF51` closes the sensor for 96 updates. At the
  end of that wait the scanner opens at center with its initial 30-update
  timer. Detection resumes on the next dispatch.
* On a match, `$05:BE74–BE83` sends one alarm command. `$05:BF52–BF7C`
  counts subsequent updates against the placement table at `$06:C6A6`
  (8, 6, 4), recenters and closes for 150 updates before the same restart.

Additional source fingerprints (SHA-256, bank-relative ranges inclusive)

| Range | Digest |
| --- | --- |
| `05:BE32–BE52` | `27B9D29BB3B077231933741C85417B689DE14453484E875C3B2E486CBAB21436` |
| `05:BF3B–BFA3` | `15FAC4D1B951897131CE88AB26A227EFDFDAAAC0856C1FE31367175546E7B6CB` |
| `06:C6A6–C6A8` | `268734DE7094BF8C6A01D81130E68F8D86CE45BC0627FDF1F94C2DCAEFE9E4F2` |

`X3TrapperReviewTests.cs` checks adjacent sweep updates, the first
reopening after a miss, stationary position and velocity, and the alarm
and recovery boundaries for all three placements in both orientations.
The earlier controller left the first extreme after 78 updates and never
resumed scanning after either result.

The placement decoder exposes the existing vertical flip and the detection
range. The 128, 96 and 64 pixel ranges pair with responses of 8, 6 and 4
updates. The sensor and the display read the same vertical orientation.
Unrecognized placements remain unable to sound the alarm.

## Body and alarm lights in Catfish

The three body records use event 3D. The X3 camera column pass reserves
a body a frame before $05:BDD1 initializes the scanner. The first
detection check follows that initialization. $05:BE32 calls $02:D636
with the previous camera and a 32-pixel margin. On leaving the range the
body switches to 04/02, stops drawing and stops testing contacts.
$05:BE98 releases the record on the following dispatch.

| Body X | Reserved | Initialized | Alarm | Closing | Retiring | Absent |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 608 | 304 | 305 | 344 | 350 | 396 | 397 |
| 848 | 375 | 376 | 418 | 424 | 470 | 471 |
| 1584 | 935 | 936 | 1053 | 1057 | 1116 | 1117 |

Previously the second alarm started at 417, and the three bodies were
still present at 408, 481 and 1125. The first two angles change at the
end of the body update. A detection branches away from the animation
tick, holding the current image. Closing selects the 26-tick first
image of script 00 and immediately consumes its first tick. The scripts
come from the supplied X3 revision. Regenerate the timing metadata with
`EnemyExtractor --rom <local.sfc> --animation-assembly 9B --animation-count 19 --output XSharp.Enemies.X3/Assets/Enemies/Trapper.animations.json`.

The companion allocations at $05:BFA4, $05:BFF4 and $05:C036 use
$02:D859, the 40-record effect pool at $1818 with stride 32. The
linked scanner is required. A failed flash or segment allocation leaves
the alarm sound and controller running. $01:FB67 dispatches effect 2D.

* The scanner sits 55 pixels along the sensor's vertical axis. It
  follows parent state changes through $01:FCB5, uses the low bit of
  $09CC for drawing, holds the script at state 0E and suppresses display
  at 12. $06:DB13 and $06:DBA7 select sweep and alarm scripts.
* The endpoint appears on detection and lasts 48 updates. $01:FBA4
  initializes one 32-update segment on each subsequent alarm step.
  With zero-based row r, the tables at $06:DB2B and $06:DB7B put it
  at X + 4r(16 - angle), Y ± (8 + 16r). The endpoint has the last
  row's X and the configured range as vertical offset. Each transient
  retains one final record in routine 04.
* $05:BF79 calls $05:C0D2 on every discharge step, even when the
  segment allocation fails. The last step has already recentered the
  sensor. This contact rechecks the current angle, with XOR 0E for an
  inverted emitter. It chooses a temporary square from $06:C642 with
  radius 24 + 16 × max(steps - 2, 0). The regular receiver at $06:C638
  has half extents 11 and 7 and a vertical offset of -1 before flipping.
  The effect sprites never extend the weapon receiver.

The Catfish controller regression compares each sensor and each 2D
effect, including invisible records. It covers 371 occupied body samples
and 1,043 light samples. It matches lights by kind and integer position
because unrelated effects still affect allocation order and retained
fractions. This checks request timing and script state, not final pixels.
The captured player evades the discharge. The contact regression uses
a synthetic target, and inverted discharges and pool exhaustion also
have synthetic coverage. Exact damage in other player states, shared
effect slot identity and full-scene replay remain unverified.
