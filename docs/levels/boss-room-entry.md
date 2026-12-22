# Boss entry without a direct-ROM runtime

The initial standalone integration retained `romLoaded && Boss != null` in both
`BaseEngine.StartBossBattle` and `StartSigmaBossBattle`. Production asset hosts
intentionally keep `romLoaded` false. A boss door therefore completed its full
animation and crossing, but never scheduled the boss spawn. The player remained
input-locked in the arena.

The ordinary door first looks for a placed rematch at the current camera
position. A rematch borrows the encounter slot and gives it back on defeat.
Otherwise the registered boss controls entry. Most legacy introductions wait
64 updates, Penguin waits 59, and room-owned introductions schedule a spawn
on the next update with their own music timing. A repeated door notification
leaves the active introduction and its timer intact. When no encounter takes
ownership, the closing door releases the player's controls. The specialized
Sigma entry retains its separate music and timing.

## Source-availability audit

The remaining `romLoaded` branches in the engine handle decoder-specific loading,
VRAM/palette reconstruction, legacy source restoration, legacy stage music and
ROM checkpoint positions. Asset counterparts use package graphics, imported
checkpoint data and authored `OnLoaded`/`OnReady` callbacks. Resource selector
setters already dispatch to package snapshots before the optional decoder.
Boss registration and defeat callbacks also work through both legacy factories
and `CreateBoss<T>` for optional modules. No additional boss-entry gate on direct
ROM availability was found in the core or current optional boss modules.
Historical `LOAD_ROM` save-layout guards are a separate compile-time compatibility
convention; they are not used to decide whether an asset-backed boss may start.

## Validation

`BossMusicTests` now exercises every concrete, parameterless boss type present in
the core and optional X1/X2/X3 assemblies with `romLoaded` both false and true.
Tests check intro selection, battle and introduction flags, the delayed
callback, its target, repeated entry and missing bosses. The door handoff
tests also check the return of player input in an empty room. Registration
and scheduling alone do not certify combat for unfinished actors.

### Changing maps and restoring a pending encounter

Unloading a level discards its boss reference, delayed action, gameplay
freeze and sprite freeze without executing callbacks. A new level can reuse
the same entity indices. It must never run the previous level's spawn or
release callback. Snapshot loading reconstructs the saved references,
exceptions and timers after preparing the package.

The packaged `X1/11 5 --boss-handoff` test walks to the last door from
checkpoint 5. It saves during opening and verifies that a fresh reload
cancels the freeze while restoring the snapshot resumes the crossing.
After admission it repeats the check for the scheduled spawn and asserts
that only the restored actor receives it at the saved deadline.
This checks engine lifecycle, without asserting a native delay for D-Rex.

The scripted DX9 runner starts the embedded Penguin at checkpoint 2, walks right
through the actual imported second-door trigger, observes opening/crossing/
closing/closed events and waits for the real introduction and first projectile:

```powershell
dotnet run --project tests/XSharp.LevelSmoke/XSharp.LevelSmoke.csproj -- --penguin 2 --boss-room --capture=C:/Evidence/penguin-boss.png
```

Before the fix, all four door phases completed but `BossBattle` stayed false.
After the fix, entry took 296 updates, the introduction/health fill 201 more,
and the first ice projectile appeared 32 updates after the controls were released.
The boss was visible with 32 HP, and the selected tracks were `19 - Boss Intro.mp3`
then `20 - Boss Battle.mp3`. The scripted host honors its checkpoint argument and
uses explicit inputs instead of the user's live keyboard.

![Penguin room after introduction and first attack](penguin-boss-room.png)

The independent Bosspider room probe now loads the imported Sigma Fortress I
asset, with no direct-ROM runtime. It also checks full second-door entry, visible
boss, health fill, fortress music, a complete descent/vulnerability/retreat cycle
and 180 updates of exact state-restoration continuation:

```powershell
dotnet run --project tests/XSharp.BosspiderSmoke/XSharp.BosspiderSmoke.csproj
```

These are source-independent lifecycle checks, not a certification of full-game
or original-console parity.

## Demo and sandbox victory return

After Penguin's defeat, the single-stage demo keeps the existing explosion,
victory music, delay, victory pose, upward teleport and 60-update black fade.
At fade completion `GameManager.OnPlayerTeleportCompleted` chooses the destination:
`DemoGameManager` reloads its authored initial level at checkpoint zero.
`LevelTestGameManager` restarts the currently loaded sandbox map at checkpoint
zero, including maps selected with F8. The base policy still reloads the
current checkpoint, and a campaign may override it to open stage selection.
Lives and session data are preserved. Death and respawn follow a separate path.

Fresh level teardown also clears `BossBattle` and `BossIntroducing`. Restoring
a saved battle still restores its serialized flags after the level is prepared.
No new state fields or schema version are introduced.

The integration probe applies a controlled lethal hit through the damage pipeline
after observing Penguin's first attack, then runs the real defeat/exit/restart:

```powershell
dotnet run --project tests/XSharp.LevelSmoke/XSharp.LevelSmoke.csproj -- --penguin 2 --boss-victory
dotnet run --project tests/XSharp.LevelSmoke/XSharp.LevelSmoke.csproj -- --penguin 2 --boss-victory --campaign
```

The sandbox regression `sandbox-victory-after-map-switch` starts on Armadillo,
loads Penguin at checkpoint 2 using the selector's package loader and checks
that the victory returns to Penguin at checkpoint zero. The demo must also
return to checkpoint zero even when the probe initially starts at checkpoint 2.
The campaign check must retain checkpoint 2 and its completed-stage record.
All three checks verify victory music, teleport, unchanged lives, a fresh
player and unspawned boss, cleared battle flags and released controls.
The demo and sandbox both restarted at `(128,1183)` with camera `(0,1024)`
after 1,454 updates from the lethal hit. The campaign retained checkpoint 2
and its stage-completion record.
