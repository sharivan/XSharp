# Native precision and lag-independent gameplay

The engine's ordinary mode should preserve the selected X1/X2/X3 physics and
reviewed entity logic without imposing SNES CPU slowdown. The2026-12-04 user
clarification explicitly keeps native lag, narrow object lists and other console
limits as an optional precision feature, disabled by default. These policies
must remain independent of the common and per-game player physics profiles.

An overclocked original-game reference is useful for observing motion and actor
state machines without console overload pauses. Such a reference belongs to a
separate timing configuration from a stock-console movie. Do not silently
reinterpret an existing stock-core BK2 as an overclocked recording.

Compare effective controller updates as well as displayed video frames:

- Keep consecutive video frames, input sampling points, update/action counters,
  entity ordering, camera and RNG evidence when available.
- Use source execution markers to identify admitted controller updates. A core's
  lag flag or lack of input polling alone does not prove that every controller
  skipped the frame or that no game code ran.
- Use update-aligned traces for lag-independent physics/AI development. Retain
  wall-clock/video-frame traces for optional native timing/scheduler validation.
- Record the ROM hash, actual core/build, timing options and initial state for
  each reference. Attribute changed lag behavior to that reference configuration
  rather than changing movement constants to compensate for it.

Current implementation boundaries: `BaseEngine.UseOriginalObjectSlots` is an
explicit opt-in, false by default, separate from `PlayerPhysics`. The portable
weapon controllers define a step as an admitted controller update and need no
render/audio device or ROM. This is a foundation for the two timing policies,
not proof of an implemented cycle-accurate SNES scheduler or complete lag
normalization. Exact native scheduling and original-movie parity remain work in
the broad active goal.

The installed BizHawk2.11 Snes9x and BSNES settings expose no main-CPU overclock
control. Stock-core fast-forward accelerates analysis in real time but does not
remove native CPU overload. If an overclock-capable core is added later, preserve
the stock installation/configuration and identify those captures separately.

`tools/parity/capture_speed_burner_trail.py` applies this distinction to the
native X2 small06 reference: an execution hook admits actor updates, and each
retained row has independent video-frame/lag markers. It refuses multiple actor
entries in a single video frame rather than treating a partial snapshot as all
intermediate updates. This is one controller reference, not a general-purpose
normalizer or a cycle-accurate engine scheduler.
