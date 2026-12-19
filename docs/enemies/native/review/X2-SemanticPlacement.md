# X2 placement and Tubamail routing

The supplied USA image matches the four SHA-256 ranges in
`direct-control-source.json`. The registration tests enter through
`X2EnemiesModule` and check placement, spawn and behavior with an empty
runtime `Subtype`.

- **Barite Laser (2D)** uses bit 6 for facing and the wall probe
  (`$07:DEE2`, `$07:E07E`), bit 0 for the fixed-height firing cycle
  (`$07:E093`) and bit 7 for carrier mode (`$07:DF0E`). The 32 direct
  placements in the supplied X2 levels use 00, 01, 40 or 41. Probe 2C can
  create mounted lasers at `$07:DE40..DE98`. A mounted request without a
  live carrier is removed. This review does not connect Probe spawning or
  verify the initial carrier firing delay.
- **Morgun (1F)** imports the initial facing from bit 6 at `$02:B956`.
  Level 04 contains four left and two right placements. The flame's source
  angle belongs to projectile control. Subsequent native sprite flag
  restoration and combat timing remain outside this placement review.
- **Gas Pipe (30)** calls `$02:CC58` at initialization. Its two orientation
  bits are translated separately. Level 04 contains eight examples of
  each horizontal orientation. Vertical inversion is covered with synthetic
  input to retain the existing adapter.
- **Tubamail S (57)** initializes at `$08:F79E` without a direction parameter.
  It clears the child variant at `$08:F855`. Object **58** dispatches to
  ascent or descent at `$08:F921`. In `08.xlevel`, the seven independent
  type 3, ID 58 (hex) events select descent, at indexes 67, 68, 75, 94,
  96, 98 and 107 of `events/native.json`. Only this independent variant
  gets a placement route. The child continues to share the generator sheet.
  The increment at `$08:F845` and the cleanup test at `$08:F9F5` exclude
  descending placements from the generator limit. Counting active rising
  children remains an approximation of the global counter on allocation
  failure and destruction.

These checks do not establish full scene or live timing parity.

## Additional placement programs

The following controllers also use named properties supplied by the factory.
When a binary snapshot is read, these five programs and the Barite Laser,
Morgun, Gas Pipe and Tubamail child controllers now import missing placement
options from the old numeric field. Explicit configuration values take
precedence, including false and zero. The reader clears the numeric value
on the actor and in its respawn parameters without reapplying map coordinates.
The generator (57) ignores placement input. Its child (58) previously used
bit 0 for descent. External constructors should still supply named properties.

`X2LegacyPlacementTests` covers both locations of the numeric value, preservation
of explicit options and live coordinates, another save, and a respawn reset.
The fixture uses synthetic actor snapshots. It does not certify unrelated
fields or historical whole-scene saves.

- Cannon Driver uses `Deployment`. Introductory and unsupported entries
  stay idle. Stationary and AlternateStationary select different lights.
- Pararoid V1 sets `StartFacingRight` from bit 6 to choose the initial
  signed half-pixel velocity. Subsequent tracking can reverse direction.
- Pararoid S-38 uses `Entrance` for Assembly and Underground. A matching
  stage, revision and position are also required. Attachment and debris
  identifiers are independent of this choice.
- Refleczer uses `StartFacingRight` and `MountedUpsideDown` for the two
  mount reflections. `BaseAim` selects up or down before reflection.
  Unsupported values above 7 still fail at activation.
- Slidame uses `EncounterLayout` for five field programs. Rows 2 and 3
  have equal rise distances but different resets. An unknown layout uses
  row zero movement without allowing the Intro terrain reset.
