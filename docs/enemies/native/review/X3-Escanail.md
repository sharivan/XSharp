# X3 Escanail (09)

The supplied X3 USA packet `x3/09-escanail` identifies the native body at
`$05:B7AC`. The initializer row at `$06:E2B6` has 63 HP and receiver 02.
After a successful nonlethal weapon contact, `$04:CF9F` sets bit 7 of HP.
The signed branch after the compare at `$05:B96A` therefore keeps the shell
at 56 HP (tagged B8) and sheds it at 55 (B7). The former engine comparison
reversed those outcomes. Shell loss selects the phase-specific script,
switches the collision record from `$06:BCF7` to `$06:BD01` and selects
receiver 01. The intact receiver at `$06:E55D` takes three HP from column
00 and two from 08. The following row is a different receiver.

## Contact and movement

`$05:B7BE` initializes without consuming the first wait tick. `$05:B837`
submits the old position at the 32-pixel margin before the separate
64-pixel lifetime check. `$05:B841` resolves support on the exposed
platform before patrol. `$04:C07F` transfers the change in integer
coordinates to the rider, retaining the player's own subpixels.
`$05:B85C` checks contact damage only with the shell intact. The first
weapon scan follows at `$05:B864`. A lethal hit selects mode 04 for the
next update. `$05:B889` releases directly without an explosion or drop.

`$04:CF77` branches to `$04:CF9F` for ordinary shots. They can hit on
consecutive updates while the shell remains. Columns 04, 0E and 17 enter
mode 0A. Losing the shell writes 1 to +30, which blocks further scans
at `$04:CB7E`. In ordinary mode 02 that byte is not counted down.
In mode 0A the platform remains solid. The shared handler at `$02:DDF6`
ends a one-count stun in one update with Tornado Fang selected and two
with the buster. If it requests defeat, `$05:B80B` restores mode 02 and
one HP. After the timer clears, receiver 01 reflects column 04.

`$05:B98A` requests two small effects through `$02:D9C0`. Selectors 10
and 11 in the existing `$3F:8655` table hold frames 16 and 17. The effect
uses the existing shatter controller for the matching `$06:DAE6/DAF6`
tables and gravity at `$02:FD23`. It has no attack hitbox.

`$05:B88E..B8E8` writes speed on a turn before the first movement update.
The lower wait preserves the stored descent speed. The upper wait clears
it. Placement decodes the wall side once and the engine mirrors the local
hitbox once for both weapon contacts and the platform.

The probes at `$05:B914` check Y + 26 during descent and Y - 41 during
ascent. The first tests for an obstruction eight pixels toward the open
side. The second requires wall support five pixels in the other direction.

## Regression coverage

`X3EscanailReviewTests.cs` checks the threshold, attack columns, consecutive
hits, drill stun, directional boxes, limited effect slots, rider movement,
submission and release. The `escanail` level smoke test runs both slot
orders with three buster shots, shell pieces 16 and 17, and a rider through
the lower turn. In X3/11 the right-facing placement at (3888, 736) travels
70 pixels down and rises two pixels over eight updates. With `--vile-alive`,
the left-facing placement at (4048, 864) descends 134 pixels to Y 998,
waits 120 updates and rises two pixels over eight updates.

The event table at `$3C:CE4B` points to separate streams at `$3C:F5BE`
and `$3C:FBD2`. All five event 09 records in each stream match their
exported coordinates and orientations. The groups begin at `$3C:F78E`
and `$3C:F7F5` in stage 11, and at `$3C:FD8E` and `$3C:FDEE` in stage 14.
Layout directories 11 and 16 both have map $A3 (collision $00) at
(3888, 736) and $9D (collision $3F) at (4048, 864). At X 4053 the
support probe crosses from $9D into $6F (collision $00) at Y 1024.

The map tests position the camera, player and shots programmatically.
The original reachability of the X3/14 placements, linked weapon states,
pixel rendering and full replay parity remain open.
