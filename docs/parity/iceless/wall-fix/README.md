# Strict X1 wall-slide and wall-kick timing

The preceding [ground-jump milestone](../ground-jump-fix/README.md) first diverged
at Iceless123: native motion requested slide12/00 while preserving VX-885/256;
XSharp retained an air animation and cleared VX on collision. Positions still
matched on123, but diverged on124.

## Original source and adaptation

`../wall-source.json` retains bounded USA1.0 and USA Rev1 code/vector spans and
checks the reviewed ten-byte bank81 relocation. Source evidence establishes:

- Falling tests held direction against the preceding side-contact bits before
  requesting slide. The request clears relevant latches but retains selected
  speeds and completes ordinary motion. Slide initialization follows next tick.
- Slide initialization selects VX0100, VYFE00 and zero acceleration through DB86,
  retaining direction and descent speed. Its eight-count hold clears VY before
  motion. Old floor/side-contact tests can select idle or falling first.
- Kick request selects10/00 and retains request velocity. Initialization consumes
  a four-count preparation including zero; update6 selects the impulse without
  displacement. Updates7..13 move, and14 requests jump/fall without displacement.
- The existing held-direction helper assigns horizontal speed directly without
  adding the engine's generic air-turn pause.

The strict X1 preset selects the existing native slide/kick timing policies,
sets the verified kick duration13 and removes the extra air-turn pause. It keeps
X1 collision dimensions and probe defaults; X2's collision settings are not
copied wholesale. General X1, calibrated X2 and X3 defaults remain unchanged.
No new per-player fields or per-movie frame conditions are introduced.

The native regression initializes once at frame120 in rising dash-jump motion,
then checks every X/Y/VX/VY through142, including resolved side contact, slide
request, stationary slide, kick preparation, impulse and its terminal request.
It also checks effective slide/kick phases. This is not a complete native sprite/
actor-state importer; engine animation-state names need not equal native dispatch
substates. Bounded geometry includes the upper wall. Existing ladder fixtures
regenerate identically using the helper's unchanged default bounds.

See the [cross-game follow-up](../../../physics-cross-game-calibration.md) before
promoting these policies into shared defaults. Full scene, camera, graphics and
console loading/lag compatibility remain separate acceptance requirements.

## Full production replay

The unchanged418-input production replay now matches player position and stored
velocity through197, extending the previous122-update prefix. Positions match197
results (47.1292%); velocities match296 (70.8134%); joint motion matches197
(47.1292%). Aligned frame zero is excluded and all extra fractional bytes are
checked independently. The first position difference is198 and velocity206.
Camera first differs at1 and RNG318; full scene fidelity remains unproven.

The full6852-test suite passed with original X1/X2 source checks enabled. The exact
wall fixture passed, prior ladder fixture regeneration remained identical, and
both production host and Sandbox built with zero warnings/errors. No fresh live
original capture, source-cadence assistance or per-frame state correction was used.
