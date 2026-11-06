# Optional player weapon simulation

Game content can register player weapon factories and game-wide controllers through `EnemyContentRegistry`. Registration is transactional: a failing module cannot leave factories or controllers behind. A handled factory may return null when its native object pool is full; the core releases the player shot counter and does not create a fallback weapon.

With `UpdatePlayerPhysicsBeforeActors`, `IPlayerUpdateObserver.BeforePlayerUpdate` runs before player input/control and `AfterPlayerMotion` runs after player physics, before pending player weapons initialize. Observers use a stable snapshot. Frozen players do not invoke these callbacks. This allows a game module to capture a firing pose before movement and create its projectile at the completed player position. Each player/weapon still completes physics once per update.

`SnesObjectSlotPool` is a renderer/audio-independent first-free allocator in XSharpShared. It models native 16-bit occupancy and retains slot coordinate fractions on release. Its bounded initial low-WRAM import is allowed once, before any allocations; subsequent simulation uses its own state. Native big actors, weapons and small effects may use separate pool ranges without depending on each other's content assemblies.

These extension points do not themselves establish original-game parity. Content models require original-code review and continuous independent replay comparison.
