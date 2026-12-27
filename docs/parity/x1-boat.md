# Launch Octopus ship and bomb roster

## Placement and ownership

The stage package contains one family-zero marker with ID `$0C` and parameter zero. Its first column admits a stage controller. There is no placed ship or bomb in the package. The first controller visit makes a single allocation attempt for regular enemy `$28`. Exhaustion of the regular pool still advances the controller. The controller's position determines the admission column. The independent position in `$86:CDAE` determines the hull origin.

The hull has 64 HP. `$82:D97A` decrements a retained byte before checking for a Sky Claw request. A fresh zero therefore takes 256 visits, then each request resets the interval to 120. The generated actor uses ID `$49` with parameter `$81` and does not create another marker. The scan at `$82:D9AB` then tries the six `$4B` entries in reverse order. Each occupied entry survives an independent vacancy. The first failed allocation stops that scan and leaves the remaining positions eligible on the next visit.

The upper three entries use different signed horizontal bases and a random fraction. Their launch checks the previous integer Y before applying gravity and moving. Lower entries enter the delayed downward path directly. The short patrol branches alternate direction. They decrement the low byte of the lifetime even when a reversal has just been selected. The final blast and retirement occupy separate visits.

## Foreground and background

The ship is already present on the package's background page. `$86:CDB2` gives the anchor (2925, 32). The background samples camera position plus that anchor minus the hull's integer position, including the signed vertical bob. Each half-period changes direction on the 65th visit before the position step. The family-zero region selector controls publication and hides the plane during page changes. The package has both pages in memory. Each page request selects mode 6, jumps 256 pixels and returns in sixteen 16-pixel steps. The [two-shell crossing](../levels/launch-octopus-columns.md) compares both requests with the native queues and follows the release back to ordinary tracking.

The bridge is the weapon receiver. Four solid regions participate in player contact. Defeat stops new bomb requests. The moving hull uses the terrain resolver and opens four fourteen-map rows on sequential floor contacts. The background deck changes during descent. After the two rebound states, program one transfers the wreck to the foreground and program two clears the old silhouette. Only placed cells change. Original package assets and neighboring cells stay intact.

## Checks and limits

`X1SinkingShipTests` starts from the real marker and stage geometry. Its initial two cases failed to find a hull before the controller was connected. The controls cover both slot policies, a refused initial hull, a partially full roster, release and reacquisition of the background, the first half-period boundary, delayed bomb descent, terminal terrain mutations and stability of the settled wreck. `X1OceanArtTests` compares each generated pose with the independent EnemyExtractor composition, including size, pivot, alpha and RGB. Input media stays in its existing location. The target writes only verified build resources below the intermediate directory.

The native reviews are [family zero $0C](native-code/x1/x1-pool-f336-0c.md), [regular $28](native-code/x1/x1-actor-28.md), [regular $4B](native-code/x1/x1-actor-4b.md) and the [object transfer catalogue](native-object-programs/x1.md).

Windows replay is still required to check simultaneous side contacts, undersurface crushing, vehicle contacts, slot reuse across the whole stage, frame-level transfer latency, intermediate death effects and palette flashes. The host projectile path relies on its available blast provider. These tests do not establish complete visible or invisible state parity.
