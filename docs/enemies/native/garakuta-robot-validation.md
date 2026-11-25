# Garakuta Robot work in progress

Work paused at the user's request on 2026-11-25. The implementation is committed
on `feature/morph-moth-enemies`; do not merge this actor milestone into `master`
until its DX9 integration validation is completed.

## Implemented and checked

- Original half-pixel pursuit, global-counter retargeting and solid-grid movement.
- Three damage layers with 6/6/10 HP, native recovery delays, two linked returning
  pieces, retry on allocation failure, protected flickering body and reconstruction.
- Separate projectile-04 homing and frozen part poses, with one initialization RNG
  draw per piece. The target is the previous-update owner position because the
  projectile dispatcher precedes the enemy dispatcher.
- First/second layer ballistic debris reuses the shared debris controller and the
  owner's four original part frames. The terminal break skips that debris helper.
- Shared X2 nonlethal-hit command 20 hex and destruction command 23 hex. Movement
  and reconstruction have no invented action cue.
- Revision-pinned source/data hashes, embedded native animation/helper metadata,
  normal Stage Select/checkpoint capture script and the native combat CSVs.

Seven focused Garakuta checks and the shared debris regression checks passed:
51 tests total. Fixtures compare 1,548 unbroken body records, 312 combat body
updates and 71 initialized/active piece records against their supplied native
contexts. They do not prove whole-engine, camera, weapon/drop or global RNG parity.

The full suite run before the seventh focused check reported 2,385 passed,
24 skipped and 31 failures. The failure names exactly match the preceding
`xsharp-morph-moth-review-full.log` baseline. The suite is not green.

## Resume point

The latest production and DX9 smoke build passed with zero warnings/errors.
The last **executed** DX9 smoke reached real buster damage, layer destruction,
correct debris/linked-piece sprite poses and the 180-update save-state comparison.
It then failed an assertion requiring the actor to end the replay specifically
on layer 1. A subsequent repair cycle may already have started at that point.

The smoke was changed to require an observed reconstruction during the replay,
settle any subsequent repair before the next damage check, and count final hits
from the resulting layer. That revision compiled but has **not been executed**.
This is a proposed correction to the test expectation, not a verified resolution.
If it still fails, inspect the actual body state and both piece arrival bytes
instead of weakening the reconstruction requirement.

Build and run `tests/XSharp.LevelSmoke` with the imported X2 `01.xlevel`,
checkpoint `3`, `--garakuta` and `--content-root=<existing sandbox output>`.
The content root avoids duplicating regenerated audio. Then review the screenshot,
finish the integration/sound/precache assertions, and rerun affected checks before
merging locally. Keep the user's launch settings outside the commit.

Native terrain edge cases, exact damage/drop tables, native streaming and complete
pool/global RNG ordering remain adapters rather than certified native behavior.
Canonical source evidence is in `garakuta-robot-source.json` and
`docs/enemies/native/captures/garakuta-*.csv` in the XSharp repository.
