# X2 Morph Moth controller

The supplied USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Its event dispatch maps 3B to `$03:AA8D` and 4B to `$29:8820`.
The cocoon explicitly creates 4B at `$03:B29E`, transfers its current health,
sets the integer X low byte to 80 and retires. One controller retains both
lifetimes. The [stage adapter](morph-moth/README.md) changes presentation once and retains the same boss and HP display.

## Evidence and order

- `$03:AAA5..ABB3` checks `$08:E2DF` (stage 12) before bit 6 of `$1FBF`.
  Only the ordinary cleared stage skips entry. The 96 descending movements
  create twelve link requests. A separate update starts the health meter.
  Raising HP to 32 and entering the fight are two updates apart.
- `$03:ABB4..B029` dispatches swing, release, ground roll, thread retrieval
  and spin. `$03:B4AC..B4F7` accelerates toward the angular midpoint and
  adds a signed boost after a crossing. The first seven crossings precede
  the random counts. `$00:D919`, `$00:D93A` and `$00:D9AF` establish
  acceleration before movement, with upward speed subtracted from Y.
- At the beginning of an active update, HP below 12 or scale below 0A10
  requests transformation. A lethal cocoon hit takes the immediate branch.
  `$03:B05D..B2D0` gives the shell a minimum of twelve HP. Landing,
  a thread signal, 127 movements, eight roof pairs and a 120-update delay
  lead to 4B. Health above twelve can carry through an early scale change.
- `$29:8834..8CBF` supplies moth loading, flight alignment, script-gated
  dive, wall decisions, stun and beam. Tile code 33 or higher bypasses
  the random branch. Beam motion occupies 47 of 48 updates. The angular
  damage test at `$29:8E45` excludes the lower endpoint and includes the
  upper. The sixteenth beam update ends the ray before damage.
- `$29:8CC0..8D95` and `$2A:BFCB` separate the motion gate, landing,
  burst and final completion. StageClear represents the normal 1FBF/1F36
  update. RematchClear represents the 08:E2F1 service and bit 0 of 1FD9.

## Host contract and limits

Call Advance once per scheduled actor update. Inputs use whole-pixel player
coordinates and signed 8.8 release velocity. X, Y, anchor and corrected
positions are 24-bit coordinates in 1/256 pixels. Supply the link sample
during swings, the projected release vector at detachment, and the previous
wall bits on StartChange. Contacts and optional corrected positions on motion
updates describe the post-move terrain result. Supply ThreadLength once the
thread service signals readiness. A missing value leaves the body waiting.
Scale is the externally modified cocoon scale. Random is the next generator
low byte. Commit the draw only for ReadRandom. AimAngle uses the native
512-unit turn. ScriptEnded is the previous script terminal bit.

Signals are ordered requests. AddLink carries the link index and pixel Y.
RoofPair carries the pair index and rematch selector. SpinShot carries the
offset angle and velocity angle. Shed carries the pixel Y offset. Sound and
Script carry native selectors. The host owns camera work, actual sounds,
child allocation, link geometry, ray projection, terrain, animation playback,
weapon eligibility, vulnerability windows, collision damage and the common
defeat service. Supply resolved Damage and set Weakness for the special
receiver route. Visual flashing, debris, tile edits, exact pool reuse and
offscreen scheduling remain outside this logic. Flight markers summarize
wing requests. Stage 01 has a renderer and a registered encounter. An original runtime comparison remains pending.

`X2MorphMothControlTests` exercises entry and timing boundaries, both
transformation routes, a swing through spin cycle, adult branches and
completion. It uses BinarySerializer during the swing and beam. The cases
are synthetic host-input regressions. No live encounter was measured.
