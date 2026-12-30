# Crash and load checks

The six crash reports came from two builds. The four named X2
occurrences and their recoverable boundaries are described in
[the X2 recovery notes](x2-sandbox-recovery.md). The other two have
separate causes.

* A18. During the player weapon pass the intro armor could take
  lethal damage and release its passenger. The same visit then tried
  to use the missing combat controller. The original at `$83:CFCB`
  restores 48 HP. The hit impulse uses at most the remaining HP.
  The host now restores health before ordinary destruction and ends
  the visit if an event handler explicitly removes the actor. Nine of
  22 checks failed on the original host. All 22 passed after the fix,
  including the carrier, flash, rescue and explicit-removal controls.
* B172. Ordinary allocation tracked aircraft owners even when the
  slot address was zero. Death skipped the release in that case.
  The carrier could reuse the same entity index while the old owner
  was still registered. The new release test checks the actor role.
  The ordinary packaged intro reproduced the failure before the change.
  All 18 intro controls passed afterwards, including both allocation
  modes through player control. The ordinary camera ended at
  (2560, 1024) with the player at (2656.5, 1199).

The level selector used to show only the reflection wrapper and did
not publish the exception. A failing selection now shows the inner
exception type and message. **Details** includes the selected game,
stage, checkpoint, variant and stack. If the previous level cannot be
restored, both exceptions survive. The console and local log receive
the error while the modal window is still open. The default log folder
is `%LOCALAPPDATA%\XSharp\Logs`. Keep these logs private.

The dialog handler was exercised with a wrapped error before and after
the change. It now shows the underlying data error, emits one console
entry and one log entry and permits a retry. The four local logging
tests passed and the WinForms selector and smoke test compiled against
the Windows references. The actual Windows dialog and graphics driver
have not run here.

The silent package host loaded X3 stages 00–13, including Gravity
Beetle checkpoint 1 and the nominal checkpoint 0 on the others.
It also went from the default Doppler II route to Vile alive and
back. This exercises the catalog, loading and initial logical updates
with memory textures. The [later session](#session-with-a-missing-victory-cue) supplies
additional evidence about the earlier selection failures.

For B174, all seven Blizzard Buffalo placements for ID `$23` were
checked against the module. Rows 81, 82, 83, 85 and 88 carry subtype
2 and start on foot. Rows 84 and 91 carry zero and mount the vehicle.
All five foot rows failed before the subtype registration. The seven
rows passed after the correction. An ejection still comes from vehicle
destruction. The precise row shown by the user is unknown.

## Session with a missing victory cue

[R49](field-reports-2026-12-29.md#r49-new-levelsandbox-session-and-crash-b196)
covers one process on `bbbfb700`. The first error in the session log
was at 22:10:15 UTC on 29 December. The separate crash log records
22:34:23 UTC. The minidump one second later has the same process ID
and lists the X1, X2 and X3 asset assemblies. It has no exception
stream. The managed stack and exception below come from the crash log.
All diagnostic files remain private.

### X1 stage 08, checkpoint 2

At frame 67,498 Chill Penguin notified the game manager of his defeat.
`BeginBossVictory` called `PlayVictorySound` before scheduling departure.
The X1 sound dictionary lacked `Boss Defeated` and threw
`KeyNotFoundException`. The earlier level selection errors did not end
the process.

The shared boss declaration used to run once per engine. Preparing an
X2 or X3 boss first selected command `$24` for that game's bank. Loading
X1 later reused the completed declaration, leaving the X1 victory cue
unprepared. Both orders reproduced the exception before the fix. The
boss declaration now runs when needed in each level, reusing previously
decoded sounds. The X1 exit can proceed if only the optional victory
file or its cache key is missing. The host emits a single warning to the
console and local log until a successful precache. A missing decoder or
an invalid audio file remains a load error.

The tests exercise the timed sandbox exit, verify the 390-tick delay
and advance the counter. They use the victory handoff without replaying
the entire fight. The strict X1 walk to center has separate tests.

### Earlier level selections

The session contained eleven failed reads of eight distinct banks.
The remaining four errors followed the failed Crawfish load.

| Game and stage | Checkpoint and variant | Unavailable bank or duplicate |
| --- | --- | --- |
| X3 Blast Hornet | 0 original and Beetle defeated | `ShaftLift.bin` |
| X3 Gravity Beetle | 0 original | `ShaftLift.bin` |
| X3 Volt Catfish | 0 original | `GravityWellPlatform.bin` |
| X3 Crush Crawfish | 0 original | `CrawfishDebris.bin` |
| X3 Neon Tiger | 0 automatic | Hamma Hamma palette |
| X3 Doppler I | 0 original and Bit and Byte destroyed | Hamma Hamma palette |
| X3 Doppler II | 0 Vile alive | Hamma Hamma palette |
| X3 Doppler III | 0 automatic | `DoctorDoppler.bin` |
| X3 final | 0 automatic | `DopplerHatch.bin` |
| X1 Launch Octopus | 0 automatic | `LaunchWhirlpool.bin` |
| X1 Storm Eagle | 0 automatic, twice | `Airport.Programs.bin` |
| X1 Spark Mandrill | 0 original | `ThunderSlimerPalette.bin` |

The local clean build supplied all eight banks. The dump cannot establish
the contents of the specific packages on Windows. To test the missing-bank
case, the silent host withheld generated object banks from the mounted
profiles. All thirteen original stage and checkpoint checks then failed.
The X1 object and X3 enemy modules now supply the same banks as the
profile builds. Explicit mounted packages retain precedence, including
an explicitly declared resource whose stream fails to open. A required
resource that no provider can supply still aborts that selection.

Hamma Hamma registered its palette before requesting the separate
Crawfish floor fragments. Failure left the action incomplete and its
palette registered. Repeating the action then failed on the name. The change resolves
the independent dependency first. The duplicate-name check stays in place.
A one-read failure now allows Buffalo to be restored, Crawfish to be
retried and Tiger to be selected, each with a logical update.

`SandboxStageRecoveryTests` compares the eight fallback banks byte for
byte with the generated fixtures. It tests individual stage starts and
the fifteen selections in log order followed by the X1 victory handoff.
The latter is a stress test. The log records errors only and does not
identify every intervening successful selection. Extra controls cover
Beetle checkpoint 1, Vile Mk-II stage 09 and both Doppler II routes.
The selector's stage 11 uses internal stage 14 for the Vile-alive route.
The new log does not name stage 09 or Beetle checkpoint 1. Their earlier
Windows failures cannot be attributed to a specific exception from this log.

```sh
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~SandboxStageRecovery|FullyQualifiedName~BossMusic|FullyQualifiedName~LocalWarningLog|FullyQualifiedName~EnemyContentRegistry'
```

Rebuild the host and its project references together. On Windows, check
the level selector, the audio device and the end of the fight after
switching from X3 to X1. The tests here use memory textures and silent
streams. They do not exercise the Windows device drivers.

### Switching to Gravity Beetle and Vile during play

The [live selection regression](../../../XSharp.Tests/SandboxStageRecoveryTests.cs)
uses a single sandbox per allocation profile, with the optional object
banks absent from the mounted profile. The selector's level manager
loads Buffalo, then switches without restarting. Each stage must finish
teleporting, land, unlock input and advance X to the right within twelve
updates. Being alive for the first time was an insufficient check. In
the initial probe every stage reached that state on update 274 while
still in `SPAWN`.

| Selection | Internal stage | Checkpoint | First grounded input in the probe |
| --- | ---: | ---: | ---: |
| Buffalo | 2 | 0 | 294 |
| Gravity Beetle | 3 | 1 | 296 |
| Tiger | 8 | 0 | 294 |
| Vile Mk-II | 9 | 0 | 296 |
| Doppler II with Vile alive | 14 | 0 | 296 |
| Vile Mk-II again | 9 | 0 | 296 |

Both profiles completed all six entries, including the return from the
internal stage 14 variant to stage 9. Update indices begin at zero.
The probe measured X moving two pixels on all twelve entries. The test
requires forward progress without fixing a speed. Direct starts at
Gravity Beetle checkpoint 1, Vile and the Doppler II variant also passed.
This exercises the actual package switch and player controller using
silent streams and memory textures. The two earlier wrapper messages
still cannot identify the exceptions from the Windows runs.
