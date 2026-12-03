# Sigma Fortress I fatal runtime report

The user reported `System.ExecutionEngineException`, HRESULT80131506, while
walking beyond the early Mega Tortoises toward the missing moving-platform gap
section in the imported X1 Sigma Fortress I stage. God mode was enabled. The
managed stack ended in `Box.IsOverlaping`, called through the world collider and
sprite post-think physics pass. The exact sprite and native failure context were
not supplied. Hot Reload involvement has not been established.

The current source path uses managed fixed-point interval comparisons; no
explicit `ExecutionEngineException` or fail-fast call was found in that path.
The last managed frame alone does not establish a collision arithmetic defect.
The runtime's [fatal-error handler](https://github.com/dotnet/runtime/blob/main/src/coreclr/vm/eepolicy.cpp)
can provide a preallocated execution-engine exception to the debugger while
terminating for an internal fatal condition. That is context for collecting
evidence, not a diagnosis of this report. Existing local Sandbox dumps predate
the report and are not evidence of this occurrence.

## Retained controller reproduction

`tests/XSharp.LevelSmoke/SigmaFortressCollisionSmoke.cs` runs a real DX9 engine
with physical output muted and its form hidden. It loads X1/09 checkpoint0,
enables cheats and god through the console and equips X1 legs. It then holds
Right/Dash with34-update jump holds and8-update releases. It preserves ordinary
camera proximity and level-resource transitions, without teleporting the player
into the test section. Every entered frame is flushed to stdout with player
position, velocity, invincibility, noclip and the active entity types/indices.

```powershell
XSharp.LevelSmoke.exe <levels>/X1/09.xlevel 0 --sigma-fortress-collision --content-root=<host-output>
```

The cold-process run reached X1253.109375 after520 controller updates, with
invincibility on and noclip off, followed by180 neutral updates. Mega Tortoises,
their bombs and Jammingers were active. It did not reproduce the fatal exception.
This does not establish that the user's crash is fixed or that the platforms
and native stage behavior are implemented correctly.

Two optional switches extend the same reproduction:

- `--sigma-cycle-levels`: load X1/08, X2/04, X3/01 and X1/09 in the same engine
  through `LoadLevelPackage`, advancing300 neutral updates after each load.
- `--sigma-force-gc`: force blocking compacting generation2 collections every16
  route updates. This is a diagnostic workload, not native SNES behavior.

Mount the three optional data assemblies with repeated
`--asset-package=<XSharp.Assets.Xn.dll>` arguments for the multi-game case.
The combined level-cycle/forced-GC run also passed: it reachedX1253.421875
after562 route updates and36 forced collections, then completed180 neutral
updates with the current player alive at(1256.87890625,2463.08984375), invincible
and without noclip. The host build had no warnings/errors. Neither reproduction
was run inside the user's Visual Studio debugging session.

Keep stdout/stderr from the matching executable build. The user's requested
demo, starting before the tortoises, remains the next reference for reproducing
the exact action/configuration sequence. Do not label the fatal error repaired
without reproducing its cause and validating the corresponding change.
