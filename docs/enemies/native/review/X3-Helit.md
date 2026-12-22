# X3 Helit (event 0D)

The supplied X3 USA image matches the SHA-1 in `x3/0d-helit` and the existing Helit animation sidecar. This is a static controller review.

* `$07:A90A..A9C2` initializes selector 6 and the 64-tick counter. Placement bit 7 selects horizontal approach. `$02:E13F` faces right on an integer X tie. The contact and temporary terrain boxes come from `$06:BD47` and `$06:BD51`.
* `$07:A9C3..AA1B` and `$07:AB2F..AB55` sample integer Y after movement. Body Y plus 12 minus player Y must equal -1 or 0. Re-entering the same check after the first reload can fire again on the next row.
* `$07:AA1C..AA86` switches from descent to horizontal movement when the counter reaches zero. `$02:DA99` admits integer player X minus body X in [-96,96). The second shot follows 32 held updates after the first reload.
* `$07:AA87..AB01` holds for two updates before selector 0, waits for its end flag, restores selector 6, then resumes the approach or starts a 40-update preflight delay. `$07:AB65..ABC4` caps velocities after integrating via `$02:D736/$02:D753`.
* `$07:ABEC..AC33` transfers integer coordinates, facing, approach and a separate height choice to projectile 08. The second horizontal shot turns 24 pixels earlier. See `docs/enemies/native/projectile-source.json`, HelitMissile, and `$04:EF9E..EFEF` for the post-descent integer comparison and lateral speeds.

`X3HelitReviewTests.cs` covers both sides of the height and distance windows, the first motion change, held position and animation frames, both real missile launches, the second turn height, escape and stored versus applied velocity. Existing missile tests cover facing, lifetime and both speeds independently.

## Missile allocation and removal

Both $07:AA07 and $07:AA70 request projectile 08, a separate small effect
and sound 13 before starting the reload. A failed projectile request
still consumes the attempt. $07:ABEC writes integer X and Y + 10. With
native slots enabled, the record at $1318 + 64 * index retains its
fractions. The first dispatch initializes without integrating. $04:EF09
sets receiver 03, HP 6 at +27, contact damage 3 at +26 and counter 120.
The $82 receiver response links a weapon without a direct HP debit.

$04:EF5E dispatches the action and advances the animation. $04:EF6B
checks the 64-pixel margin before the missile can accept any contact.
Inside that margin $04:EF71 scans weapons using the last submission.
A lethal hit or accepted player contact selects 04/00 before the
32-pixel check at $04:EF83. With the camera at X=0 a previously
submitted missile can therefore be destroyed at X=319 but retires
silently at X=320. Without a hit, X=288 already selects 04/04.
Normal expiry after 119 lateral integrations and terrain impacts select
04/00. $04:F004 requests one explosion on the next dispatch, then
frees the record one dispatch later. Leaving the viewport on the
expiry tick overrides the blast when no other contact intervenes.

## Body contact and defeat

The event 0D descriptor at $06:E2CA sets contact damage 2, HP 5 and
receiver 03. $07:A995 scans weapons after movement and animation.
Both that pass and player contact at $07:A9A1 read the previous +0E.
The first successful submission at $07:A9A5 enables contact next update.
A lethal result bypasses the player and selects mode 04/00. $07:AB02
requests the three pieces and the blast. The next update goes directly
to $02:D917. Neither path calls the drop lottery.

A surviving ordinary Tornado Fang hit subtracts two HP. $04:CF91 sets
+30 to 16 and changes the routine to 0A. The body and missile both
dispatch $02:DDF6. $02:DE07 samples the selected weapon on each update.
Selection 10 uses $02:DE3B and resumes at zero. With the buster selected
$02:DE16 resumes on underflow. Motion and normal contact resume on the
update after that transition. The shot's own repeat delay is separate.

The packaged stage check `--helit` uses X3/02 checkpoint 0, event 3.
It moves the camera through the placement and spawns two X3 lemons
at the live receiver. It checks HP 5/2/0, fragment timing and release
with and without original object slots.

## Attached and independent effects

$07:AC34 requests effect 05 once. $00:F5C8 routes it to $02:F07C.
The five rotor images (4 through 8) advance every two updates independently
of the body. $02:F09B tracks integer coordinates without changing fractions
or recopying facing. The first owner mode 04 still advances the rotor.
An absent owner releases the effect immediately. $07:AC74 requests effect
10 in stationary mode with assembly 17 selector zero, using the existing
smoke animation. $07:AB02 requests selectors 3, 4 and 5 from $02:D9C0
before the explosion. They use frames 10 to 12 of the existing sheet.

Tests cover slot starvation, partial debris, simultaneous reload and smoke,
signed facing, slot fractions, rotor pose changes, both viewport margins,
receiver damage, delayed release and camera exit on the expiry tick.
Terrain snapping, the linked $82 response, switching to selection 04
during stun, simultaneous terrain and shot impact, render order, final
pixels and whole-scene parity remain unverified. No animation assets were changed.
