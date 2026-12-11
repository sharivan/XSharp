# Gulpfer native controller

Supported X1 USA SHA1: `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The original preparatory [review](gulpfer-source.json) and the reproducible
[controller packet](gulpfer-controller-source.json) retain body82:A33A..A7D3,
small effect17 at82:EE62..EF0C, captured-player helpers, input remapping,
combat/terrain descriptors and the animation/vector/resistance tables.
The C# adaptation is manual. Its Shared body/bubble controls retain no engine,
ROM, graphics or audio state; optional X1 content supplies the host services.

## Body and capture

The first30 updates drift0.5px toward X's initial side, preserving fractions.
The stationary mouth phase lasts180 updates. Suction requires a free eligible
player in the native facing cone: right0..95, left-96..-1, with the32-sector
angle limits6..10 and22..26. Suction negates the full signed8.8 vector, keeps
horizontal speed and cancels an already downward vertical speed. The temporary
mouth contact box is independent of the ordinary combat and terrain boxes.

A mouth contact captures X and selects script1. The source animation marker
ends the mouth phase, consumes the state-restore RNG draw and enables hidden
weapon input. Swallowed X follows integer fish coordinates while keeping his
coordinate fractions. The fish patrols0.5px, reverses on side contact and turns
back when it reaches the outward128px anchor bound. Each180 swallowed updates
requests2 HP damage. `Player.DamageCaptured` checks the live capture owner,
applies the selected armor profile and requests normal death at zero HP, while
avoiding ordinary hurt animation, knockback and hurt audio. Prior ordinary
invincibility does not block this request; GodMode and NoClip do.

Current Left/Right selects the directional struggle program. A new logical
Jump press removes2 fish HP and selects its jump-struggle program; another jump
is accepted only after that animation returns to the ready substate. This is
the **configured jump action**, not a hardcoded physical SNES button:
80:E559..E60C maps the user's bindings, and81:8339 uses the same pressed3B/80
bit for ordinary jumps. Five accepted jump struggles kill an undamaged10HP fish.

Outside capture, roaming selects the source vector with arithmetic division
by4 for30-update segments, including the original double segment-counter
increment and conditional RNG admission back to the stationary phase. Upward
movement requires raw terrain0D at Y-24; downward motion does not. NPC terrain
uses the previously reviewed X1 service and the separate descriptor bytes.

## Weapons, death and cleanup

A captor may implement `ICapturedPlayerWeaponReceiver` to consume a newly
initialized weapon on its first complete pre-think. Existing external shots
and other players' shots are not redirected. Requests are offered once, and
only an accepted request is consumed. Gulpfer uses the X1 request's native
weapon column even if its visible muzzle phase is still harmless; other
weapons retain their configured damage path. Normal shooting/charging/ammo
and firing feedback continue through the selected player weapon profile.

Struggle death selects native script6, weapon death script7. Each queues23
exactly once and releases X immediately. Their own body animation completes
before removal; there is no generic centered explosion and no pickup-drop
helper. Suspended-state restoration consumes its own source RNG draw only
when suspension was active. Owner removal, culling, death, GodMode/NoClip and
save/resume cannot leave X invisible or immobile.

The native body does not read its placement subtype. Import translation keeps
only `Origin`; no new packed field is exposed or consumed by this controller.
The unused inherited compatibility property remains a separate legacy cleanup.

## Own small-effect art

The two small17 variants use their own sprite group2B, graphics29 and the
Octopus palette82 association. The extractor verifies that resource binding
and exports all12 images and both programs. The anchored variant stays at its
emission position and lives while the parent's phase flag is active. The rising
variant moves upward1px, probes Y-18 for raw0D/0E water and retires outside water
or the draw window. Neither variant emits sound or draws RNG. Compatibility
mode limits the existing shared small-effect index pool to31 entries.

```powershell
python tools/parity/extract_x1_gulpfer_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet run --project EnemyExtractor -- --x1-gulpfer-art --rom XSharp/Assets/ROMs/ShittyDash.mmx --output <directory>
& ./tools/Test-Regressions.ps1 -NoRestore
```

The existing Octopus and Sigma placement records already use the optional X1
Gulpfer factory. Body art recipes and the new effect exporter make the asset
changes reproducible without runtime ROM access.

## Evidence boundaries

See [validation](gulpfer-controller-validation.json) for actual test/build
results. The complete-host fixture uses the imported Octopus map, the normal
capture and input paths, both effect-pool modes, silent periodic damage,
swallowed shooting, harmless charged-request reception, both own deaths,
forced owner removal and exact64-update save/resume state comparison.

No new original-game movie, PPU or acoustic comparison was performed. Exact
native task/contact order, the temporary native weapon allocator and firing
feedback timing, regular enemy slot occupancy and reused small-slot fractions
remain precision work. This is functional source-derived delivery, not a claim
of complete original-game runtime parity.
