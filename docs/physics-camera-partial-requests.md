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

The headless production-engine/controller regression reproduces the old failure (expected requested max X 5632; actual 5382) and passes with the new contract. Coverage includes each changed edge, multiple requests in one update, a later request after interpolation, repeated equal-edge replacement, empty and explicit whole-box requests, crossing the opposite effective edge, legacy observers and stable notification snapshots. The 917-test engine suite passes with supplied X1/X2 ROMs. The first corrected 4,186-input Gap cadence run also matches player motion, camera and RNG; final complete runs of both movies are recorded below after validation.
