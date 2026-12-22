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

$04:EF5E dispatches the action before testing the 64-pixel lifetime and
32-pixel submission windows. Either outside path reaches 04/04. The
adapter uses the narrower window for silent removal. It does not model
the intervening weapon and player scans in native order. Normal expiry
after 119 lateral integrations and terrain impacts enter 04/00. $04:F004
requests one explosion on the next dispatch, then frees the record one
dispatch later. Leaving the viewport on the expiry tick overrides the blast.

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
Terrain snapping, special weapon stun, exact lethal body timing, render
order, final pixels and whole-scene parity remain unverified. No animation assets were changed.
