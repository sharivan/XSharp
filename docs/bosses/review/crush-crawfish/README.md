# Crush Crawfish in Shipyard

The optional X3 module binds event `$54` in the ordinary stage 06 arena.
The existing map already carries the dormant event, both doors and the
resource boundary. Re-extracting the level preserves that placement.
The Sandbox loads this fight without opening a ROM.

- [Body logic and animation timing](Timing.md)
- [Wall, floor and projectile probes](Terrain.md)
- [Capture, weapon response and escape](Contact.md)
- [Claw, volley and carrier actions](Projectile.md)
- [Shared atlas and reproducible extraction](Art.md)

## Packaged regression

Run `tests/XSharp.LevelSmoke` on `X3/06.xlevel 2 --crush-crawfish` with
the X3 profile and installed Sandbox assets. The graphics host section of
`tools/Test-Regressions.ps1` runs this case with output muted.

The test clock starts after landing at checkpoint 2. Values below were
observed in XSharp and use the script in `CrushCrawfishSmoke.cs`.

| Update | Observation |
| --- | --- |
| 296 | Second door closed, current boss assigned, player locked |
| 297 | Descent starts at (6336, 1504) |
| 363 | First terrain contact, corrected Y 1703 |
| 438 | Health bar starts filling |
| 504 | 32 HP, input restored, battle music |
| 540 | First dash grabs X |
| 600 | After one held direction and a second window of alternating inputs, X escapes in fall state with one HP lost |
| 708 | Detached claw present. Saving and replaying 52 updates reproduces its return and the observed body, projectile, player, camera and RNG fields |
| 808 | Volley actor present |
| 2749 | Final buster hit |
| 3352 | Single end-of-fight notification |

The test enables GodMode after escaping, times two jumps to exercise
the aerial decisions and places X3 buster shots at the boss to check
damage and cleanup. The low-health reverse dash and carrier have separate
controller and terrain tests. No full-scene movie equivalence is claimed.

## Open validation

- Doppler stage 12 still needs selection among overlapping rematch events.
- Confirm the captured-player artwork, pause rules, special release flags,
  transient effects, projectile ordering and defeat task against consecutive
  reference frames. The host uses the shared dash smoke and boss explosion.
- Static extraction covers all 39 pose entries. Unscripted composite 37
  inherits tiles from pose 17 as documented in the art receipt. A live
  PPU comparison is outstanding.
