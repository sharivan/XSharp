# Entity-owned player capture

Optional content can temporarily own X's position without depending on a
renderer, audio device, vehicle implementation or a particular enemy module.
This supports source-derived encounters such as Gulpfer's suction/swallowing
sequence, while leaving their timers, damage and original-game rules in content.

```csharp
if (player.TryCapture(this))
{
    // The captor decides when to hide X and when weapons become available.
    player.SetCapturedPose(this, Origin, hidden: true, allowWeapons: true);
}

// Release at the current held position, with a game-authored launch impulse.
player.ReleaseCapture(this, new Vector(0, -4));
```

`TryCapture` accepts one live owner, rejects ownership conflicts and unavailable
player states, and saves the player's animation/state, velocity, visibility,
static flag and collision/touching flags. While held, ordinary player movement
and physics stop. Static control also prevents moving solids from carrying or
pushing the held player. Physical/demo keys remain available to the captor for
struggle or escape decisions.

`SetCapturedPose` accepts only the current live owner. Visibility and permission
to use weapons are independent: a hidden player can still use the current
buster/special-weapon controller. The normal weapon, charging and shot-duration
statements were extracted verbatim from `Player.OnThink` into shared helpers;
captures use the same selected profiles, capacities, charge thresholds and ammo.
Charging effects follow the capture's visibility and recover their previous
visibility when released. Pause input remains available. The API keeps existing
`InputLocked` policy under its original owner instead of using it to suppress
both weapons and movement.

`ReleaseCapture` restores the saved flags and state at the current position.
Its optional velocity replaces the saved velocity. Owner removal, debug no-clip,
death and respawn also clean up ownership, preventing an invisible or immobile
player after an encounter ends. The captor should separately detect loss of its
ownership and clear its own interaction state. Explicit game-authored damage
remains possible; capture does not grant invincibility.

Capture ownership, pose flags and pre-capture state are serialized with the
player; the owner is a factory entity reference. Capture operations themselves
do not allocate gameplay entities, draw random numbers or load assets. Permitted
weapons use their existing precache declarations. New members/helpers are
appended after existing player members to avoid shifting legacy generated
callback method ordinals. Compatibility with every historical external demo
file is not certified by this API change.

The headless cases cover control suppression with preserved keys, exclusive
ownership, flag/velocity restoration, owner loss, no-clip, death/new-life cleanup,
independent special-weapon input/ammo, and unchanged RNG/entity counts. The DX9
`XSharp.LevelSmoke --player-capture` path additionally exercises real normal/full
charge buster input, hidden pose, engine save/restore continuation, release,
owner removal and prepared sound reuse. This generic API does not itself enable
Gulpfer's native AI; its complete actor adapter remains a separate milestone.

The final focused run passed 313 checks with no failures/skips. The DX9 smoke
passed with each of the X1, X2 and X3 player/physics/buster/common-audio profiles,
including pause/resume and complete engine save/restore. See
[player-capture-validation.json](player-capture-validation.json) for scope and limits.
