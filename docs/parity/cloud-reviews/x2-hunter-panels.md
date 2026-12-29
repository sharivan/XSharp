# X2 Hunter entrances

The [campaign assignment](x2-hunter-rooms.md) selects a door independently from the stage boss. The native event stream includes eight type 0 ID $11 markers, but the ordinary type 0 ID $07 registration skipped them all. The room in stage three uses a [camera trigger](../native-code/x2/x2-pool-f653-36.md), so it contributes no door. Stage five uses two door markers for one type 3 ID $36 placement.

## Eligibility and ownership

- $01:DF77 calls $04:BE69 and checks bit seven on the first matching assignment. Rejection takes the inactive branch and frees the object slot on the first visit. Admission uses the existing $1518 pool and the shared pending, contact, opening, crossing and closing phases. A restored record must match its event ID and full parameter.
- The high bit of a panel parameter selects a closing cue. It cannot launch the stage Maverick. The corresponding placement owns the encounter.
- The loader requires native controllers and the accompanying type 3 record. Without a registered room owner, an eligible campaign or local room data, there is no path to an empty encounter.
- $01:E24B uses the low seven bits to select six opening maps. $01:E19D repeats three closing rows in both columns. The stage package contains all six closed cells at each entrance. An edited cell prevents the temporary door from covering the edited map.
- The stage camera origin and the graphics base come from $06:CF71 and $06:D010. The build reads the tables from the optional local image and verifies their digest. No package changes or table output are required in source control.

`X2HunterDoorTests` checks the eight stage packages, the disabled native mode and a missing placement. `X2HunterDoorActorTests` checks live activation, release and the six map cells with a test owner. The room actors and composited crossings remain separate checks.
