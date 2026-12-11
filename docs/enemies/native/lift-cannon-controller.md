# Lift Cannon native controller

Supported X1 USA SHA1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The [source packet](lift-cannon-controller-source.json) retains regular58 gun
at87:E547, regular59 platform at87:E7D4, regular5A column at87:EB09,
hostile13/27, small09, animation programs, contact descriptors and damage rows.
The controller is a manual C# adaptation of these routines. Shared controls
depend on neither the engine host nor ROM, graphics or sound services.

## Composite platform

The placed event59 is a solid platform, image8, with HP1 and no ordinary weapon
death branch. It creates a separately destructible gun at Y-14 and a solid
column at Y+83. The column adds one decorative image at Y+147 after the platform
has risen more than96 pixels. The platform's own placement byte is unused by
this logic; the factory discards it instead of exposing a packed subid property.
The fifteen-frame atlas is unchanged; the Idle/Move binding now uses image8,
with gun0..5, bullet6 and column7 controlled independently.

Target selection waits one update, then moves1.5 pixels vertically toward
playerY+32 when descending or playerY-72 when ascending. The upper bound is
homeY-144. A96-update seek countdown is restored between target selections.
After37 movement updates, shooting waits for the gun's native angle flag before
pausing the platform for16 updates. Upper-limit waiting resumes only when player
contact ends. Culling uses96 horizontal and80 vertical pixels beyond the camera.

Destroying the gun lets the platform finish its current branch, then selects
falling with upward velocity0 and gravity64 subpixels per update. Native terrain
correction selects grounded phase0E. Ninety consecutive player-contact updates
start recovery at1.5 pixels upward, stopping after passing200 pixels. The native
contact byte includes side contact, not just top support; the adapter separates
this timer from the engine's existing rider/carry/jump checks.

The gun has HP4, contact damage3 and row1 at86:EF7D: ordinary/semi/charged X1
buster damage2/4/6. Two ordinary hits remove the gun, emit common explosion23
and leave the platform alive. No generic item drop is added. Platform and shaft
reflect ordinary weapon attacks. Special-weapon side effects on the source's
row0 platform/column and exact native player pushout remain precision work.

## Gun, hostile projectiles and smoke

Native animation flags alternate horizontal and upward-diagonal pairs. The gun
waits for both the firing animation end and the platform's16-update completion
flag, then restores selector0 or14. Horizontal hostile13 launches at X+/-16,
Y0 with velocity+/-2; diagonal hostile27 launches at X+/-8,Y-8 with velocity
+/-1.4375,-1.4375. Both use only bullet image6, contact damage2, no gravity or
terrain collision and a96-update lifetime: initialization is stationary, then
95 movement updates precede retirement. Horizontal initialization can draw;
diagonal initialization is hidden. Draw/retirement checks remain independent.

The left shot is admitted first; allocation failure stops the projectile pair.
Two independent small09 subtype0 smoke allocations are attempted afterward,
even when hostile allocation failed. Source smoke is stationary, selector0 of
common assembly17, and retires at its animation end marker. It reuses the already
extracted TombotDust pixels without reusing the upward-moving Tombot behavior.
Horizontal smoke offsets are X+/-20,Y0; diagonal offsets X+/-12,Y-12. Firing,
projectiles and smoke have no direct action-sound queue and consume no RNG.

Optional original-object-slot mode uses the existing hostile eight-slot pool
at1428/stride40 and the independent31-slot small-effect pool. It does not claim
to emulate every native regular-object slot, retained field or global task order.
Ownership cleanup removes linked gun and both column images. Native slot state
and all coupled clocks survive save/load.

## Integration, regeneration and limits

The platform commits its requested displacement through the existing solid
sprite physics. No global player physics rule was changed. Complete-host tests
cover32 updates of exact save/resume continuation, gun destruction, falling,
ninety-update boarding, stable vertical carry, held-jump impulse, cleanup and
prepared audio in general and original-slot modes. Output is muted.

```powershell
python tools/parity/extract_x1_lift_cannon_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
python tools/Build-NativeSoundAudit.py --actor X1:LiftCannon
```

The first command regenerates/checks retained source, Shared data and native
animation metadata. The existing X1 art recipe regenerates Idle/Move/Shot and
contact bindings. The existing event59 import factory remains compatible, so no
level asset regeneration is required for this controller-only change. The editor
currently previews the platform's first Idle frame; it does not compose all child
pieces into an editor preview. All fifteen atlas frames, pixels and pivots are
checked against ROM composition.

These checks establish a functional source-derived adaptation, not full original
movie, PPU, acoustic or contact-task parity. No live BizHawk session was needed.
See the [validation receipt](lift-cannon-controller-validation.json) for executed
checks and explicit limits.
