# Neon Tiger selector timing

These observations use the supplied X3 USA revision
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Ages, selector IDs and
pose numbers below are decimal. An age counts completed animation updates.

## Source and ordering

- The assembly pointer at `$3F:816B` selects `$3F:BC68` for body assembly
  `$79`. The next pointer selects `$3F:BD9F` for projectile assembly `$7A`.
  The first relative offsets are 40 and 6 bytes, yielding 20 and 3 selectors.
- `$04:B967` resolves a selector's relative pointer. Each triple gives
  duration, flags and pose. Flag `$40` marks attack activity. Flag `$80`
  marks the entire final step. The engine loads the pose into the low
  seven bits of `+$17`. The high bit requests an update.
- `$04:B94A` decrements the remaining duration. At zero, the next
  address advances three bytes. If the preceding flags have bit 7 set,
  the signed displacement at that address is added before loading.
  This permits repeating one final pose even on a multi-step selector.
- The entrance and fight paths call the advance routine at `$13:DD9C`
  and `$13:DEB8`, respectively, after the action. A freshly selected
  body script already has age 1 on return from such an update. In
  particular, `$13:DDB0` selects the falling script before movement.
- The ray initializer selects projectile script 1 at `$08:AB02` and
  returns at age 0. The active path advances at `$08:AB60` after contact,
  cycling through poses 0, 1 and 2 for two updates each. The claw path
  at `$08:AB64` reads the owner's flags and uses the owner's attack marker.

## Body markers

| Selector | First terminal age | Active attack ages | Duration | Loop age |
| --- | ---: | ---: | ---: | ---: |
| 0, 18 | 0 | | 255 | 0 |
| 1 | 96 | | 216 | 0 |
| 2 | 50 | | 305 | 0 |
| 3 | 6 | | 12 | 0 |
| 4, 5, 6, 11 | 4 | | 8 | 0 |
| 7 | 12 | | 18 | 0 |
| 8, 10 | 0 | | 8 | 0 |
| 9 | 0 | | 4 | 0 |
| 12 | 10 | | 265 | 0 |
| 13, 14 | 22 | 14–15 | 26 | 0 |
| 15 | 36 | 6–15 | 291 | 0 |
| 16 | 15 | 3–14 | 270 | 15 |
| 17 | 14 | | 269 | 14 |
| 19 | 2 | | 4 | 0 |

The attack marker includes both poses 38 and 39 on the ground and
42 and 43 in the air. The repeated poses in selectors 3 and 7 cross a
terminal flag transition without a visible frame change. Selector 1
exists in the table. Its presence alone does not establish an action
that uses it.

## Regression scope

With `XSHARP_TEST_ROM_X3` set, `X3NeonTigerAnimationTests` reads the
source scripts, follows each backward branch twice and checks 4,499
body and 76 projectile age and pose samples, plus body flags. Unconditional
tests cover attack boundaries, repeated poses, ray timing and loop targets.
These checks concern selector behavior. Display timing, atlas placement
and whole-scene playback still need separate comparison.
