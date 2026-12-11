# Persistent player god mode

The reported boss-door regression came from using `Player.Invincible` for two
owners: the user's god toggle and temporary scene protection. The normal door
controller writes that field on entry and clears it on completion. Mirroring
that field in a convar did not make the cheat survive those scene transitions.

`BaseEngine.PlayerGodMode` now owns the session setting. `Player.GodMode` and
`sv_god` both read/write that same value, including trusted C# edits. It remains
available before a player exists and across player replacement. Console snapshots
persist it through the normal live convar getter; there is no special shadow
snapshot setting or setter that restarts the player's immunity timer.

`Player.Invincible` remains the intrinsic gameplay flag with its existing timer.
Doors, capsules, hurt recovery and cutscenes can save/change/restore it normally.
`Player.IsDamageImmune` combines that flag with god and noclip for ordinary damage
and spike checks. Turning god off must not erase a still-valid hurt/scene immunity
period, and saving scene flags while god is on must not latch permanent immunity.

The base sprite damage endpoint exposes a polymorphic `IgnoreDamage` veto for
accepted-contact continuations as well as normal hits. Player uses it for god /
noclip. The base class does not reference the concrete Player type, preserving
the independence of menu/general sprites and their static asset dependencies.
Existing god/noclip capture restrictions are enforced at admission and active
capture updates; enabling god also releases an already-held player immediately.

The camera-relative abyss path now restores the last supported map position and
camera while retaining health and ordinary physics. Moving sprites, spikes and
NoClip do not become recovery anchors. The optional snapshot envelope preserves
legacy Player field order; see [abyss recovery](god-mode-abyss-recovery.md) for
behavior, fallback policy and current validation.

## Verification

- Production `StartBossDoorCrossing` / `StopBossDoorCrossing` unit tests verify
  that the door's flag clears while god and the convar remain enabled. Actual
  damage, including accepted-contact continuation, is rejected. Disabling god
  admits ordinary damage again.
- Separate tests cover capture release/rejection, cutscene flag restoration,
  direct API/convar synchronization, player replacement, cheat reset and console
  state restoration with both cheat settings and independent temporary timers.
- The complete engine suite passes5795 cases, with34 existing skips and no
  failures. The console registry suite passes23 cases. The smoke host builds
  without warnings/errors; Sandbox compilation also passes without copying over
  the user's running application's locked output files.
- The muted production DX9 Penguin room case walks through the imported second
  door at checkpoint2, observes all four door events, introduction/health fill
  and the first ice projectile. It checks god/convar continuity, clears only
  temporary immunity, verifies rejected damage, toggles god off to verify accepted
  damage, then enables it again. Entry/intro/attack take296/201/32 updates.
- The muted mixed-armor X1 capsule player smoke completes all three routes and
  restores persistent god mode alongside a60-frame temporary immunity timer and
  its elapsed counter through a full engine binary snapshot. Entity/RNG
  continuation and sound/sprite/palette cache counts remain unchanged.

```powershell
XSharp.LevelSmoke.exe --penguin 2 --boss-room-god --content-root=<host-output>
```

This fixes the door/cutscene ownership and damage-protection regression. The
deferred Sigma Fortress fatal-error report remains a separate investigation.
