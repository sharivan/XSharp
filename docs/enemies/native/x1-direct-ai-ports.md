# Direct X1 assembly-to-C# adaptations

The current workflow is extraction of original assets, assembly, tables and
metadata, followed by direct semantic C# adaptation. The extractor does not need
a transpiler for these ports. The existing bounded Creeper generator remains a
previous milestone; it was not expanded for the following actors.

Source is X1 USA SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
[x1-direct-ai-source.json](x1-direct-ai-source.json) records source spans and
SHA256 values. Historical disassembly labels are navigation aids; the pinned
ROM bytes determine the actual tables and offsets.

## Mad Pecker and Creeper release

`MadPeckerControl` directly adapts `$82:A84F..A934`; actor initialization follows
`$82:A808..A84E`, proximity follows `$82:A951..A988`, and parent destruction
releases a retained child as in `$82:A935..A949`.

- Initialization faces the player and shifts 14 integer pixels away from that side.
- Idle attack eligibility requires the player on the facing side, at an unsigned
  horizontal distance **strictly below 64**, and fewer than six active Creepers.
- The attack selects original animation 1 and waits 18 ticks before allocation.
  A failed allocation selects a 60-tick cooldown without drawing RNG.
- Successful allocation draws RNG once and uses its low nibble to read subtype
  from `$86:CB4A..CB59`: five zeroes, five ones and six twos.
- The child is created nine pixels above the parent and retained in native mode 2.
  A nonzero animation flag releases it at a horizontal offset of 18 pixels;
  the child's own controller does not invent a release timer or ballistic launch.
- Cooldown counts down from 60 while the attack remains eligible. Ineligible
  input resets it to 60 before decrement, retaining 59. At expiry it draws once;
  a zero subtype-table entry starts another attack, otherwise it retries after 60.
- Breaking/removing the parent releases a retained child. The engine still owns
  damage, drops, entity allocation, resource ownership and offscreen lifecycle.

Animation selectors 0/1 use `$AF:B90F` and original duration/flags/frame scripts.
The child uses the previously ported Creeper procedures and original subtype speeds.
The parent/child setup avoids mutable Entity init parameters: those parameters are
reapplied after OnSpawn and would otherwise restore the child's held position or
undo the parent's initialization shift.

The native population test is retained as AI behavior. Allocation uses engine
capacity rather than emulating the original 15-slot physical actor pool.
Engine culling and removal order still require original-runtime comparison.

## Metal Wing live flight

`MetalWingControl` directly adapts `$83:DC27..DCD2`. Initialization starts the
native horizontal speed at `$0480` (4.5 pixels/tick) and uses animation 2.
The actor flies right and does **not** emit the former generic horizontal shots.

- First cruise initialization consumes one RNG draw and sets the byte timer to
  `(draw & 0x7E) + 60`. A subtype with bit 7 set instead uses 1 without a draw.
- At timer expiry it enters braking without moving on that transition tick.
  Braking subtracts 4/256 pixel/tick from horizontal speed. A post-motion camera
  comparison or speed below `$0200` selects acceleration.
- Acceleration adds `$40` (0.25 pixel/tick) to speed and follows original animation
  flags. After the animation transition it clamps speeds above `$0680` to 6.5,
  **after** applying that tick's displacement.
- Returning to cruise preserves the native substate and exhausted byte timer.
  The byte wraps on the next decrement; it does not draw a new cruise interval.
- Animation selectors 0/1/2 and all reached frames/loop offsets are extracted
  from the original table `$AF:C9D3`.

The native player-status activation gate, same-type spawning cap, falling death
stage and debris are still pending. Normal engine damage/destruction is retained
in this milestone. This is a live-flight adaptation, not a completed native port.

## Deferred verification

At the user's request, behavioral tests, regression runs, save-state continuation
and BizHawk frame comparison are deferred. This milestone is checked by compilation
only. Earlier 1,655/55 test results belong to `f176c02`, before these adaptations.

The existing generic spawn test's Mad Pecker setup was moved inside the native
strict proximity window; its former 50-pixel separation becomes exactly 64 after
native initialization. The updated test has not been run in this milestone.
Further dedicated cases should cover holding/release order, allocation failure,
global population, RNG call counts, parent death, subpixel braking/cap timing,
activation gates and native death stages. No native parity percentage is certified.
