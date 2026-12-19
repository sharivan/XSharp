# X3 Escanail (09)

The supplied X3 USA packet `x3/09-escanail` identifies the native body at
`$05:B7AC`. The initializer row at `$06:E2B6` has 63 HP and receiver 02.
After a successful nonlethal weapon contact, `$04:CF9F` sets bit 7 of HP.
The signed branch after the compare at `$05:B96A` therefore keeps the shell
at 56 HP (tagged B8) and sheds it at 55 (B7). The former engine comparison
reversed those outcomes. Shell loss selects the phase-specific script,
switches the collision record from `$06:BCF7` to `$06:BD01` and selects
receiver 01. The signed countdown at `$02:DE16` consumes 17 updates for
ordinary 16-count hits and two for the one-count shell transition.

`$05:B98A` requests two small effects through `$02:D9C0`. Selectors 10
and 11 in the existing `$3F:8655` table hold frames 16 and 17. The effect
uses the existing shatter controller for the matching `$06:DAE6/DAF6`
tables and gravity at `$02:FD23`. It has no attack hitbox.

`$05:B88E..B8E8` writes speed on a turn before the first movement update.
The lower wait preserves the stored descent speed. The upper wait clears
it. Placement decodes the wall side once and the engine mirrors the local
hitbox once for both weapon contacts and the platform.

`X3EscanailReviewTests.cs` exercises the 56/55 boundary, native attack
columns, ordinary hit delay, wall orientation, shell pieces and both
120-update waits with missing wall support. Static review only. Special
weapon stun and sustained contact, rider transfer on real maps, occupied
effect slots, rendering and complete frame parity remain unverified.
