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

This review covers the sensor body only. The existing animation sequences
are approximate. The linked type 2D allocations, shared stage effects,
beam contacts, allocation failure on spawn and live comparison remain open.

The placement decoder exposes the existing vertical flip and the detection
range. The 128, 96 and 64 pixel ranges pair with responses of 8, 6 and 4
updates. The sensor and the display read the same vertical orientation.
Unrecognized placements remain unable to sound the alarm.
