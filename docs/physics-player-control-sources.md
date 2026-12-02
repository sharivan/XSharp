# Player scene-control sources

`IPlayerControlSource` lets an entity own a player's movement/weapon-control
update without coupling player physics to a particular scene. The engine selects
the last live owner whose `ControlsPlayer` returns true; only that source's
`AdvancePlayerControl` is called. Ownership queries must not advance simulation.
Capture, mounted vehicles and Giga Crush retain their existing priority. NoClip,
spawn, teleport, damage and death bypass scene ownership.

`PlayerControlFrame` separates the controller's stored `Velocity` from this
update's requested `Motion`. For example, a waiting actor can retain a nonzero
speed while deliberately requesting zero displacement. A controller that updates
gravity itself can return its already integrated motion without receiving a
second gravity step. World/solid sweeps and external movement still constrain or
contribute to actual movement; this API does not enable NoClip.

The selected controller also owns the logical `Pose`. `ResetMovement` clears
ordinary jump/dash preparation on entry. Collision events and landing hazards
remain active, but the scene owns its landing animation/sound. After physics,
stored speed and pose are retained unless damage/death interrupted control.
`LastVelocity` retains the speed from before the controller update, including
after entry reset or collision processing, so acceleration diagnostics remain
meaningful. Pausing does not advance the source or consume requested motion.
Removing/deactivating an owner returns control on the next player update.

An owner is responsible for its input replacement, invincibility and lifecycle
policy, just as with `IPlayerInputEffect`. This API does not silently grant
invulnerability or alter the physical/demo input stream. Native original-game
controllers may retain explicit state for a deferred request and release rather
than changing the player in the requesting actor's update.

The prepared motion/pose fields participate in ordinary player serialization;
the entity's own controller state must also be serializable for save-state
continuation. The protocol does not require a renderer, sound output or ROM.
Headless production-player checks cover all four physics profiles, independent
speed/motion, retained previous speed, ordinary map collision, owner ordering and
removal, NoClip's normal turn behavior and paused-controller clocks.

`ArmorCapsuleX3` now uses this protocol for native player wait action1E. It
requests entry in the actor pass, advances wait motion in the player pass and
retains the action00 neutral update on release. See
[the source investigation](parity/x3-player-wait.md) for retained instructions,
speed/motion distinctions and the remaining original-game parity boundaries.
