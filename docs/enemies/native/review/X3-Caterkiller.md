# X3 Caterkiller

Static review of USA event 0B, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The existing `Caterkiller.animations.json` covers the tread, body, charge and
flight scripts in assembly 1F.

* `$07:A2A3..A44D` starts the wall patrol after 32 updates. The descending
  body moves 192 subpixels before comparing integer positions. Vertical
  separation in [-64,64) enables an attack. Horizontal separation in
  [-48,48) selects a dive, otherwise a pair of charges holds the body for
  288 updates. The dive adds five subpixels per moving tick and checks the
  speed limit after motion. Recovery restores cruise speed before ascent.
* `$07:A489..A4EA` probes wall support 32 pixels ahead. The placement high
  bit selects the left wall. Helper 27 (`$02:F938`) selects or holds a tread
  independently. It is drawn here as a second animation on the body.
* `$07:A51B..A570` creates two projectile 05 slots. `$04:ED8B..EEF4` follows
  the owner until selector 03's terminal flag, offsets each shot including
  the X-to-Y carry, selects its velocity via `$06:D19F` and `$06:E20E`,
  and advances selector 04 on release. Each travels 67 updates, holds for
  48, then reverses both components until crossing the saved integer X.
  These functions contain no launch sound request.
* `$07:A4EB` replaces qualifying hits with a 48-count reaction, including
  lethal hits. Selector 11 at `$3F:90C5` uses the existing final body frames.
  The actor uses receiver 05's ordinary damage columns and drop row 10.

`X3CaterkillerReviewTests.cs` exercises placement, target boundaries,
wall probes, dive/recovery, paired launch and facing, stored velocity and
two-tick frame geometry, return, draw bounds, death cleanup, sound and
the special damage countdown. These are focused regressions only.

With original slots enabled, `$07:A51B..A570` requests the lower shot
before the upper one. `$04:ED9F` initializes without advancing the charge.
`$04:EEAA` copies integer coordinates only. The retained fractions come from
the reused record. `X3EnemyVolleySlotTests` checks both orientations with
one free record, the first moving pose and delayed release on owner loss.

Remaining differences include native terrain correction on slopes and
special tiles, helper draw ordering, weapon service
ordering, the high-bit reaction in receiver column 08, charge hit feedback,
drill stun, debris and exact death timing. The engine supplies general
retirement, explosion and item services. No whole-scene parity claim.
