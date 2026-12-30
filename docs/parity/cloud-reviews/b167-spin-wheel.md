# B167 · Spin Wheel against a moving receiver

ENG-20261229-08, USA X2. Use [the contact controls](../../../tools/parity/test_x2_spin_contact.py)
and [the compiled comparison](../../../tools/parity/test_x2_spin_contact_managed.py).
The comparison revision is `ca446c28`. The requested [3614f0cf](https://github.com/sharivan/XSharp/tree/3614f0cf23732c736d5ec3198a043c18e618e049)
arrived after the comparison. The observations below are pinned to the earlier build.

## Placement and pass boundary

The controlled encounter admits stage 08 event 8 at `$29:F0EF` (Tiranos
ID `$3F`, 496,1880) over that stage's foreground, with the player 96 px left
and 23 px lower. Run 16 actor passes. Move player coordinates and the saved
coordinates to (501,1892), request selector 8 through `$08:B711` and
`$08:B737` with charge 0 or 4. Count the first scheduled dispatch as age 0.
The test runs `$00:CEAB..CF10` and services effects with `$00:D008`.
At the end of age 0 the moving receiver is at (491,1892) with 10 HP,
row 1, descriptor `$06:D4F9`. Slot `$10D8` is at (488,1901) with
routine 2, inhibit +$30 = 1. Ordinary ID $0A uses `$06:B754`, charged
ID $13 uses `$06:B9DD`. The controlled placement and fixed player isolate
weapon eligibility. No movie or engine physics pass is implied.

At age 1 the early weapon visit clears +$30 at `$07:8549` or `$07:8A0C`.
`$00:D1C1` visits receivers. Tiranos calls `$08:D79A` at `$03:C87D`.
The scanner masks the HP marker and rejects zero HP, receiver +$30 set
or receiver +$0E clear. It considers active weapon slots `$10D8..12D8`
in $40 steps if weapon +$30 is clear. The charged parent's +$0E is still
zero and it can hit. The first overlap at `$08:D865` takes the branch
at `$08:D7C1`. At `$08:DAD4` M=8, X=16, DB=6. The response is
`byte($06:F3A4 + word($06:F3A4 + 2 * row) + weapon ID)`.

| Case | Response | Receiver HP after | Weapon +1 / +2 / +$30 | A at $08:DB78 |
| --- | --- | --- | --- | --- |
| Ordinary age 1 | $06:F414 = 5 | $85 | 8 / 0 / 1 | 1 |
| Ordinary age 12 | $06:F414 = 5 | $80 | 6 / 2 / 0 | $FF |
| Charged parent age 1 | $06:F41D = 10 | $80 | 6 / 0 / 0 | $FF |
| Row 5 substitution | $06:F430 + ID = 0 | $8A | 8 / 0 / 1 | 0, Z |
| Row 0 substitution | $06:F456 + ID = $80 | $0A | 4 / 0 / 1 | 0, Z and V |

The top HP bit clears at the next receiver scan. Numerical zero still
uses `$08:DB02`. Reflection uses `$08:DB7D`. Suppressing receiver +$0E or
setting +$30 before the pass skips lookup entirely. Releasing these
conditions admits the hit on age 2. Restricting weapons via $1F25,
actors via $1F27 or taking the late weapon path via $1F35 separately
postpones the first hit to age 2 in the corresponding controls. The
ordinary repeat interval below does not require a global freeze.

## Overlap and slot order

* A nonlethal response uses `$08:DB02..DB23`, resets the secondary phase
  and inhibits the weapon. Age 2 starts timer +$3C at 10. Ages 3–12
  consume eight units of speed magnitude +$37 each at `$07:87FB` while
  the wheel stays at (488,1901). The tenth decrement leaves 944.
  `$07:8818` opens contact on this same pass. Continued overlap kills
  at age 12. Separation to X=552 through age 12 leaves the gate open
  and restoring X=488 at 13 hits immediately. Substituting speed 79
  after age 2 underflows into `$07:8809` before reopening. Speed 80
  reaches zero and reopens.
* A lethal response uses `$08:DB28..DB31`, selects 6 and preserves the
  secondary phase. The ordinary second hit retains +2 = 2. At age 13
  the receiver has retired and the inhibited wheel already has timer 9,
  speed 936. The charged parent follows `$07:89CD` even after killing
  at age 1. Draw +$0E is $81 at ages 2–18. Age 14 allocates eight ID
  $13 children with +$0B = 8 through 1. They start inhibited and each
  visits `$07:8A95` at age 15. The no-draw phase begins at 19.
  Nonlethal and reflection controls retire the charged parent at age 2.
* Clone the age-0 receiver into $0D58 and set the two HP values to
  one and two times the response. A lethal lower slot leaves the
  projectile eligible and the second receiver takes the nonlethal
  hit in the same pass. Reverse HP order and the lower receiver
  inhibits the projectile before the second lookup. Two lethal
  receivers leave 6 / 0 on the same projectile. Both ordinary and
  charged shots satisfy these controls. These are independent receiver
  records. A linked target needs separate verification.

## First managed differences

On fresh Tiranos instances the compiled `GetWeaponDamage` with
`X2SpinWheelWeapon.BaseDamage` returns 2 for both modes. At the age-1
contact above native responses are 5 and 10. DiskBoy08 returns 5 and
10 in the same compiled probe. Its values cannot establish Tiranos
behavior. The test separately supplies the native amount to
`Weapon.NotifyHit` on a controlled receiver and advances the actual
controllers without world collisions.

With a lethal 10 against 10 the charged parent enters routine 4 on
notification, then retires with no burst. Its no-contact control emits
at 14. A lethal fragment 7 survives the controlled notification. A
nonlethal or zero fragment retires. Ordinary notifications at ages 1
and 12 re-enter impact with timer 10 and speed 944 at age 13, one
decrement behind the native 9 and 936. This isolates response selection
and controller state. It does not establish the engine's integrated
collision traversal, its slot order, or fragment contact timing.

Run from `tools/parity` with `XSHARP_TEST_ROM_X2` pointing to the pinned
USA image and `XSHARP_TEST_CA_BUILD` to the private .NET 9 build.
The compiled comparison verifies three DLL and portable PDB pairs
against ten source hashes at
[ca446c28](https://github.com/sharivan/XSharp/tree/ca446c283199bf107b5a92f8aff9a1259dec39bd).

```sh
python -m unittest -v test_x2_spin_contact test_x2_spin_contact_managed
```
