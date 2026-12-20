# Contact triggers and logical controllers

## Building a contact volume

Set the entity origin and Hitbox in the level editor. The four contact volumes
below use Activators flags. Player (1) is the default. Add Enemies (2) or
OtherSprites (4) to include other sprites. AllSprites (7) combines the three.
Non-sprite logic entities do not activate a volume.

The first eligible overlap counts even when it lasts a single update.
Connect OnTrigger to the desired input. TriggerEvent is the same signal for
existing projects. Use one spelling per connection. StartTriggerEvent and
StopTriggerEvent describe contact boundaries, including contacts where the
action could not run. Disabling clears contacts without synthesizing exits.
StartDisabled defers contact detection until Enable. Disable and Toggle
are available at runtime. Enabling a volume with an occupant inside begins
a new contact on the next check.

| Editor class | Behavior on contact |
| --- | --- |
| `trigger_once` | Fires once per spawn and disables itself. The caller remains available for queued outputs. Enable cannot replenish a consumed activation. |
| `trigger_multiple` | Fires on entry and while occupied. Wait in seconds defaults to 0.2 and is shared across occupants. Leaving and returning cannot shorten it. Zero allows one activation per update. A negative value allows only the first activation. |
| `trigger_hurt` | Applies Damage (default 1 HP) on entry and at DamageInterval (default 0.5 seconds) for each occupant independently. Armor and immunity apply. OnTrigger requires an actual loss of health. Leaving clears that occupant's timer. |
| `trigger_teleport` | Attempts once per entry. Target selects the first matching entity and takes precedence over the optional Destination vector. A missing or invalid destination logs one warning per instance and produces no successful activation. |

Intervals round up to whole simulation ticks with a minimum of one tick.
These rules apply to the four authored volumes above. Camera locks, splitters
and other specialized triggers retain their own activation rules. A boss door's
Toggle continues to operate the door.

## Teleport example

Place `info_teleport_destination` at the intended exit and give it the
targetname `upper_exit`. Set Target on `trigger_teleport` to `upper_exit`.
The marker has no solid geometry. Alternatively leave Target empty and
set Destination to a world position such as `{"x":210,"y":110}`.

The actor's current and previous origin both become the exit position.
PreserveVelocity defaults to false, clearing the sprite's velocity and external
velocity. A mounted player is skipped to avoid separating the rider from the
vehicle. The map author is responsible for a clear exit and any camera changes.

## Controller checks

* `logic_gate` evaluates AND, OR, NOT (input A), NAND, NOR, XOR and XNOR.
  Loading properties updates the result silently, even when disabled.
  Runtime SetValueA, SetValueB and SetMode evaluate and emit the matching
  result when enabled. GetValue publishes OutValue.
* `logic_branch` and `logic_switch` retain the configured value even if
  disabled during loading. `logic_lineto` inherits the line controller.
* Disabling a splitter discards the remembered side of each occupant.
  A checkpoint splitter can restore its previous checkpoint, tile and
  palette selections and camera bounds only if it saved a checkpoint during
  the outbound crossing and its destination is still current. An initial
  return crossing or a missing checkpoint cannot clear progress.

## Regression scope

`XSharp.Tests/VolumeTriggerTests.cs` checks registration and unambiguous I/O
names for concrete entities in the engine's Logical and Triggers namespaces.
It also exercises contact behavior, level loading, output delivery and logic
gates. `XSharp.Tests/VolumeControllerTests.cs` covers checkpoint direction,
camera intro movement, blend crossings, the destination marker and binary
state restoration. Schema checks alone do not exercise every gameplay path
or establish original-game parity.
