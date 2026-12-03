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
