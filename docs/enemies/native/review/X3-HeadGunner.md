# Head Gunner (X3 event 18)

The X3 USA placement entry at $07:C43F belongs to both gunner types. The existing roster
selects the variant. The low seven placement bits choose the initial facing. The body
moves up eight pixels, then remains stationary. $07:C717 compares integer X positions
each update. A player behind the gun pauses its attack countdown while the animation
continues. At equal X the left-facing gun advances.

$07:C59E..C64A alternates two firing heights. The first 48 updates arm the sequence.
The standard gun then reloads for 48 and 96 updates in turn. The flagged fourth pose
of each five-pose animation spawns one shot. With the target always in front the first
two releases are updates 60 and 108. $3F:95B6 supplies the selectors and timing,
and $06:C0B3 supplies the two mirrored muzzle offsets. The custom sequence uses the
same marker with longer intervals before its separate mortar volley.

$07:C64B and $04:F62B..F767 describe projectile 0B. Standard horizontal speed is
624 subpixels per update. The custom gun adds 256 and starts steering after ten
moves. The direction selector uses $06:B42C and $06:E18E. A correction cannot turn
the projectile backward or reverse an established vertical direction. The mortar
uses its launch velocity and adds 90 downward subpixels before each move. Both forms
expire on update 48. The existing projectile-source.json entries pin the launch and
animation evidence to X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC.

X3HeadGunnerReviewTests exercises the placement boundary, alternating release ticks,
the one-shot marker latch, position, velocity, cue, flight lifetime and steering.
The customer review tests cover the mortar cycle and signed launch arithmetic.

Scope is the body attack and projectile behavior. The level status override at $1FBE,
both independent damage regions, exact map and weapon collision ordering, effect 10,
destruction pieces, native drop selection and slot occupancy remain outside this
translation. It keeps the engine's normal break and damage path. Static review and
managed regressions do not establish live or frame-exact parity.
