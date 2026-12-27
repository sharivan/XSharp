# Sky Claw native controller

Supported X1 USA SHA1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The [source packet](sky-claw-controller-source.json) retains body87:C387..C709,
hostile blast4A at87:C70A..C75D, small fragment2B, the concurrent-count and
allocation helpers, logical pressed-input mapping, four independent collision
boxes, native programs and resistance/random-velocity tables. Adaptation is
manual C#. Shared controls keep no engine, ROM, renderer or audio references.

## Body, capture and semantic placement

The source admits two concurrent bodies. `ConcurrentLimit=2` preserves this
content rule; zero explicitly permits more in a custom project. It is distinct
from the optional global original-object slot budget. Placement bit7 becomes
`EmergesFromBelow`, bit0 becomes the two-choice `CaptureTravelDirection` enum.
The import factory uses existing `Respawnable=false` for bit7:87:C6FE enters
828398 instead of828387, retaining the occupied source event. No new packed
entity field or duplicate persistence property is introduced. Custom placements
may choose emergence and Respawnable independently. Other packed bits are unused.

Ordinary patrol initializes toward X, then moves1.5 pixels per update. The
integer delta gate is -4..3. At the outward64-pixel anchor bound it reverses
velocity and performs the source's extra X step, undoing the overshoot. Emergence
moves up1.5 on its first update and for32 updates total. The body does not flip
its drawing whenever horizontal velocity changes.

Dive initialization selects program1 and downward2 pixels/update, waits21;
20 motion updates precede the stationary30-update grab window. Retreat moves
up2 for21 updates including its final state-change update. Capture requires X
strictly more than16 pixels below and overlap with the independent mouth box.
Player immunity/unavailable-state and exclusive-owner checks remain in the host.

Capture uses the existing entity-owned API. The initial grab selects the hurt
pose. During the carry, X remains visible and can turn, shoot and attempt a
movement action. $87:C6B1 samples facing and places X after player dispatch.
The X1HeldSkyClaw tests check buster allocation and jump input while the
owner retains movement. Exact native pose, immunity and contact timing still
require a live comparison. The held
position assigns integer X +/-6 by player facing and Y+16, preserving player
fractions. Ordinary capture rises2 pixels once; emergence capture rises2 for
8 updates. Carry then moves horizontally1.5 for up to60 updates. Fifteen **newly
pressed** logical input updates select30-update escape recovery. Held input
alone does not count. Source0BE2/3 is current logical input AND NOT previous.

Side contact or timeout allocates hostile blast4A and waits4 updates before
releasing X and entering destruction. Weapon death requests the ordinary shared
explosion instead. Owner removal, GodMode and NoClip abort capture safely.
Explicit releases select falling with zero horizontal velocity, avoiding stale
dash/walk impulses. Capture, motion, clocks, pose selectors and pending deaths
are serialized through existing entity state services.

## Own blast, fragments and sound

Weapon reception uses row3; separate contact, mouth, weapon and blast geometry
are retained. Normal body contact uses center(0,-13), half7/6; weapon geometry
center(0,-5), half10/16. The mouth is center(0,4), half7/9. Blast half-extents
are20/20. Weapon death disables contact immediately and completes next dispatch.
No pickup helper appears in either destruction route, so generic drops are off.

The deferred blast has its own ten group25 images and script. It ignores weapons,
requests common23 only inside the source sound bounds and deals3 HP only on
flagged images. It is not a copy of the body or the legacy generic explosion.
The retained art binding is palette342 for the native stage4/5 contexts; exact
live palette transitions and other-stage common-blast bindings remain precision
work. Weapon destruction continues through the existing shared explosion service.

Destruction attempts two claw halves, then six amber/gray chips. First free small
indices are reserved before any choice RNG; a failed allocation consumes no
unadmitted choice. The six choices draw before the children's own initialization.
Each successful child later draws two signed8.8 velocities. Source gravity30 is
applied before motion, and slot parity controls alternating visibility. Children
use body images12..14 and never become a full-body projectile. Halves restore
their separately configured facing after the normal entity spawn reset.
Native-slot mode limits these reviewed small effects to31 entries. Full regular
15-slot occupancy and retained fractions are not newly implemented by this port.
The shared weapon-death helper now reserves a common explosion slot before
the halves/chips. With one free slot it creates only that explosion; with four
it admits the explosion, two halves and one random chip. The first admitted
fragment follows the explosion slot, which also determines flicker parity.
See [shared explosion slots](x1-small-explosion-slots.md) for the source,
legacy-save boundary, pressure tests and remaining unreviewed pool members.

There is no firing cue. Shared weapon-death explosion and the deferred blast
both use known common23. No new audio file names or duplicate clips are needed;
the source sound audit now retains these spans. Resources are loaded during
precache, including the independent blast art; playback/interaction loads none.

## Regeneration and validation

```powershell
python tools/parity/extract_x1_sky_claw_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
# Extract IDs49,4A into an empty packet directory, then:
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --packets <packets> --recipe docs/enemies/x1-sky-claw-blast-art.json --output <assets>
& ./tools/Test-Regressions.ps1 -NoRestore
```

The source command regenerates Shared tables and both animation sidecars.
Body art recipes retain corrected weapon geometry and an empty generic Shot
list. Existing original-object level records already reach the semantic factory;
no level-data rewrite is required for these meanings. Atlas regressions compare
all15 body and10 blast frames, every RGBA pixel and frame origin to the ROM.

The [validation receipt](sky-claw-controller-validation.json) distinguishes
failing-before, focused, full-host and broad checks. The controlled muted host
runs in an imported Octopus room, not a newly captured original Sky Claw movie.
It covers normal capture,20-update body/player continuation,15 actual press
edges, both destruction paths, eight own-image fragments,16-update fragment
continuation, three-point blast damage, GodMode/forced release and prepared audio.

No new original movie/PPU/acoustic comparison was performed. Exact native global
task/contact ordering, player hurt-pose/immunity details, dynamic palette/priority
associations, regular-slot occupancy and reused slot residue remain precision
work. Functional source delivery does not establish complete original runtime
parity.
