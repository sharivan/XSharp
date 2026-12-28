# LevelSandbox crash review, 28 December 2026

Each row uses the build and first relevant call from the supplied local
reports. Dates and times are UTC. The original files and process details
are kept out of version control. The last two December 27 exceptions were
wrapped in TargetInvocationException.

| Date and time | Game, stage / checkpoint | Cause | Regression |
| --- | --- | --- | --- |
| Dec 18 21:20 | X1 00 / 1 | Inline rescue dialogue missing on reload | `e35f1b55`, RoadAttackerSpawnTests reloads both dialogues |
| Dec 20 10:27 | X2 00 / 0 | BossDoorSprite created resources with a missing panel | `440200cf`, [door switch checks](../../levels/native-boss-doors.md) and AuthoredBossDoorVisibilityTests |
| Dec 22 02:11 | X2 01 / 1 | Pararoid S-38 child retained a retired chassis | `05946ac0`, X2PararoidS38SmokeTests |
| Dec 23 13:00 | X3 09 / 0 | Queued buster trail dereferenced an expired shot on spawn | `2024509c`, X3BusterTrailTests |
| Dec 27 14:35 and 14:38 | X2 03 and 08 / 0 | Shotgun Ice atlas registration supplied an out-of-range rectangle to SDL | `f8401502`, ShotgunIceSourceTests regenerates and checks the supplied atlas, with managed weapon tests |
| Dec 28 16:42 | X2 09 / 2 | A request for Overlay-5A after the level was sealed, frame 6720 | [Violen](../x2-violen.md), bank 29 CPU test and ViolenUsesPreparedBanksAndReplacesTheStageMusicAtEntryAndFullHealth |

The December 28 issue is independent of the prior Violen sprite report.
Suppressing late-load errors would hide undeclared resources. The change
keeps the shared guard intact. The earlier cases have separate fixes in
the reviewed branch. The Linux run covered managed tests, CPU probes and
the extractor. The Windows door-switch host and the original DX11 and
SDL sessions were not replayed. None of the seven stacks required a
[Windows minidump](../../development/fatal-error-reports.md).
