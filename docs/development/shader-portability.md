# Universal shader language (planned)

User requirement recorded on2026-12-04: develop a common shader language for
XSharp that can be translated to each graphics API supported by the engine.
Authors should be able to write one effect and use it across renderer backends.
This is a future architecture requirement, not an implemented compiler or DSL.

## Intended boundaries

- Define common shader entry points, types, texture/sampler bindings and parameter
  metadata independently of a graphics API. Gameplay and effect controllers must
  not construct backend-specific source or depend on GPU resources.
- Provide translation/compilation targets for each implemented backend, including
  the applicable Direct3D shader dialects and OpenGL GLSL. Additional backends
  should extend the translation layer without requiring separate authored effects.
- Keep the language/frontend, intermediate representation and backend generation
  separate. Decide whether an existing language/toolchain can meet the requirement
  before creating a new syntax or compiler from scratch; no choice is made here.
- Expose capabilities and useful diagnostics. An unsupported feature must be
  reported explicitly rather than silently changing the effect's behavior.
- Compile and prepare shader resources during asset/level precache. Persisted
  binary caches should identify source, compiler version, target and relevant
  options; first-use compilation must not stall gameplay.
- Package shader sources, parameters and optional compiled variants as assets.
  Keep these facilities reusable by HunterBaseStudio and level previews, separate
  from audio, physics and optional X1/X2/X3 content.

## Simulation and validation

Controllers produce deterministic effect data such as per-scanline scroll
offsets. Renderers consume that data through a common effect contract. A backend
shader is presentation code; it must not own gameplay clocks, collision or RNG.
Headless tests must remain able to validate the controller without a GPU.

Future validation should cover source/parameter validation, backend generation,
precache/cache behavior and matching rendered results across APIs, with explicit
precision and sampling rules. Native SNES effects additionally need point-sampled
palette/color and scanline conventions where the selected precision mode needs
them. Resizing the viewport must not implicitly change an effect's simulation.

## Current related work

Charged Crystal Hunter needs a layer-specific scanline distortion. Its original
controller/data should remain independent of the renderer. An initial backend
implementation of that effect is not the universal shader language itself.
Existing backend-specific shader files can remain in use while the common
language and migration path are designed.
