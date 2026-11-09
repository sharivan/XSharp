# Preserve pending destinations in partial camera requests

## Reproduced regression

The complete Gap verification on `cb4a470` exposed an optional native-camera regression. Requested maximum X first differs on 557: the original keeps 5632 while XSharp replaces it with intermediate effective value 5382. Effective bounds then differ on 558, camera position on 559, X's position on 605 and stored velocity on 636. The historical reports remain in [complete motion verification](physics-demo-motion-verification.md).

`BaseEngine.UpdateCameraConstraintsBox` starts from the currently published world box and updates only edges specified by a level trigger's extensions. The native policy publishes effective limits while a separate requested target may still be farther away. Receiving just the recomputed box lost that distinction for every untouched edge. This is request composition, not fixed-point rounding or a player impulse change.

## Generic request contract

`CameraConstraintRequest` carries the explicit Left/Right/Top/Bottom world-edge values and a `CameraConstraintEdges` mask. `SetCameraConstraints` determines the mask in the same loop that applies the actual constraints; ignored diagonal vectors affect no edges, and `(0,0)` retains the existing right-edge semantics. A snapshot of observers receives the same immutable request even if another observer republishes an effective box.

The original `OnCameraConstraintsRequested(Box)` method remains supported. The new interface method forwards to it by default, preserving existing observers and ordinary immediate-box behavior. The shared engine contains no X2-specific policy. No new serialized engine/player state is introduced.

Explicit edge scalars matter in addition to the mask: a valid new minimum may lie beyond the current effective maximum while remaining inside the previous requested destination. `Box.Left/Right/Top/Bottom` normalize reversed corners, so they cannot represent that intermediate request faithfully. The request retains directed edges until the policy merges them; its `Bounds` property supplies the existing box view for ordinary observers.

## X2 composition and phase

The optional X2 controller merges only the edges marked as changed. Untouched edges come from the newest pending request in the same update, or from the committed requested destination. They never come from interpolating effective bounds. Repeated equal-edge requests still replace that edge; empty requests replace none. Explicit whole-box requests remain full replacements.

The existing phase is preserved: follow and clamp with old effective limits, advance toward the previous requested target, then commit this update's newly composed request. Effective limits are republished separately. Existing pending-request state is serialized as before; the transient request descriptor adds no snapshot fields. Native camera transitions remain opt-in, independently of player physics and the default held-Dash extension.

## Regression coverage

The headless production-engine/controller regression reproduces the old failure (expected requested max X 5632; actual 5382) and passes with the new contract. Coverage includes each changed edge, multiple requests in one update, a later request after interpolation, repeated equal-edge replacement, empty and explicit whole-box requests, crossing the opposite effective edge, legacy observers and stable notification snapshots. The 917-test engine suite passes with supplied X1/X2 ROMs. The final complete movie results follow.

## Complete validation after correction

The final implementation is committed as `dc363e8`; the tested engine module is `8150e1ef-248f-4442-be38-6bd9acaae219`. It was compiled before committing the change, on base `7c9d49f`; archive hashes pin the exact compiled source. Four complete fresh runs and independent audits include all low engine fractional bits and exclude the aligned frame zero from input-result percentages.

| Movie | Mode | Exact position results | Exact velocity results | First position / velocity difference |
| --- | --- | --- | --- | --- |
| Gap Jumps.bk2 | Autonomous | 2184/4186 (52.17%) | 3495/4186 (83.49%) | 2185 / 2185 |
| Gap Jumps.bk2 | Native-cadence diagnostic | 4186/4186 (100.00%) | 4186/4186 (100.00%) | None / None |
| Stag Final Climb.bk2 | Autonomous | 215/3487 (6.17%) | 3290/3487 (94.35%) | 216 / 216 |
| Stag Final Climb.bk2 | Native-cadence diagnostic | 3487/3487 (100.00%) | 3487/3487 (100.00%) | None / None |

Both cadence-assisted runs match every player position, stored velocity, observed acceleration, camera coordinate/derivative and effective/requested limit. Gap also matches RNG seed/call count and the mapped enemy/effect/animation audits. Full-scene/autonomous acceptance remains false: Gap's first remaining autonomous difference is 2185 and Stag's is 216; Stag's diagnostic RNG difference remains 223. The correction removes the camera regression without implementing native CPU pacing or new enemies.

All four 20-update engine snapshot checks pass: Gap from 556 (across the original failure), Stag from 1272 (its pending-boundary crossing). The [numeric before/after window](parity/gap-camera-request-fix-observation.json) pins native and engine CSV/WRAM hashes. Source movie/ROM provenance is unchanged. Both native-camera opt-in and the default enabled held-Dash ground-jump extension retain their existing configuration; comparisons explicitly disable that extension.

The current reports/audits are linked by the shared progress register; each has a verified portable archive with original raw measurements, full comparison CSVs/timelines, independent audit, tool/source snapshots and these notes. The preceding [cb4a470 verification](physics-demo-motion-verification.md) remains historical evidence.
