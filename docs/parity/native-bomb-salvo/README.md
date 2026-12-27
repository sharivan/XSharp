# X1 Bomb Been projectile reuse

The first stage $00 Bomb Been record is row 57 at $85:84A0. Its right-edge scan claims $0E68 at (4192,286). The fixed reference camera starts at (3936,256) with a 256 by 224 viewport. The player stays at (4064,399). Each trial isolates this marker and initializes an empty eight-slot projectile pool. The original foreground is loaded for the ROM. A collision-only world in XSharp reproduces the nonzero cells in the checked window X=3984..4095 and Y=288..607.

Age 0 ends at the initial $82:9F4B setup. The probe runs $80:D24D up to $80:D2AD on each later visit with fixed camera and no player step. Clock $0B9C advances once per visit and the seed is $1234. The controller first pauses at age 90. The three requests at 115, 139 and 187 precede their initialization visits by one. The first child reaches the floor at 138 and detonates at 218. The third reaches the wall at 214 and enters its blast at 294.

## Matched and changed rows

The reviewed stage $00 checkpoint records 0, 1 and 2 at $86:A7F2, $86:A80F and $86:A82C all set initial, minimum and maximum camera top to 256. The shifted cases deliberately override those limits at age 182 to test the order of slot operations. The table reports the first absent sample of the second bomb and the third bomb's request address. The clean control zeros only the new child's subpixel fractions. The early control advances the outgoing bomb before the managed carrier on visit 187. The native dispatch order stays fixed.

| Trial | Exit ROM | Exit XSharp | Third ROM | Third XSharp | Differing rows of 1180 | First age | Last age |
|---|---:|---:|---:|---:|---:|---:|---:|
| bomb_240 | 183 | 183 | $1468 | $1468 | 0 | — | — |
| bomb_255 | 184 | 184 | $1468 | $1468 | 0 | — | — |
| bomb_256 | 185 | 185 | $1468 | $1468 | 0 | — | — |
| bomb_267 | 186 | 186 | $1468 | $1468 | 0 | — | — |
| bomb_278 | 186 | 186 | $1468 | $1468 | 0 | — | — |
| bomb_279 | 187 | 187 | $1468 | $14A8 | 108 | 187 | 294 |
| bomb_290 | 187 | 187 | $1468 | $14A8 | 108 | 187 | 294 |
| bomb_291 | 188 | 188 | $14A8 | $14A8 | 0 | — | — |
| bomb_256_clean | 185 | 185 | $1468 | $1468 | 0 | — | — |
| bomb_279_early | 187 | 187 | $1468 | $1468 | 0 | — | — |

## What changes the reservation

On the fixed trace the second bomb retires at age 185. $82:83A3 clears occupancy but leaves +$04=$80, +$07=$C0 and both velocities. $82:A056 and $82:A05F copy only integer coordinates. The pending third bomb inherits (4079.5,296.75) and velocity (−384,2880), then selects (−768,0) on its first dispatch. The clean control changes the wall contact center from (4004.5,384.5) to (4004,383.75) without changing its visit.

The second bomb reaches Y=566.25 on visit 186 and Y=578 on 187 when retained. The native live-area condition on integer Y excludes the bottom at camera top + 288. A constant top in 279..290 therefore makes vacancy coincide with the third request. Both endpoints and the two adjacent outside values are tested. $80:D257 runs the projectile pass before the enemy pass at $80:D271. The released $1468 contributes half a pixel in X and zero in Y. The born slot retains (−384,3008) until the next visit.

The default managed trial steps PreThink and DoFrame for all actors, completes ordinary removals and calls PostThink. BombBeen.DropBomb reserves during the body step. BombBeenBomb.AdvanceFlight retires in Sprite.OnPostThink and Kill invokes the DeathEvent handler on SnesObjectPoolController. If $1468 is held at reservation, $14A8 is next. The early control checks the release through that event without editing the pool. A scheduling comparison should retain the ordinary success and the later vacancy at top 291.

## Limits and reproduction

These are isolated controller steps with inert animation sequences and no renderer. The marker, foreground and dispatch come from the reviewed game. Fixed player and camera inputs are supplied. The shifted camera values exceed the checkpoint constraints. Other objects, whole-engine ordering, presentation and live damage remain unmeasured. The child pool, map and timing apply to X1. They give no equivalent behavior claim for X2 or X3.

`native.csv` has a header. `managed.csv` uses the same column order without one. The ordinal is −1 for the carrier and 0..2 for children. An absent child has phase −1 and a pending child has phase 0. Addresses and phases are decimal. Positions and signed velocities use 1/256 pixel, with right and down positive. heldSlot tracks ownership independently at retirement. `comparison.json` records the input hashes, per-field counts and selected samples.

Use the approved `XSHARP_TEST_ROM_X1` image for native replay. A fresh managed run needs .NET 9.

```sh
python -B tools/parity/native_bomb_salvo.py
python -B tools/parity/native_bomb_salvo.py --compare-managed
python -B -m unittest discover -s tools/parity -p test_native_bomb_salvo.py
```
