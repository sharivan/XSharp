# X1 base-buster charge admission

The pinned USA ROM (SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`)
confirms that **normal pellets allow charge; semi/full/upgraded projectiles
block it**. The gate is charged ownership, not a scan of visible screen pixels.

Player base is000BA8.81:97C8 reads+7D (000C25) and returns immediately when
nonzero, before the palette clock or charge phase. The next gate checks health;
input locking is checked later, after the palette clock. Total projectile
ownership is+35 (000BDD), a separate byte.

| Native projectile | Entry | Charged ownership |
| --- | --- | --- |
| Normal00 | 81:A21E | No0C25 increment; retirement decrements only0BDD. |
| Semi01 | 81:A2C8 | Increment at81:A2DF, decrement at81:A400. |
| Ordinary full03 | 83:8C3E | Increment at83:8C54, decrement at83:8D2C. |
| Upgraded wave02 | 83:898E | Root increments at83:89DE; each allocated child increments at83:8BA4; component retirement decrements at83:8B62. |

81:94A5 additionally admits request00/01 despite existing charged ownership;
the charged requests use the ownership gate. The index at86:BA71 is a request
mapping;86:BA76 maps request>>1 to projectile identity. Do not equate request02
with native projectile02.

The engine selects `X1BusterChargeControl` with X1 arms. It also
selects that source countdown controller for an unarmored X1 base buster,
passing `arms=false` so it cannot gain the upgraded tier. Foreign equipped arms
retain their own X2/X3 controller. Normal-shot count does not freeze this
dispatcher; in the strict profile, the existing charged ownership flag does.
Once the last blocking projectile retires, a held Shot starts charging without
a new button edge.
The optional X1 charge save extension is shared by both X1 routes.

The configurable engine now separates `x1` and `x1-strict` busters. The latter
preserves the native admission and31/101/179 held-update thresholds documented
by this receipt. The relaxed `x1` buster keeps X1 requests, palettes, sounds and
projectiles, but uses21/81/141 thresholds and charges while previous charged
shots remain owned. This is an intentional engine policy, not a new native-ROM
interpretation. The device-free controller defaults to original timing; the
host passes the explicit selected policy on every update. The strict player
bundle selects the strict buster; JSON and independent startup selection can
override it. See [the profile table](../player-profiles.md#x1-charge-policy).

Validation on2026-12-03:the complete engine suite passes6,112 tests with34
existing skips. New checks cover both threshold boundaries, charging/releasing
with a previous charged projectile still present, strict admission, native
X1-arm selection, profile serialization and both JSON assets through the real
asset loader. Muted production DX9 checks run semi/full/upgraded shots in each
profile. The strict run observes111 frozen updates; the relaxed run observes111
updates with ongoing charge while the previous projectile remains active.
Both resume/continue with held Shot, keep sound/sprite cache counts unchanged
and have no runtime ROM dependency. These checks validate the selected policy;
they do not establish new original-game rendered or full-level replay parity.

## Holding Shot through an X1 teleport

On X1 USA Rev 1, the player setup at `$81:81A3` does not run the charge
controller. The first ordinary dispatch calls `$81:97D2` at `$81:8295`,
before selecting the current action. Action `$22` at `$81:89FA` starts
the beam, descends and plays the arrival animation. It does not dispatch
a shot. Charge remains subject to the ordinary gates, including control
lock, death and charged projectiles.

The first Intro capture starts the player at sample 234 with phase zero.
With Shot held, sample 235 is the first beam update, with countdown 180
and phase 2. The counter is 165 at sample 250 when the beam lands. It
reaches 151 on 264 and 149 on 265, the double decrement into phase 4.
The charge particle slot at `$0C98` starts at image 1 on the same update.
The captured counter, phase and particle image are at `$0BFF`, `$0C00`
and `$0CAF & $7F`.

On release, `$81:A1D9` sees phase zero and jumps to `$82:8398` to clear
the effect's activity, state and display bytes immediately. For the first
charge, the original slot is active at sample 563 and cleared at 564.
An actor left alive until the next update would consume an extra slot
even if the renderer hid it.

Strict X1 physics with the strict X1 buster now advances the charge clock
during spawn. The partial READY importer supplies the first beam input
before movement begins. The following updates use the ordinary player
input path. Relaxed profiles retain their existing admission policy.
`StrictX1SpawnAdvancesChargeBeforeLandingWithoutFiring` checks the beam,
the first visible charge and its release. `SpawnChargeRequiresStrictX1AndCannotFireDuringTeleport`
checks the profile boundaries and a release while teleporting.

The particle routine at `$81:A209` copies the integer words at `$0BAD`
and `$0BB0` into slot offsets +5 and +8. This happens after player motion
and before `$80:D268` calls `$81:9D67` for the collision pass. In the first
Intro movie at 746, X lands at integer Y 335 and the particle stays at
336 for this update. At 1254 those values are 351 and 355. In the falling
floor movie the same ordering accounts for a one-pixel difference while
walking up and down slopes. Strict X1 positions the effect from the
integrated target, without changing X's resolved position. The Intro
comparison checks occupancy, sheet and image, then both coordinates.

### Walking off a moving platform

In TAScar the player steps off the vehicle on update 805. `$81:8295`
calls `$81:97D2` before dispatching the movement controller. Walking
tests `+$5E & 4` at `$81:8458`. With support gone it jumps to
`$81:9662` to request fall (`08/00`). The charge countdown goes from
93 to 92 on this same update. Contact with a vehicle later causes recoil
at 813. At 817 the countdown reaches 80, so `$81:A1E1` selects sheet
`$70`. Returning before processing the held shot on the support-loss
update used to postpone that change until 818.

`StrictX1WalkingOffSupportStillAdvancesTheChargeClock` checks the
missing support, fall request and both sides of the sheet transition.
The paced Intro comparison checks particle presence, position, sheet
and image across all 418 occupied TAScar observations.

## Source receipt

Regenerate the retained source with:

```powershell
python tools/parity/extract_x1_charge_admission.py --rom XSharp/Assets/ROMs/ShittyDash.mmx
python tools/parity/extract_x1_charge_admission.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
```

The focused suite passes25 tests. It includes bounded execution of the original
leading admission instructions, normal ownership0..3, charged ownership1..3,
palette freezing/resumption and foreign-arm selection. The muted production DX9
smoke runs actual semi/full/upgraded shots, checks111 blocked updates,
normal-pellet/charge coexistence and held-input resumption, without a runtime ROM.
This is static original-code analysis plus engine validation, not a new live
BizHawk comparison or certification of all X1 projectile timing/collision.
