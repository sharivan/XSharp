# X3 Notor Banger

The local X3 USA image matches the SHA-1 in the existing Notor Banger metadata.
The controller at `$07:884D` samples the signed integer X difference for facing
(`$02:E13F`, ties face right). On the final preparation tick, `$02:DA99` compares
the difference plus 64 to 128 as an unsigned word. The near range includes -64
and excludes +64. The previous absolute fixed-point comparison lost the left
edge and could classify fractional coordinates differently.

A shot event at `$07:8891..88AA` returns through the allocation helper. The
normal support check at `$07:89D4` resumes on the following update. Projectile
02 calls `$02:D58A` at `$04:EAE6` before applying gravity. Its camera-relative
window is [-64,320) by [-64,288). Outside that window it skips motion and
clears the slot through `$04:EB17` and `$02:D933` on the next update.

`X3NotorBangerReviewTests.cs` follows the real windup to the first shot,
checks both launch scripts, facing, muzzle, velocity and position, removes
support on the shot update and exercises both edges of each camera axis.
These are static-source and engine regressions. Live timing and whole-scene
parity remain open.

## Smoke, allocation and impact

$07:88A1 queues sound 58 before either allocation. $07:8A3D requests a
small effect from $02:D859. Only success writes the muzzle table index
to +39. $07:89F9 independently requests projectile 02 from $02:D8DE and
uses that saved index even when smoke was refused. The managed actor
initializes it to zero on spawn. Retention of +39 across different body
occupants has not been verified. The stationary smoke uses the existing
assembly 17 frames. $02:F2CE checks the same terminal flag as the moving
trail but skips its displacement.

With original slots enabled, initialization leaves the shell hidden and
stationary for one dispatch. The 64-pixel lifetime check precedes gravity.
The 32-pixel submission check follows movement. Receiver 02 handles X3
weapons. $04:EB17 emits the explosion on the dispatch after impact and
releases the slot on the following dispatch. The new regressions exercise
both pools independently, retained coordinate fractions, smoke duration,
the two margins and the explosion cue. Original video alignment remains open.

## Placement and support

The importer converts bit zero into `JumpsAfterVolley` and bit seven into
`WaitOffscreenInSameObjectSet`. The legacy placement reader restores both
settings without moving the body. The editor exposes `jump_after_burst` and
`wait_offscreen_in_same_object_set` and preserves the unrelated bits on edits.

- `$07:87B0` saves `$1F18`. The stage object loader at `$00:B20C` uses
  this byte to index the object graphics directory. XSharp uses `ObjectTile`.
- `$07:8802` submits the old position. Outside the 32-pixel margin,
  `$07:882E` holds the actor without advancing actions or animation when bit
  seven is set and the object set still matches. Other placements retire
  silently on the next dispatch. Re-entry resumes the suspended action.
- `$06:BCDD` contains two rectangles with radii 12 and 16. The second
  rectangle uses an eight-pixel side inset. `$07:89D4` checks support
  without gravity. `$04:C17B` probes four pixels below the bottom edge.
  Loss of support selects descent, with gravity starting on the next tick.
  The jump at `$07:88FD` stores horizontal speed 2 and upward speed 4.
  `$07:893C` checks floor, ceiling, then sides after acceleration.

## Ordered contact and defeat

`$02:E15C` indexes five-byte records at `$06:E28E` using event ID minus
one. Entry 08 at `$06:E2B1` loads assembly 04, contact damage 2, HP 9 and
receiver 03. The latter maps the ordinary charged shot to 9 damage, enough
to defeat the body in one hit. The default weapon value is still 8.
`$07:8813` checks weapons before touching the player. Lethal damage skips
player contact and animation. A nonlethal hit still permits contact.

`$07:898A` rolls row 2 (or the weapon override) before requesting four
effects through `$02:D9C0`. Selectors 0C through 0F map to existing assembly
04 frames 13 through 16 with the original facing. The small explosion follows.
The next dispatch releases the body. The managed drop override tracks the
lethal attacker locally instead of every writer of shared `$1F2F`.

The shell at `$04:EAE6` integrates before testing terrain, weapons and
the player or mounted vehicle in that order. Both contact routines test
the previous draw flag at +0E, cleared by `$02:D933`. The new submission
comes last. A rejected player hit permits continued flight.

`X3NotorBangerCombatTests` covers competing contacts, floor reach, draw
flags, suspension, damage and drop thresholds including a full effect pool.
The explicit weapon pass follows the engine's player-first scheduling.
The special response 82 suppresses HP damage. Its complete attack link,
mixed-profile ordering, special surfaces, shared slot residue and rendered
frame timing still need independent verification.
