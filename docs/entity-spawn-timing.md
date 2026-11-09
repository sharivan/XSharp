# Simulation-side initialization of late effects

Ordinary `Entity.Spawn()` requests remain deferred until the next update.
Content can override `InitializeInCurrentUpdate` to initialize a requested entity
after the current controller pass. Its spawn callbacks, live entity membership,
render-layer membership and partition membership are completed together through
the normal engine initializer. Its controller first runs on the following update.
This makes a newly produced effect's initial pose visible on its birth update
without an extra movement/animation step.

The option is independent of player physics, original object-slot limits, visual
and audio backends. It does not alter the existing player-weapon phase, which
initializes and runs weapons before actor collisions when explicitly selected.
Frozen sprites retain the normal exception filter. An initializer that requests
another spawn cannot recursively extend the current phase: the engine snapshots
the eligible pending list first, leaving the additional request for a later update.

Device-free scheduling tests cover both ordinary and player-first controller
ordering, spawn initialization exactly once, first controller update, render-list
registration, frozen exceptions, nested requests and unchanged deferred effects.
X2's small-object adapters can select this lifecycle independently of the core
player controller. Native slot identity and exact effect animation/graphics still
require their own comparison.

Game modules may additionally register wall-kick, dash-smoke and dash-spark factories through `PlayerEffectKind`.
Registration is optional, scoped to the source game and transactional with the
module's other factories. Returning null handles the legacy request without
creating an extra effect, allowing an independent content controller to own the
original emission phase. Without a registered override, including headless worlds
without a loaded ROM, the existing effect remains available. `Player.WallJumpAge`
exposes the active controller age without requiring content to inspect private
physics fields or select a renderer.

The player stores its optional dash effect through the common `SpriteEffect`
reference. Only the default `DashSparkEffect` receives its legacy animation-state
transition; module effects own their own controller. Absent registrations preserve
the existing smoke/spark factories and lifetime handling.

Optional content can select `UpdateAfterCamera`. Its controller is excluded
from the ordinary actor pass and runs after completed camera movement and event
streaming, with its own priority order and frozen-sprite filter. Pending effects
that also select `InitializeInCurrentUpdate` initialize at the end of this phase.
The phase is callable without devices through the simulation scheduler; the
existing native host currently invokes it from its camera post-think boundary.
The host's broader render/simulation coupling and pixel acceptance are separate
work; this option does not claim to resolve those architectural limits.
