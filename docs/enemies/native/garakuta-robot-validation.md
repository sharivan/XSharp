# Garakuta Robot controller validation

The ROM-derived controller milestone resumed after the 2026-11-25 pause and now
passes its complete DX9 integration smoke. It is eligible for local integration;
complete native actor parity is still not certified.

## Implemented and checked

- Original half-pixel pursuit, global-counter retargeting and solid-grid movement.
- Three damage layers with 6/6/10 HP, native recovery delays, two linked returning
  pieces, retry on allocation failure, protected flickering body and reconstruction.
- Separate projectile-04 homing and frozen part poses, with one initialization RNG
  draw per piece. Its target is the previous-update owner position because the
  projectile dispatcher precedes the enemy dispatcher.
- First/second layer ballistic debris reuses the shared debris controller and the
  owner's four original part frames. The terminal break skips that debris helper.
- Shared X2 nonlethal-hit command 20 hex and destruction command 23 hex. Movement
  and reconstruction have no invented action cue.
- Revision-pinned source/data hashes, embedded native animation/helper metadata,
  normal Stage Select/checkpoint capture script and the native combat CSVs.

Seven focused Garakuta checks and shared debris regressions passed (51 tests).
Fixtures compare 1,548 unbroken body records, 312 combat body updates and 71
initialized/active piece records against supplied native contexts. They do not
prove whole-engine, camera, weapon/drop or global RNG parity.

## Runtime integration

The executed DX9 check covers a real buster damage notification, the native
nonlethal cue, each HP layer, owner-specific fragment/linked-piece frame selection,
protected reconstruction, both returning pieces, cleanup, damage after repair,
terminal death and exact destruction-cue counts. A 180-update save-state replay
matches body/part positions, velocities, state, animation and the engine RNG.
The cached audio count stays unchanged throughout gameplay. It does not compare
the engine's global RNG sequence to a complete native stage run or certify pixels.

Run the built `tests/XSharp.LevelSmoke` with an imported X2 `01.xlevel`,
checkpoint `3`, `--garakuta` and `--content-root=<existing sandbox output>`.
The content root reuses regenerated audio rather than copying it into the test.

The earlier smoke incorrectly required the replay to end specifically on layer 1.
A second repair may have started during its 180 updates. The executed revision
instead requires a reconstruction during the replay, settles any subsequent
repair before testing more damage, and counts final hits from the resulting
layer. No production reconstruction logic was weakened to satisfy this assertion.

The resumed run also exposed a pre-existing unimplemented
`FixedSingle.TryFormat`: evaluating interpolated diagnostic text threw before
its assertion could be evaluated. It now delegates to the same decimal value as
`ToString`, with six passing culture/buffer/interpolation checks. This does not
change fixed-point arithmetic or physics.

## Remaining boundaries

Native terrain edge cases, exact damage/drop tables, native streaming and complete
pool/global RNG ordering remain engine adapters rather than certified native
behavior. The current native death explosion still uses the shared engine effect
art. Original part frame selection is checked, not a complete pixel comparison.
Canonical source evidence is in `garakuta-robot-source.json` and
`docs/enemies/native/captures/garakuta-*.csv` in the XSharp repository.
The complete-suite result is recorded in `morph-moth-stage-audit.json`; its known
baseline failures are not concealed by the focused checks.
