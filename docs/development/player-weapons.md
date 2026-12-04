# Player weapon implementation order

The user requested the following order on2026-12-04. Implement and validate
weapons incrementally; completing all of them in one change is not required.
This priority list does not remove other weapons from the active goal.

| Priority | Game | Weapon |
| --- | --- | --- |
| 1 | X2 | Spin Wheel |
| 2 | X2 | Strike Chain |
| 3 | X2 | Speed Burner |
| 4 | X2 | Crystal Hunter |
| 5 | X3 | Tornado Fang |
| 6 | X3 | Frost Shield |
| 7 | X3 | Gravity Well |
| 8 | X3 | Triad Thunder |
| 9 | X1 | Shotgun Ice |
| 10 | X1 | Boomerang Cutter |
| 11 | X1 | Rolling Shield |
| 12 | X1 | Chameleon Sting |

"Gravity Wheel" in the request is interpreted as X3's Gravity Well. These are
requested priorities, not claims that native firing controllers already exist.
Inventory/menu entries alone do not constitute an implemented weapon.

Deliver each weapon's ordinary and charged behavior, native graphics/palettes,
audio, damage-column binding and relevant terrain/actor interactions, with
explicit validation limits. Preserve optional per-game asset assemblies and
device-independent control logic. Registration, inventory/energy, native menu
selection and console/startup controls must use the shared weapon system.
All required resources must be prepared during level precache.

Reuse existing source analysis and extracted data before starting a new live
original-game experiment. Use small functional tests during delivery; deeper
original-game comparisons can follow without presenting an unverified controller
as complete parity. Merge consistent milestones locally; no push is authorized
by this priority update.

## Spin Wheel progress

See [weapon testing](../player-weapon-testing.md) for console discovery/grants,
selection/energy and startup environment options shared by Demo and Sandbox.

The first source milestone adds a standalone C# player-weapon packet mode to
EnemyExtractor, all27 raw-DMA frame geometries and20 animation selectors, plus
a device-independent charged parent/eight-fragment controller. A subsequent
milestone ports ordinary deployment, fall, drill delay, slope rolling, bounce,
impact slowdown and retirement, with a separate collision protocol. It is not
yet registered for gameplay. Concrete terrain/dust integration, native palette binding,
shared charged-special input, energy/damage/terrain adapters and hosted/replay
validation remain next. See [the source and regeneration notes](../parity/x2-spin-wheel/README.md).

## Deferred Electric Spark investigation

Electric Spark was being investigated before this priority update. It remains
after the list above. No firing controller, assets or registration were shipped.
The read-only X1 USA investigation identified the ordinary actor0C directory
entry at `$80:F6BD` -> `$83:965B`, charged actor15 at `$80:F6CF` -> `$83:A0DA`,
sprite assembly47 and animation selectors0..3. The player request mapping is
`$81:94CE..952F`; ordinary actors use selected-weapon/2+6 and charged actors add9.
These addresses are investigation leads, not a completed port or runtime proof.
Preserve the supported ROM revision from `EnemyExtractor/RomImage.cs` when
revisiting them; do not substitute the charged Rolling Shield actor12.
