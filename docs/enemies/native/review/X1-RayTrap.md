# X1 Ray Trap (44) and laser (1C)

Static review of the existing X1 USA source, packet reference `x1/44-ray-trap`
and retained RayTrap animation metadata.

* The trap initialization at `$87:BAAC` installs `$86:D221`. Its zero offsets
  and half extents of ten give a centered 20 by 20 contact area. The inherited
  art box was 19 pixels wide. The separate terrain collision box is unchanged.
* The countdown at `$87:BAE8` samples aim when four ticks remain. The next
  dispatch after zero emits the child. For horizontal fire, selector 6 uses
  contact center (-24, -5) and probe (-25, -5) before facing. The native
  contact helper at `$84:9C0E` applies facing once. XSharp's Entity.Hitbox
  already mirrors the left-facing shape. A second mirror placed the rightward
  contact behind the origin. The world probe still needs its own mirror.
* At `$83:ACCB..AD4A` a nonzero probe result moves the origin to the probe
  and switches to script 11. The impact state skips motion and contact calls
  without clearing stored velocity. Removal follows the terminal frame flag.

The RayTrap review tests exercise body contact before and during charge,
the aim latch, two release directions, one clear step, impact placement,
stored velocity and the final script transition. Before the changes the body
width, rightward shot center and retained impact velocity differed from these
expectations.

The projectile admission tests also exercise `$87:BB6F`. A full eight-slot
projectile pool leaves the trap armed. It runs another complete charge
before retrying, and sends cue `$55` only after a successful reservation.
The new projectile keeps the selected slot's fractions. Clear flight
checks the moved origin against `$82:80B4`. On a 256 × 224 camera the
accepted relative coordinates are −32 through 287 and −16 through 239.
Impact continues to the terminal animation marker even if the object
leaves that rectangle.

See the [field review](X1-RayField.md) for the shared display comparison.
Gameplay still needs validation for simultaneous contacts, occupied
record ordering, full-stage visual timing and invisible actor state.
