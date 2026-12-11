# X1 common explosion slot reservation

The pinned USA source is retained by the regenerable
[Sky Claw packet](sky-claw-controller-source.json). At84:A4AB the common death
helper queues sound23 before branching into84:A463. At84:A467 it attempts the
small allocator82:82D3, then selects effect02 only on success. The allocator scans
1928..1CE8 in32-byte steps:31 entries, first free. No explosion RNG is drawn.

This differs from84:A445, used by the Mega Tortoise bomb and Sky Claw self-blast.
That helper calls82:8321 for regular enemy4A. Its existing deferred sound policy
must not be replaced with the immediate common helper or its small slot budget.

`CreateExplosionEffect` now creates an `X1SmallExplosionEffect` for the common
X1 path. It publishes its reserved index and queues Spawn before any subsequent
debris allocation. Source-game identity chooses the pool even in a mixed-game
stage. X2/X3 common effects and regular4A adapters do not occupy this X1 pool.
An exhausted pool returns no visual; `Enemy.OnExplode` still queues the sound
first and safely handles that result. `NativeSoundGame` may then be cleared to
avoid repeating the cue without losing the separately stored reservation.

The31-entry cap applies only with `UseOriginalObjectSlots`. Normal engine mode
retains the general entity capacity. Pending effects reserve slots, active
effects keep them, and marked removals release them for first-free reuse.

The additional index lives on a derived type, preserving the legacy base
`ExplosionEffect` fields and callbacks. Both types inherit the same precache and
visual implementation. Old snapshots containing the base type continue their
legacy behavior; this does not retroactively assign original slots to them.

Sky Claw pressure tests now reserve the common explosion before the two halves
and six possible chips. With no free slots nothing is admitted, with one only
the explosion, with three the explosion and two halves. Each admitted chip draws
its choice RNG; unadmitted chips draw none. Fragment velocity initialization
still occurs afterward, with two draws per admitted child. The first half is
right-facing regardless of which small index it receives.

The controlled complete host additionally checks the nine reservations after
weapon death and includes occupied indices plus next-free allocation in its
16-update exact save/resume comparison. Both general and native-slot modes are
covered, with muted output and no late audio preparation. Unit checks cover
pending/active/removal reuse, cap opt-in, mixed source games, full-pool sound and
the regular Mega Tortoise exception. See the
[validation receipt](x1-small-explosion-slots-validation.json).

Regenerate source with `tools/parity/extract_x1_sky_claw_source.py --rom <rom>`.
The source tests retain the distinct allocator calls, bounds and cue bytes.
This is not full native-pool parity: unreviewed pool users, retained residue,
regular-slot occupancy and common02 pixel/lifetime precision remain open.
